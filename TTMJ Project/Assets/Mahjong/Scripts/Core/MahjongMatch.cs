// MahjongMatch.cs —— 对局状态机（纯 C#）
// Init → Deal → (Exchange) → (Dingque) → Draw/Discard ⇄ Claim → Hu → Settle

using System;
using System.Collections.Generic;
using TTMJ.AI;

namespace TTMJ.Core
{
    public enum MatchState : byte
    {
        Init, Deal, Exchange, Dingque, Draw, Discard, Claim, Hu, Settle, End
    }

    public class MahjongMatch
    {
        public RuleConfig Rule { get; private set; }
        public readonly TileWall Wall = new TileWall();
        public readonly HandData[] Hands = new HandData[4];
        public readonly List<int>[] Rivers = new List<int>[4];
        public readonly int[] Scores = new int[4];

        public MatchState State { get; private set; } = MatchState.Init;
        public int CurrentSeat { get; private set; }
        public int DealerSeat { get; private set; }
        public float Timer { get; private set; }
        public int PendingTile { get; private set; } = -1;   // 刚打出的牌
        public int PendingFrom { get; private set; } = -1;
        public int WallRemaining => Wall.Remaining;

        public event Action<MatchState, MatchState> StateChanged;
        public event Action<int, int> TileDrawn;      // seat, tileId
        public event Action<int, int> TileDiscarded;  // seat, tileId
        public event Action<int, List<FanItem>> HuDeclared;
        public event Action Settled;

        int _dingqueDone;
        int _chan = -1; // 上一手点炮者（用于结算）

        public void Start(RuleConfig rule, int seed, int dealerSeat = 0)
        {
            Rule = rule;
            DealerSeat = CurrentSeat = dealerSeat;
            _dingqueDone = 0;
            for (int i = 0; i < 4; i++)
            {
                Hands[i] = new HandData();
                Rivers[i] = new List<int>(32);
                Scores[i] = 0;
            }
            Wall.Build(seed);
            Enter(MatchState.Deal);
        }

        /* ---------------- 主流程 ---------------- */

        void Enter(MatchState next)
        {
            MatchState prev = State;
            State = next;
            Timer = 0f;
            StateChanged?.Invoke(prev, next);

            switch (next)
            {
                case MatchState.Deal: Deal(); break;
                case MatchState.Exchange:
                    if (!Rule.ExchangeThree) Enter(Rule.NeedDingque ? MatchState.Dingque : MatchState.Discard);
                    break;
                case MatchState.Dingque:
                    if (!Rule.NeedDingque) BeginFirstTurn();
                    break;
            }
        }

        void Deal()
        {
            for (int i = 0; i < 4; i++)
            {
                int seat = (DealerSeat + i) % 4;
                int count = seat == DealerSeat ? 14 : 13;
                for (int k = 0; k < count; k++)
                {
                    int id = Wall.Draw();
                    if (id < 0) { Enter(MatchState.Settle); return; }
                    Hands[seat].Add(id);
                }
                Hands[seat].Sort();
            }
            if (Rule.ExchangeThree) Enter(MatchState.Exchange);
            else if (Rule.NeedDingque) Enter(MatchState.Dingque);
            else BeginFirstTurn();
        }

        void BeginFirstTurn()
        {
            // 庄家起手 14 张，直接进入出牌
            Enter(MatchState.Discard);
        }

        public void Tick(float dt)
        {
            if (State != MatchState.Discard && State != MatchState.Claim) return;
            Timer += dt;

            if (State == MatchState.Discard && Timer >= Rule.DiscardSeconds && Rule.AutoHostAfterTimeout)
            {
                int tile = MahjongAI.ChooseDiscard(Hands[CurrentSeat], VisibleCounts(), 1);
                Discard(CurrentSeat, tile);
            }
            if (State == MatchState.Claim && Timer >= Rule.ClaimSeconds)
                ResolveClaim();
        }

