// MahjongRules.cs —— 胡牌判定 / 听牌与向听 / 番型计算
// 全部为静态方法，输入的 byte[34] 为「暗手计数」，副露不参与 CanHu（每副露本身就等于一个面子）

using System;
using System.Collections.Generic;

namespace TTMJ.Core
{
    public static class HuChecker
    {
        /// <summary>3n+2 判定，含七对与十三幺</summary>
        public static bool CanHu(byte[] hand, bool allowSevenPairs = true)
        {
            int total = 0;
            for (int i = 0; i < 34; i++) total += hand[i];
            if (total % 3 != 2) return false;

            if (allowSevenPairs && IsSevenPairs(hand, total)) return true;
            if (IsThirteenOrphans(hand, total)) return true;

            for (int p = 0; p < 34; p++)
            {
                if (hand[p] < 2) continue;
                hand[p] -= 2;                        // 枚举将牌
                bool ok = Split(hand, 0);            // 拆剩下的 3n
                hand[p] += 2;
                if (ok) return true;
            }
            return false;
        }

        static bool Split(byte[] h, int start)
        {
            while (start < 34 && h[start] == 0) start++;
            if (start == 34) return true;

            if (h[start] >= 3)                        // 刻子
            {
                h[start] -= 3;
                bool ok = Split(h, start);
                h[start] += 3;
                if (ok) return true;
            }

            if (start < 27 && start % 9 <= 6 && h[start + 1] > 0 && h[start + 2] > 0) // 顺子（仅数牌）
            {
                h[start]--; h[start + 1]--; h[start + 2]--;
                bool ok = Split(h, start);
                h[start]++; h[start + 1]++; h[start + 2]++;
                if (ok) return true;
            }
            return false;
        }

        static bool IsSevenPairs(byte[] h, int total)
        {
            if (total != 14) return false;
            int pairs = 0;
            for (int i = 0; i < 34; i++)
            {
                if (h[i] % 2 != 0) return false;
                pairs += h[i] / 2;
            }
            return pairs == 7;   // 4 张按 2 对计（多数血流/血战规则允许）
        }

        static readonly int[] OrphanCodes = { 0, 8, 9, 17, 18, 26, 27, 28, 29, 30, 31, 32, 33 };

        static bool IsThirteenOrphans(byte[] h, int total)
        {
            if (total != 14) return false;
            int kinds = 0, duplicates = 0;
            foreach (var c in OrphanCodes)
            {
                if (h[c] == 0) return false;
                kinds++;
                duplicates += h[c] - 1;
            }
            for (int i = 0; i < 34; i++)
                if (Array.IndexOf(OrphanCodes, i) < 0 && h[i] > 0) return false;
            return kinds == 13 && duplicates == 1;
        }
    }

    public static class TingCalculator
    {
        /// <summary>13 张暗手 → 所有听口（code 列表）；不含剩余张数过滤</summary>
        public static List<int> GetTing(byte[] hand, bool allowSevenPairs = true)
        {
            var outs = new List<int>(8);
            int total = 0;
            for (int i = 0; i < 34; i++) total += hand[i];
            if (total % 3 != 1) return outs;

            for (int c = 0; c < 34; c++)
            {
                if (hand[c] >= 4) continue;
                hand[c]++;
                if (HuChecker.CanHu(hand, allowSevenPairs)) outs.Add(c);
                hand[c]--;
            }
            return outs;
        }

        /// <summary>听口转剩余张数：4 - 自己 - 已现（牌河 + 副露）</summary>
        public static Dictionary<int, int> GetTingWithRemaining(byte[] hand, byte[] visible)
        {
            var map = new Dictionary<int, int>();
            foreach (var code in GetTing(hand))
            {
                int left = 4 - hand[code] - visible[code];
                if (left > 0) map[code] = left;
            }
            return map;
        }

        /// <summary>标准型向听数（七对取较优），供 AI 使用</summary>
        public static int Shanten(byte[] hand, int meldCount = 0)
        {
            int best = 8;
            // 七对
            int pairs = 0;
            for (int i = 0; i < 34; i++) if (hand[i] >= 2) pairs++;
            int sp = 6 - pairs;
            if (sp < best) best = sp;

            Search(hand, 0, meldCount, 0, false, ref best);
            return best;
        }

