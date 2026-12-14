// MahjongProtocol.cs —— 网络协议骨架（服务端权威，客户端只做表现）
// 规则：客户端永不持有牌墙序列；所有关键判定（胡/杠/抢杠）由服务端裁决后广播

using System;
using System.Collections.Generic;
using TTMJ.Core;

namespace TTMJ.Net
{
    public enum OpCode : byte
    {
        Join = 1, Sit = 2, Ready = 3, Exchange = 4, Dingque = 5,
        Discard = 6, Chi = 7, Peng = 8, Gang = 9, Hu = 10, Pass = 11, Draw = 12,
        Sync = 20, Event = 21, Settle = 22, Chat = 30, Heartbeat = 40
    }

    [Serializable]
    public class NetCommand
    {
        public OpCode Op;
        public int Seat = -1;
        public int TileId = -1;
        public int[] Tiles;
        public int Seq;          // 客户端序号，服务端做幂等去重
        public string Extra;     // 预留（表情/快捷语/房间号）
    }

    [Serializable]
    public class SeatView
    {
        public int Seat;
        public int TileCount;    // 他人只下发张数，不下发牌面
        public bool Online;
        public List<int> Rivers = new List<int>();
        public List<MeldView> Melds = new List<MeldView>();
    }

    [Serializable]
    public class MeldView
    {
        public MeldType Type;
        public int[] Ids;
        public int FromSeat;
    }

    [Serializable]
    public class FrameState
    {
        public MatchState State;
        public int CurrentSeat;
        public int WallRemaining;
        public float Timer;              // 剩余秒数
        public int MySeat;
        public List<int> MyHand = new List<int>();
        public int MyDrawn = -1;         // 刚摸的牌（单独抬起来的那张）
        public int PendingTile = -1;     // 被响应中的牌
        public List<SeatView> Seats = new List<SeatView>();
        public List<ClaimOption> Claims = new List<ClaimOption>();
    }

    public enum ClaimOption : byte { None = 0, Chi = 1, Peng = 2, Gang = 4, Hu = 8, Pass = 16 }

    public interface ITransport
    {
        void Connect(string url, string token, int roomId);
        void Send(NetCommand cmd);
        void Close();

        event Action<FrameState> OnState;                    // 全量帧（进房/断线重连/关键节点）
        event Action<NetCommand> OnAction;                   // 增量动作（出牌/摸牌/副露）
        event Action<int> OnSettle;                          // 结算
        event Action<string> OnError;
    }

    /// <summary>本地单机传输：直接跑一套 MahjongMatch，仅用于离线 Demo 与 UI 联调</summary>
    public class LocalTransport : ITransport
    {
        readonly MahjongMatch _match;
        public event Action<FrameState> OnState;
        public event Action<NetCommand> OnAction;
        public event Action<int> OnSettle;
        public event Action<string> OnError;

        public LocalTransport(MahjongMatch match) { _match = match; }

        public void Connect(string url, string token, int roomId)
        {
            _match.TileDiscarded += (seat, id) => OnAction?.Invoke(new NetCommand { Op = OpCode.Discard, Seat = seat, TileId = id });
            _match.TileDrawn += (seat, id) => OnAction?.Invoke(new NetCommand { Op = OpCode.Draw, Seat = seat, TileId = id });
            _match.HuDeclared += (seat, fans) => OnAction?.Invoke(new NetCommand { Op = OpCode.Hu, Seat = seat });
        }

        public void Send(NetCommand cmd)
        {
            switch (cmd.Op)
            {
                case OpCode.Discard:
                    if (!_match.Discard(cmd.Seat, cmd.TileId)) OnError?.Invoke("非法出牌");
                    break;
                case OpCode.Gang: _match.ClaimGang(cmd.Seat); break;
                case OpCode.Peng: _match.ClaimPeng(cmd.Seat); break;
                case OpCode.Hu: _match.ClaimHu(cmd.Seat); break;
                case OpCode.Pass: _match.ResolveClaim(); break;
                case OpCode.Dingque: _match.SetDingque(cmd.Seat, (TileSuit)cmd.TileId); break;
            }
        }

        public void Close() { }
    }
}
