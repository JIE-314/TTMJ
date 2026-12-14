// TileWall.cs —— 牌墙：生成、洗牌、发牌、余量
using System;

namespace TTMJ.Core
{
    public class TileWall
    {
        readonly int[] _ids = new int[TileCodes.TotalTiles];
        int _cursor;

        public int Remaining => TileCodes.TotalTiles - _cursor;
        public int Cursor => _cursor;

        /// <summary>建墙并洗牌。seed 必须由服务端下发，客户端不要自己生成。</summary>
        public void Build(int seed)
        {
            for (int i = 0; i < _ids.Length; i++) _ids[i] = i;
            Shuffle(seed);
            _cursor = 0;
        }

        public void Shuffle(int seed)
        {
            // xorshift：可复现，便于单测与回放；正式服由服务端独占随机源
            uint s = (uint)seed;
            if (s == 0) s = 2463534242u;
            for (int i = _ids.Length - 1; i > 0; i--)
            {
                s ^= s << 13; s ^= s >> 17; s ^= s << 5;
                int j = (int)(s % (uint)(i + 1));
                int tmp = _ids[i];
                _ids[i] = _ids[j];
                _ids[j] = tmp;
            }
        }

        /// <summary>从墙头摸一张，返回 tileId；空墙返回 -1</summary>
        public int Draw()
        {
            if (_cursor >= _ids.Length) return -1;
            return _ids[_cursor++];
        }

        /// <summary>调试用：导出剩余序列（正式服不下发给客户端）</summary>
        public int[] PeekRemaining()
        {
            int n = _ids.Length - _cursor;
            var arr = new int[n];
            Array.Copy(_ids, _cursor, arr, 0, n);
            return arr;
        }

        /// <summary>从墙尾补一张（杠后补牌用），返回 tileId；空墙返回 -1</summary>
        public int DrawFromTail()
        {
            if (_cursor >= _ids.Length) return -1;
            int tail = _ids.Length - 1;
            int v = _ids[tail];
            // 把尾牌与当前游标交换，保证不会再被摸到
            _ids[tail] = _ids[_cursor];
            _ids[_cursor] = v;
            _cursor++;
            return v;
        }
    }
}
