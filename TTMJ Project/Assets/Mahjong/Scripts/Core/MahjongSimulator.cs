// MahjongSimulator.cs —— 纯逻辑自测：4 个 AI 自动打完一局，可批量跑用于回归
using System;
using System.Collections.Generic;

namespace TTMJ.Core
{
    using TTMJ.AI;

    public static class MahjongSimulator
    {
        public class Summary
        {
            public int Rounds;
            public int HuRounds;
            public int DrawRounds;
            public int Errors;
            public long TotalSteps;
            public int MaxSteps;
            public readonly List<string> ErrorMessages = new List<string>();

            public string Text()
            {
                float avg = Rounds > 0 ? (float)TotalSteps / Rounds : 0f;
                string s = $"模拟 {Rounds} 局：胡牌 {HuRounds}，流局 {DrawRounds}，异常 {Errors}，平均步数 {avg:0.0}，最大步数 {MaxSteps}";
                foreach (var e in ErrorMessages) s += "\n - " + e;
                return s;
            }
        }

        public static Summary RunMany(int rounds, int baseSeed = 1)
        {
            var summary = new Summary { Rounds = rounds };
            for (int i = 0; i < rounds; i++)
            {
                bool hu = false;
                int steps = RunOne(baseSeed + i, out hu, out string error);
                summary.TotalSteps += steps;
                if (steps > summary.MaxSteps) summary.MaxSteps = steps;
                if (error != null)
                {
                    summary.Errors++;
                    if (summary.ErrorMessages.Count < 10) summary.ErrorMessages.Add($"seed {baseSeed + i}: {error}");
                    continue;
                }
                if (hu) summary.HuRounds++;
                else summary.DrawRounds++;
            }
            return summary;
        }

        public static int RunOne(int seed, out bool hu, out string error)
        {
            hu = false;
            error = null;
            var rule = RuleConfig.Blood();
            rule.DiscardSeconds = 1f;
            rule.ClaimSeconds = 1f;

            var m = new MahjongMatch();
            m.Start(rule, seed, 0);
            if (rule.NeedDingque) m.AutoDingque();

            int steps = 0;
            try
            {
                while (m.State != MatchState.Settle && m.State != MatchState.End)
                {
                    if (++steps > 4000) { error = "超过 4000 步未结束"; break; }

                    switch (m.State)
                    {
                        case MatchState.Dingque:
                            m.AutoDingque();
                            break;

                        case MatchState.Discard:
                        {
                            var hand = m.Hands[m.CurrentSeat];
                            if (hand.Total % 3 == 2 && HuChecker.CanHu(hand.Counts, rule.SevenPairsAllowed))
                            {
                                var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, true, false, m.WallRemaining == 0, hand.Melds.Count == 0);
                                m.SettleHu(m.CurrentSeat, FanCalculator.TotalFan(fans));
                                hu = true;
                                break;
                            }

                            int tile = MahjongAI.ChooseDiscard(hand, m.VisibleCounts(), 2,
                                hand.HasDingque ? hand.MissSuit : (TileSuit?)null);
                            if (tile < 0 && hand.TileIds.Count > 0) tile = hand.TileIds[0];
                            if (tile < 0 || !m.Discard(m.CurrentSeat, tile))
                            {
                                error = $"出牌失败 seat={m.CurrentSeat} tile={tile}";
                            }
                            break;
                        }

                        case MatchState.Claim:
                        {
                            int code = m.PendingTile / 4;
                            bool resolved = false;

                            for (int s = 0; s < 4 && !resolved; s++)
                            {
                                if (s == m.PendingFrom) continue;
                                var h = m.Hands[s];
                                if (h.CountOf(code) >= 4) continue;
                                h.Counts[code]++;
                                bool can = HuChecker.CanHu(h.Counts, rule.SevenPairsAllowed);
                                if (!can) { h.Counts[code]--; continue; }
                                var fans = FanCalculator.Calculate(h.Counts, h.Melds, false, false, m.WallRemaining == 0, h.Melds.Count == 0);
                                h.Counts[code]--;
                                if (m.ClaimHu(s))
                                {
                                    m.SettleHu(s, FanCalculator.TotalFan(fans));
                                    hu = true;
                                    resolved = true;
                                }
                            }
                            if (resolved) break;

                            for (int s = 0; s < 4 && !resolved; s++)
                            {
                                if (s == m.PendingFrom) continue;
                                if (m.CanGang(s, code) && m.ClaimGang(s)) resolved = true;
                            }
                            for (int s = 0; s < 4 && !resolved; s++)
                            {
                                if (s == m.PendingFrom) continue;
                                if (m.CanPeng(s, code) && m.ClaimPeng(s)) resolved = true;
                            }
                            if (!resolved) m.ResolveClaim();
                            break;
                        }

                        case MatchState.Hu:
                            // 正常流程会在 Claim/自摸时 Settle；此处兜底
                            m.SettleHu(m.CurrentSeat, 1);
                            hu = true;
                            break;

                        case MatchState.Deal:
                        case MatchState.Exchange:
                        case MatchState.Draw:
                        case MatchState.Init:
                            m.Tick(1f);
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex.GetType().Name + ": " + ex.Message;
            }
            return steps;
        }
    }
}
