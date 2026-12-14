// LaiziResolver.cs —— 癞子（红中血流）扩展：把 N 张癞子当万能牌参与胡判与听牌
// 思路：先把癞子从计数里摘出来，用 wild 数量参与 DFS 拆解，而不是把红中硬塞成某一张牌

using System;
using System.Collections.Generic;

namespace TTMJ.Core
{
    public static class LaiziResolver
    {
        /// <summary>带癞子的胡牌判定。laiziCode 通常是 31（中）</summary>
        public static bool CanHu(byte[] hand, int laiziCode, bool allowSevenPairs = true)
        {
            int wild = hand[laiziCode];
            if (wild == 0) return HuChecker.CanHu(hand, allowSevenPairs);

            var h = new byte[34];
            Buffer.BlockCopy(hand, 0, h, 0, 34);
            h[laiziCode] = 0;

            int total = 0;
            for (int i = 0; i < 34; i++) total += h[i];
            int real = total + wild;
            if (real % 3 != 2) return false;

            if (allowSevenPairs && SevenPairs(h, wild)) return true;

            // 枚举将牌：用 2 张实牌 / 1 实 + 1 癞 / 2 癞
            for (int p = 0; p < 34; p++)
            {
                if (h[p] >= 2)
                {
                    h[p] -= 2;
                    bool ok = Split(h, 0, wild);
                    h[p] += 2;
                    if (ok) return true;
                }
                else if (h[p] == 1 && wild >= 1)
                {
                    h[p] = 0;
                    bool ok = Split(h, 0, wild - 1);
                    h[p] = 1;
                    if (ok) return true;
                }
            }
            if (wild >= 2)
            {
                bool ok = Split(h, 0, wild - 2);   // 两张癞子做将
                if (ok) return true;
            }
            return false;
        }

        /// <summary>13 张（含癞子）→ 听口</summary>
        public static List<int> GetTing(byte[] hand, int laiziCode, bool allowSevenPairs = true)
        {
            var outs = new List<int>(8);
            int total = 0;
            for (int i = 0; i < 34; i++) total += hand[i];
            if (total % 3 != 1) return outs;

            for (int c = 0; c < 34; c++)
            {
                if (hand[c] >= 4) continue;
                hand[c]++;
                if (CanHu(hand, laiziCode, allowSevenPairs)) outs.Add(c);
                hand[c]--;
            }
            return outs;
        }

        static bool Split(byte[] h, int start, int wild)
        {
            while (start < 34 && h[start] == 0) start++;
            if (start >= 34) return wild % 3 == 0;   // 剩下癞子只能 3 张一组

            // 刻子：用 k 张实牌 + (3-k) 张癞子
            int maxTake = Math.Min(3, (int)h[start]);
            for (int take = maxTake; take >= 0; take--)
            {
                int need = 3 - take;
                if (wild < need) continue;
                h[start] -= (byte)take;
                bool ok = Split(h, start, wild - need);
                h[start] += (byte)take;
                if (ok) return true;
            }

            // 顺子（仅数牌）：三位里哪些用实牌，其余用癞子
            if (start < 27 && start % 9 <= 6)
            {
                for (int mask = 0; mask < 8; mask++)
                {
                    int cost = 0;
                    bool feasible = true;
                    for (int k = 0; k < 3; k++)
                    {
                        bool useReal = ((mask >> k) & 1) == 1;
                        if (useReal) { if (h[start + k] == 0) { feasible = false; break; } }
                        else cost++;
                    }
                    if (!feasible || cost > wild) continue;
                    for (int k = 0; k < 3; k++)
                        if (((mask >> k) & 1) == 1) h[start + k]--;
                    bool ok = Split(h, start, wild - cost);
                    for (int k = 0; k < 3; k++)
                        if (((mask >> k) & 1) == 1) h[start + k]++;
                    if (ok) return true;
                }
            }

            // 跳过这张（留作后续顺子的中间张）
            h[start]--;
            bool skipped = Split(h, start, wild);
            h[start]++;
            return skipped;
        }

        static bool SevenPairs(byte[] h, int wild)
        {
            int pairs = 0, singles = 0, total = 0;
            for (int i = 0; i < 34; i++)
            {
                total += h[i];
                pairs += h[i] / 2;
                singles += h[i] % 2;
            }
            if (total + wild != 14) return false;
            for (int x = 0; x <= Math.Min(singles, wild); x++)   // 用 x 张癞子配单张
            {
                int rest = wild - x;
                if (rest % 2 != 0) continue;
                if (pairs + x + rest / 2 == 7) return true;
            }
            return false;
        }
    }
}