        /* ---------------- 出牌 ---------------- */

        public bool Discard(int seat, int tileId)
        {
            if (State != MatchState.Discard) return false;
            if (seat != CurrentSeat) return false;
            if (!Hands[seat].Remove(tileId)) return false;

            Rivers[seat].Add(tileId);
            PendingTile = tileId;
            PendingFrom = seat;
            TileDiscarded?.Invoke(seat, tileId);

            int code = tileId / 4;
            if (CanHuFrom(seat, code)) { Enter(MatchState.Claim); return true; }
            if (CanPengFrom(seat, code) || CanGangFrom(seat, code)) { Enter(MatchState.Claim); return true; }

            NextTurn();
            return true;
        }

        void NextTurn()
        {
            PendingTile = -1;
            PendingFrom = -1;
            CurrentSeat = (CurrentSeat + 1) % 4;
            DrawFor(CurrentSeat);
        }

        public void DrawFor(int seat)
        {
            int id = Wall.Draw();
            if (id < 0) { Enter(MatchState.Settle); return; }
            Hands[seat].Add(id);
            Hands[seat].Sort();
            TileDrawn?.Invoke(seat, id);
            Enter(MatchState.Discard);
        }

        /* ---------------- 定缺 / 换三张 ---------------- */

        public void SetDingque(int seat, TileSuit suit)
        {
            Hands[seat].MissSuit = suit;
            Hands[seat].HasDingque = true;
            _dingqueDone++;
            if (_dingqueDone >= 4)
            {
                _dingqueDone = 0;
                BeginFirstTurn();
            }
        }

        public void AutoDingque()
        {
            for (int s = 0; s < 4; s++)
            {
                int[] suitCount = new int[3];
                for (int c = 0; c < 27; c++) suitCount[c / 9] += Hands[s].Counts[c];
                int min = 0;
                for (int i = 1; i < 3; i++) if (suitCount[i] < suitCount[min]) min = i;
                SetDingque(s, (TileSuit)min);
            }
        }

        public void ConfirmExchange(int seat, int[] threeIds)
        {
            // 骨架：取三张同花色 → 交给服务端按方向交换
            // 实现时按座位成对交换：0↔2、1↔3（逆时针）
            // 这里仅做合法性校验示例
            if (threeIds == null || threeIds.Length != 3) return;
            int suit = threeIds[0] / 9;
            foreach (var id in threeIds) if (id / 9 != suit) return;
        }

        /* ---------------- 可操作性判定 ---------------- */

        public bool CanPengFrom(int fromSeat, int code)
        {
            for (int i = 1; i <= 3; i++)
                if (Hands[(fromSeat + i) % 4].CountOf(code) >= 2) return true;
            return false;
        }

        public bool CanPeng(int seat, int code) => Hands[seat].CountOf(code) >= 2;
        public bool CanGang(int seat, int code) => Hands[seat].CountOf(code) >= 3;

        public bool CanGangFrom(int fromSeat, int code)
        {
            for (int i = 1; i <= 3; i++)
                if (Hands[(fromSeat + i) % 4].CountOf(code) >= 3) return true;
            return false;
        }

        public bool CanHuFrom(int fromSeat, int code)
        {
            for (int i = 1; i <= 3; i++)
            {
                int seat = (fromSeat + i) % 4;
                var hand = Hands[seat];
                if (hand.CountOf(code) >= 4) continue;
                hand.Counts[code]++;
                bool ok = HuChecker.CanHu(hand.Counts, Rule.SevenPairsAllowed);
                hand.Counts[code]--;
                if (ok) return true;
            }
            return false;
        }

        /* ---------------- 领牌 / 过 ---------------- */