        static void Search(byte[] h, int i, int melds, int partials, bool hasPair, ref int best)
        {
            while (i < 34 && h[i] == 0) i++;
            if (i >= 34)
            {
                int sh = 8 - 2 * melds - partials - (hasPair ? 1 : 0);
                if (sh < best) best = sh;
                return;
            }
            if (melds + partials >= 4 && hasPair)
            {
                int sh = 8 - 2 * melds - partials - 1;
                if (sh < best) best = sh;
            }

            // 刻子
            if (h[i] >= 3)
            {
                h[i] -= 3;
                Search(h, i, melds + 1, partials, hasPair, ref best);
                h[i] += 3;
            }
            // 顺子
            if (i < 27 && i % 9 <= 6 && h[i + 1] > 0 && h[i + 2] > 0)
            {
                h[i]--; h[i + 1]--; h[i + 2]--;
                Search(h, i, melds + 1, partials, hasPair, ref best);
                h[i]++; h[i + 1]++; h[i + 2]++;
            }
            // 对子（将牌 / 搭子）
            if (h[i] >= 2)
            {
                h[i] -= 2;
                if (!hasPair) Search(h, i, melds, partials, true, ref best);
                else Search(h, i, melds, partials + 1, true, ref best);
                h[i] += 2;
            }
            // 两面 / 嵌张
            if (i < 27 && i % 9 <= 7 && h[i + 1] > 0)
            {
                h[i]--; h[i + 1]--;
                Search(h, i, melds, partials + 1, hasPair, ref best);
                h[i]++; h[i + 1]++;
            }
            if (i < 27 && i % 9 <= 6 && h[i + 2] > 0)
            {
                h[i]--; h[i + 2]--;
                Search(h, i, melds, partials + 1, hasPair, ref best);
                h[i]++; h[i + 2]++;
            }
            // 跳过
            h[i]--;
            Search(h, i, melds, partials, hasPair, ref best);
            h[i]++;
        }
    }

    public struct FanItem
    {
        public string Name;
        public int Fan;
        public bool IsMultiplier;
        public FanItem(string name, int fan, bool isMultiplier = false)
        {
            Name = name; Fan = fan; IsMultiplier = isMultiplier;
        }
    }

    public static class FanCalculator
    {
        /// <summary>计算番型明细；hand 为暗手计数，melds 为副露</summary>
        public static List<FanItem> Calculate(byte[] hand, List<Meld> melds,
            bool selfDraw, bool gangKai, bool haiDi, bool menQing)
        {
            var list = new List<FanItem>(8);
            var all = new byte[34];
            Buffer.BlockCopy(hand, 0, all, 0, 34);
            if (melds != null)
            {
                foreach (var m in melds)
                    foreach (var id in m.Ids) all[id / 4]++;
            }

            int total = 0;
            for (int i = 0; i < 34; i++) total += all[i];

            if (IsSevenPairs(all, total)) list.Add(new FanItem("七对", 4));
            if (IsThirteenOrphans(all, total)) list.Add(new FanItem("十三幺", 13));

            if (IsFlush(all)) list.Add(new FanItem("清一色", 4));
            if (HasStraight(all)) list.Add(new FanItem("一条龙", 2));
            if (HasBigThreeDragons(all)) list.Add(new FanItem("大三元", 8));
            if (IsAllTriplets(all, total)) list.Add(new FanItem("碰碰胡", 2));

            if (menQing) list.Add(new FanItem("门清", 1));
            if (selfDraw) list.Add(new FanItem("自摸", 2));
            if (gangKai) list.Add(new FanItem("杠上开花", 2));
            if (haiDi) list.Add(new FanItem("海底捞月", 2));

            return list;
        }

        public static int TotalFan(List<FanItem> items)
        {
            int sum = 0;
            foreach (var it in items) sum += it.Fan;
            return sum;
        }

        static bool IsFlush(byte[] all)
        {
            int suit = -1;
            for (int i = 0; i < 27; i++)
            {
                if (all[i] == 0) continue;
                if (suit < 0) suit = i / 9;
                else if (suit != i / 9) return false;
            }
            for (int i = 27; i < 34; i++) if (all[i] > 0) return false;
            return suit >= 0;
        }

        static bool HasStraight(byte[] all)
        {
            for (int s = 0; s < 3; s++)
            {
                bool ok = true;
                for (int r = 0; r < 9; r++)
                    if (all[s * 9 + r] == 0) { ok = false; break; }
                if (ok) return true;
            }
            return false;
        }

        static bool HasBigThreeDragons(byte[] all)
        {
            // 中=31, 发=32, 白=33
            return all[31] >= 3 && all[32] >= 3 && all[33] >= 3;
        }

        static bool IsAllTriplets(byte[] all, int total)
        {
            if (total % 3 != 2) return false;
            int pairs = 0, singles = 0;
            for (int i = 0; i < 34; i++)
            {
                int n = all[i];
                if (n == 0 || n == 4) continue;   // 4 张视为一个杠（面子），不产生单张/将
                if (n % 3 == 1) singles++;
                if (n % 3 == 2) pairs++;
            }
            return singles == 0 && pairs == 1;
        }

        static bool IsSevenPairs(byte[] all, int total)
        {
            if (total != 14) return false;
            int pairs = 0;
            for (int i = 0; i < 34; i++)
            {
                if (all[i] % 2 != 0) return false;
                pairs += all[i] / 2;
            }
            return pairs == 7;
        }

        static readonly int[] Orphans = { 0, 8, 9, 17, 18, 26, 27, 28, 29, 30, 31, 32, 33 };

        static bool IsThirteenOrphans(byte[] all, int total)
        {
            if (total != 14) return false;
            int dup = 0;
            foreach (var c in Orphans)
            {
                if (all[c] == 0) return false;
                dup += all[c] - 1;
            }
            for (int i = 0; i < 34; i++)
                if (Array.IndexOf(Orphans, i) < 0 && all[i] > 0) return false;
            return dup == 1;
        }
    }
}

