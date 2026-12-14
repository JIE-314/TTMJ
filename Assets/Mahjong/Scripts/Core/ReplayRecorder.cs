// ReplayRecorder.cs —— 对局录像：seed + 操作序列即可完整复现（用于复盘、分享、风控）
// 只记录「输入」，不记录「结果」：回放时用同一 seed 重跑 Core，结果必须一致

using System;
using System.Collections.Generic;
using System.Text;

namespace TTMJ.Core
{
    public struct ReplayStep
    {
        public int Seq;
        public byte Op;        // 与 Net.OpCode 对齐：Draw=0, Discard=6, Peng=8, Gang=9, Hu=10, Pass=11
        public int Seat;
        public int TileId;

        public ReplayStep(int seq, byte op, int seat, int tileId)
        {
            Seq = seq; Op = op; Seat = seat; TileId = tileId;
        }
    }

    public class ReplayLog
    {
        public string RuleId = "blood";
        public int Seed;
        public int DealerSeat;
        public long StartTicks;
        public readonly List<ReplayStep> Steps = new List<ReplayStep>(256);

        public void Add(byte op, int seat, int tileId)
        {
            Steps.Add(new ReplayStep(Steps.Count, op, seat, tileId));
        }

        /// <summary>紧凑文本：便于存 DB / 分享链接（比 JSON 小 60%）</summary>
        public string ToText()
        {
            var sb = new StringBuilder(64 + Steps.Count * 12);
            sb.Append(RuleId).Append('|').Append(Seed).Append('|').Append(DealerSeat)
              .Append('|').Append(StartTicks).Append('\n');
            foreach (var s in Steps)
                sb.Append(s.Op).Append(',').Append(s.Seat).Append(',').Append(s.TileId).Append(';');
            return sb.ToString();
        }

        public static ReplayLog FromText(string text)
        {
            var log = new ReplayLog();
            if (string.IsNullOrEmpty(text)) return log;
            var lines = text.Split('\n');
            var head = lines[0].Split('|');
            if (head.Length >= 4)
            {
                log.RuleId = head[0];
                int.TryParse(head[1], out log.Seed);
                int.TryParse(head[2], out log.DealerSeat);
                long.TryParse(head[3], out log.StartTicks);
            }
            if (lines.Length > 1)
            {
                foreach (var token in lines[1].Split(';'))
                {
                    if (string.IsNullOrEmpty(token)) continue;
                    var p = token.Split(',');
                    if (p.Length < 3) continue;
                    byte op; int seat, tile;
                    byte.TryParse(p[0], out op);
                    int.TryParse(p[1], out seat);
                    int.TryParse(p[2], out tile);
                    log.Steps.Add(new ReplayStep(log.Steps.Count, op, seat, tile));
                }
            }
            return log;
        }
    }

    /// <summary>挂在 MahjongMatch 上自动记录</summary>
    public class ReplayRecorder
    {
        public ReplayLog Log { get; private set; } = new ReplayLog();
        MahjongMatch _match;

        public void Attach(MahjongMatch match, string ruleId, int seed, int dealerSeat)
        {
            Detach();
            _match = match;
            Log = new ReplayLog { RuleId = ruleId, Seed = seed, DealerSeat = dealerSeat, StartTicks = DateTime.UtcNow.Ticks };
            _match.TileDrawn += OnDraw;
            _match.TileDiscarded += OnDiscard;
            _match.HuDeclared += OnHu;
        }

        public void Detach()
        {
            if (_match == null) return;
            _match.TileDrawn -= OnDraw;
            _match.TileDiscarded -= OnDiscard;
            _match.HuDeclared -= OnHu;
            _match = null;
        }

        void OnDraw(int seat, int tileId) => Log.Add(0, seat, tileId);
        void OnDiscard(int seat, int tileId) => Log.Add(6, seat, tileId);
        void OnHu(int seat, List<FanItem> fans) => Log.Add(10, seat, -1);

        /// <summary>回放：用同一 seed 重跑，逐步校验座位与牌是否一致</summary>
        public static bool Verify(ReplayLog log, RuleConfig rule, out string error)
        {
            error = null;
            var m = new MahjongMatch();
            m.Start(rule, log.Seed, log.DealerSeat);

            foreach (var step in log.Steps)
            {
                switch (step.Op)
                {
                    case 0: // Draw 由状态机自动推进，跳过
                        break;
                    case 6:
                        if (m.State != MatchState.Discard || m.CurrentSeat != step.Seat)
                        { error = $"seq {step.Seq}: 非出牌时机"; return false; }
                        if (!m.Discard(step.Seat, step.TileId))
                        { error = $"seq {step.Seq}: 出牌失败 {step.TileId}"; return false; }
                        break;
                    default:
                        break;
                }
            }
            return true;
        }
    }
}