        public bool ClaimHu(int seat)
        {
            if (State != MatchState.Claim || PendingTile < 0) return false;
            int code = PendingTile / 4;
            var hand = Hands[seat];
            if (hand.CountOf(code) >= 4) return false;
            hand.Counts[code]++;
            bool ok = HuChecker.CanHu(hand.Counts, Rule.SevenPairsAllowed);
            if (!ok) { hand.Counts[code]--; return false; }

            _chan = PendingFrom;
            var fans = FanCalculator.Calculate(hand.Counts, hand.Melds, selfDraw: false, gangKai: false, haiDi: Wall.Remaining == 0, menQing: hand.Melds.Count == 0);
            hand.Counts[code]--;
            HuDeclared?.Invoke(seat, fans);
            Enter(MatchState.Hu);
            return true;
        }

        public bool ClaimPeng(int seat)
        {
            if (State != MatchState.Claim || PendingTile < 0) return false;
            int code = PendingTile / 4;
            var hand = Hands[seat];
            if (hand.CountOf(code) < 2) return false;

            var picked = new List<int>(3) { PendingTile };
            for (int k = 0; k < 2; k++)
            {
                int id = -1;
                for (int i = 0; i < hand.TileIds.Count; i++)
                    if (hand.TileIds[i] / 4 == code) { id = hand.TileIds[i]; break; }
                if (id < 0) return false;
                hand.Remove(id);
                picked.Add(id);
            }
            hand.AddMeld(new Meld(MeldType.Peng, picked.ToArray(), PendingFrom));
            Rivers[PendingFrom].RemoveAt(Rivers[PendingFrom].Count - 1);
            CurrentSeat = seat;
            PendingTile = -1;
            Enter(MatchState.Discard);
            return true;
        }

        public bool ClaimGang(int seat)
        {
            if (State != MatchState.Claim || PendingTile < 0) return false;
            int code = PendingTile / 4;
            var hand = Hands[seat];
            if (hand.CountOf(code) < 3) return false;

            var picked = new List<int>(4) { PendingTile };
            for (int k = 0; k < 3; k++)
            {
                int id = -1;
                for (int i = 0; i < hand.TileIds.Count; i++)
                    if (hand.TileIds[i] / 4 == code) { id = hand.TileIds[i]; break; }
                if (id < 0) return false;
                hand.Remove(id);
                picked.Add(id);
            }
            hand.AddMeld(new Meld(MeldType.Gang, picked.ToArray(), PendingFrom));
            Rivers[PendingFrom].RemoveAt(Rivers[PendingFrom].Count - 1);
            CurrentSeat = seat;
            PendingTile = -1;
            int id2 = Wall.DrawFromTail();
            if (id2 >= 0) { hand.Add(id2); TileDrawn?.Invoke(seat, id2); }
            Enter(MatchState.Discard);
            return true;
        }

        public void ResolveClaim()
        {
            PendingTile = -1;
            PendingFrom = -1;
            NextTurn();
        }

        /* ---------------- 结算 ---------------- */

        public void SettleHu(int winnerSeat, int totalFan)
        {
            int baseScore = Rule.BaseScore;
            int multiplier = Math.Max(1, totalFan);
            if (multiplier > Rule.MaxMultiplier) multiplier = Rule.MaxMultiplier;
            int gain = baseScore * multiplier;

            if (_chan < 0)
            {
                for (int i = 0; i < 4; i++) if (i != winnerSeat) Scores[i] -= gain / 3;
                Scores[winnerSeat] += gain;
            }
            else
            {
                Scores[_chan] -= gain;
                Scores[winnerSeat] += gain;
            }
            Enter(MatchState.Settle);
            Settled?.Invoke();
        }

        /// <summary>已现牌（牌河 + 副露），用于 AI 与听牌剩余张数；不含自己手牌</summary>
        public byte[] VisibleCounts()
        {
            var v = new byte[34];
            for (int s = 0; s < 4; s++)
            {
                foreach (var id in Rivers[s]) v[id / 4]++;
                foreach (var m in Hands[s].Melds)
                    foreach (var id in m.Ids) v[id / 4]++;
            }
            return v;
        }
    }
}
