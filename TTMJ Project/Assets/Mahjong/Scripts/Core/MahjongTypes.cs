// MahjongTypes.cs —— 牌 / 副露 / 手牌（纯 C#，不依赖 UnityEngine）
// 牌编码：0-8 万1-9，9-17 筒1-9，18-26 条1-9，27-33 东南西北中发白
// 物理牌 = Code * 4 + Copy，共 136 张

using System;
using System.Collections.Generic;

namespace TTMJ.Core
{
    public enum TileSuit : byte { Wan = 0, Tong = 1, Tiao = 2, Honor = 3 }

    public readonly struct MahjongTile
    {
        public readonly byte Code;   // 0..33
        public readonly byte Copy;   // 0..3

        public MahjongTile(byte code, byte copy = 0)
        {
            Code = code;
            Copy = (byte)(copy & 3);
        }

        public TileSuit Suit => (TileSuit)(Code / 9);
        public bool IsHonor => Code >= 27;
        public int Rank => Code < 27 ? (Code % 9) + 1 : Code - 26;  // 字牌 1..7
        public int Id => Code * 4 + Copy;

        public static MahjongTile FromId(int id) =>
            new MahjongTile((byte)(id / 4), (byte)(id % 4));

        static readonly string[] Honors = { "东", "南", "西", "北", "中", "发", "白" };
        static readonly string[] SuitNames = { "万", "筒", "条" };

        public string Display
        {
            get
            {
                if (IsHonor) return Honors[Rank - 1];
                return Rank + SuitNames[(int)Suit];
            }
        }

        public override string ToString() => Display + "#" + Copy;
    }

    public enum MeldType : byte { Chi, Peng, Gang, AnGang, BuGang }

    public struct Meld
    {
        public MeldType Type;
        public int[] Ids;      // 杠为 4 张，其余 3 张
        public int FromSeat;   // 点炮者座位，-1 表示自摸/暗杠

        public Meld(MeldType type, int[] ids, int fromSeat)
        {
            Type = type;
            Ids = ids;
            FromSeat = fromSeat;
        }

        public bool IsGang => Type == MeldType.Gang || Type == MeldType.AnGang || Type == MeldType.BuGang;
    }

    /// <summary>一个座位的手牌：34 计数 + 原始 id（表现层排序用）+ 副露</summary>
    public class HandData
    {
        public readonly byte[] Counts = new byte[34];
        public readonly List<int> TileIds = new List<int>(16);
        public readonly List<Meld> Melds = new List<Meld>(4);

        public TileSuit MissSuit = TileSuit.Wan;
        public bool HasDingque = false;

        public int Total => TileIds.Count;
        public bool IsEmpty => TileIds.Count == 0;

        public void Clear()
        {
            Array.Clear(Counts, 0, Counts.Length);
            TileIds.Clear();
            Melds.Clear();
            HasDingque = false;
        }

        public void Add(int tileId)
        {
            TileIds.Add(tileId);
            Counts[tileId / 4]++;
        }

        /// <summary>移除任意的一张同编码牌</summary>
        public bool Remove(int tileId)
        {
            int code = tileId / 4;
            if (Counts[code] == 0) return false;
            Counts[code]--;
            for (int i = 0; i < TileIds.Count; i++)
            {
                if (TileIds[i] / 4 == code)
                {
                    TileIds.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public int CountOf(int code) => code >= 0 && code < 34 ? Counts[code] : 0;

        /// <summary>按 万→筒→条→字 排序，同编码按 Copy</summary>
        public void Sort()
        {
            TileIds.Sort((a, b) =>
            {
                int c = a / 4, d = b / 4;
                if (c != d) return c.CompareTo(d);
                return (a % 4).CompareTo(b % 4);
            });
        }

        public void AddMeld(Meld m)
        {
            Melds.Add(m);
            foreach (var id in m.Ids)
            {
                if (m.Type == MeldType.AnGang) continue;
                // 副露不再计入 Counts（胡判只看暗手）
            }
        }

        /// <summary>把当前暗手计数拷一份给算法用</summary>
        public byte[] SnapshotCounts()
        {
            var copy = new byte[34];
            Buffer.BlockCopy(Counts, 0, copy, 0, 34);
            return copy;
        }
    }

    public static class TileCodes
    {
        public const int CodeCount = 34;
        public const int TotalTiles = 136;

        public static bool IsValid(int code) => code >= 0 && code < CodeCount;
        public static int CodeOf(int tileId) => tileId / 4;
        public static int CopyOf(int tileId) => tileId % 4;
    }
}
