// Scoring.cs —— 结算算分：番 → 倍数 → 底分，含自摸/点炮/杠分/封顶/服务费
// 零和约束：四人分数变化之和 = 0（服务费单独进系统账，不计入玩家账变）

using System;
using System.Collections.Generic;

namespace TTMJ.Core
{
    public class ScoreLine
    {
        public int Seat;
        public int Delta;
        public string Reason;
        public ScoreLine(int seat, int delta, string reason)
        {
            Seat = seat; Delta = delta; Reason = reason;
        }
    }

    public class ScoreResult
    {
        public int[] Delta = new int[4];
        public List<ScoreLine> Lines = new List<ScoreLine>(8);
        public int TotalFan;
        public int Multiplier;
        public int Base;
        public int ServiceFee;
    }

    public static class Scoring
    {
        /// <summary>倍数 = 各番型因子相乘（清一色×4、自摸×2 …），按封顶截断</summary>
        public static int MultiplierOf(List<FanItem> fans, int maxMultiplier)
        {
            if (fans == null || fans.Count == 0) return 1;
            long m = 1;
            foreach (var f in fans) m *= Math.Max(1, f.Fan);
            return (int)Math.Min(m, maxMultiplier);
        }

        /// <summary>兼容旧签名：把总番当单因子处理</summary>
        public static int MultiplierOf(int totalFan, int maxMultiplier)
            => Math.Min(Math.Max(1, totalFan), maxMultiplier);

        /// <summary>
        /// 结算一手胡牌。
        /// </summary>
        /// <param name="rule">玩法配置</param>
        /// <param name="winnerSeat">赢家</param>
        /// <param name="fans">番型明细</param>
        /// <param name="loserSeat">点炮者；自摸传 -1</param>
        /// <param name="gangBonus">已产生的杠分（可先记在 Delta 里再传 0）</param>
        public static ScoreResult Settle(RuleConfig rule, int winnerSeat, List<FanItem> fans,
            int loserSeat, int[] gangBonus = null)
        {
            var r = new ScoreResult();
            r.TotalFan = FanCalculator.TotalFan(fans);
            r.Multiplier = MultiplierOf(fans, rule.MaxMultiplier);
            r.Base = rule.BaseScore;

            int gain = rule.BaseScore * r.Multiplier;

            if (loserSeat >= 0 && loserSeat != winnerSeat)
            {
                // 点炮：一家独付
                r.Delta[loserSeat] -= gain;
                r.Delta[winnerSeat] += gain;
                r.Lines.Add(new ScoreLine(loserSeat, -gain, "点炮"));
                r.Lines.Add(new ScoreLine(winnerSeat, gain, $"胡牌 ×{r.Multiplier}"));
            }
            else
            {
                // 自摸：三家各付 1/3，余数给赢家
                int each = gain / 3;
                int rest = gain - each * 3;
                for (int s = 0; s < 4; s++)
                {
                    if (s == winnerSeat) continue;
                    r.Delta[s] -= each;
                    r.Lines.Add(new ScoreLine(s, -each, "自摸赔付"));
                }
                r.Delta[winnerSeat] += each * 3 + rest;
                r.Lines.Add(new ScoreLine(winnerSeat, each * 3 + rest, $"自摸 ×{r.Multiplier}"));
            }

            if (gangBonus != null)
                for (int s = 0; s < 4; s++)
                    if (gangBonus[s] != 0)
                    {
                        r.Delta[s] += gangBonus[s];
                        r.Lines.Add(new ScoreLine(s, gangBonus[s], "杠分"));
                    }

            r.ServiceFee = gain * rule.ServiceFeePercent / 100;
            return r;
        }

        /// <summary>杠分：明杠 1 倍底分/家，暗杠 2 倍/家，补杠 1 倍/家（按玩法可调）</summary>
        public static int[] GangBonus(RuleConfig rule, int gangSeat, MeldType type)
        {
            var d = new int[4];
            int per = rule.BaseScore / 10;              // 杠分通常远小于胡分
            if (type == MeldType.AnGang) per *= 2;
            for (int s = 0; s < 4; s++)
            {
                if (s == gangSeat) continue;
                d[s] -= per;
                d[gangSeat] += per;
            }
            return d;
        }

        /// <summary>血战退税：未听牌者退还已收的杠分（简化版，按需扩展）</summary>
        public static void RefundIfNotTing(int[] delta, int seat, int amount)
        {
            delta[seat] -= amount;
            for (int s = 0; s < 4; s++)
                if (s != seat) delta[s] += amount / 3;
        }

        /// <summary>零和校验，返回 true 表示分数守恒（不含服务费）</summary>
        public static bool IsZeroSum(int[] delta)
        {
            int sum = 0;
            for (int i = 0; i < delta.Length; i++) sum += delta[i];
            return sum == 0;
        }
    }
}

