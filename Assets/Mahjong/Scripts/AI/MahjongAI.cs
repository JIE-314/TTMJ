// MahjongAI.cs —— 电脑玩家：出牌、吃碰杠、听牌倾向
// 难度 1-3：1=保守（优先安全牌/字牌），3=进攻（优先向听与剩余张数）

using System;
using System.Collections.Generic;

namespace TTMJ.AI
{
    using TTMJ.Core;

    public static class MahjongAI
    {
        /// <summary>选一张要打出的牌（返回 tileId）</summary>
        public static int ChooseDiscard(HandData hand, byte[] visible, int difficulty = 2, TileSuit? missSuit = null)
        {
            var candidates = new List<int>();
            for (int c = 0; c < 34; c++) if (hand.CountOf(c) > 0) candidates.Add(c);
            if (candidates.Count == 0) return -1;

            int bestCode = candidates[0];
            float bestScore = float.MaxValue;

            foreach (var code in candidates)
            {
                // 定缺的牌必须先打
                if (missSuit.HasValue && !IsHonorCode(code) && code / 9 == (int)missSuit.Value)
                    return PickOne(hand, code);

                var temp = hand.SnapshotCounts();
                temp[code]--;
                int shanten = TingCalculator.Shanten(temp, hand.Melds.Count);

                float score = shanten * 100f;
                // 孤张字牌更该丢
                if (IsHonorCode(code) && hand.CountOf(code) == 1) score -= 8f;
                // 边张 1/9 次之
                int rank = code < 27 ? code % 9 : -1;
                if (rank == 0 || rank == 8) score -= 3f;
                // 已现越多越安全（进攻难度下权重降低）
                float safety = visible != null ? visible[code] * 0.6f : 0f;
                score -= safety * (difficulty == 1 ? 2.0f : difficulty == 2 ? 1.0f : 0.2f);
                // 剩余张数多，留作搭子
                int left = 4 - hand.CountOf(code) - (visible != null ? visible[code] : 0);
                score -= left * 0.4f * difficulty;

                if (score < bestScore) { bestScore = score; bestCode = code; }
            }
            return PickOne(hand, bestCode);
        }

        static int PickOne(HandData hand, int code)
        {
            for (int i = 0; i < hand.TileIds.Count; i++)
                if (hand.TileIds[i] / 4 == code) return hand.TileIds[i];
            return -1;
        }

        static bool IsHonorCode(int code) => code >= 27;

        /// <summary>碰：有对子且碰后不破坏唯一将牌时优先；简单版按难度阈值决定</summary>
        public static bool ShouldPeng(HandData hand, int code, int difficulty = 2)
        {
            if (hand.CountOf(code) < 2) return false;
            if (difficulty == 1) return false;          // 保守不打乱牌型
            var temp = hand.SnapshotCounts();
            temp[code] -= 2;
            int before = TingCalculator.Shanten(hand.SnapshotCounts(), hand.Melds.Count);
            int after = TingCalculator.Shanten(temp, hand.Melds.Count + 1);
            return after <= before;
        }

        /// <summary>杠：能杠就杠（杠有补牌收益），血流玩法下更积极</summary>
        public static bool ShouldGang(HandData hand, int code) => hand.CountOf(code) >= 3;

        /// <summary>胡：永远胡（血战只能胡一次，血流可继续）</summary>
        public static bool ShouldHu() => true;
    }
}
