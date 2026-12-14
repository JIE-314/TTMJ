// TableLayout.cs —— 牌桌布局的唯一计算源：座位锚点、手牌步进、牌河格位
// 所有坐标以「设计分辨率 1600×900」为基准，UI 由 CanvasScaler 缩放

using UnityEngine;
using TTMJ.Core;

namespace TTMJ.View
{
    public class TableLayout : MonoBehaviour
    {
        [Header("设计基准")]
        public float designWidth = 1600f;
        public float designHeight = 900f;

        [Header("桌台")]
        public float tableWidth = 1180f;
        public float tableHeight = 620f;

        [Header("手牌")]
        public float handTileWidth = 78f;
        public float handStep = 56f;
        public float handMaxWidth = 1240f;
        public float drawnGap = 24f;

        [Header("牌河")]
        public float riverTileWidth = 52f;
        public float riverColStep = 56f;
        public float riverRowStep = 76f;
        public int riverCols = 8;

        public float Scale => Mathf.Min(Screen.width / designWidth, Screen.height / designHeight);

        /// <summary>座位 0 自己(底) / 1 右 / 2 对 / 3 左</summary>
        public Vector2 SeatAnchor(int seat)
        {
            switch (seat)
            {
                case 0: return new Vector2(0, -tableHeight * 0.5f - 90f);
                case 1: return new Vector2(tableWidth * 0.5f + 80f, 0);
                case 2: return new Vector2(0, tableHeight * 0.5f + 70f);
                case 3: return new Vector2(-tableWidth * 0.5f - 80f, 0);
                default: return Vector2.zero;
            }
        }

        /// <summary>手牌第 i 张的位置（自动压缩步进，保证不超宽）</summary>
        public Vector2 HandPosition(int index, int total, int drawnIndex = -1)
        {
            float step = handStep;
            float needed = step * (total - 1) + handTileWidth + (drawnIndex >= 0 ? drawnGap : 0);
            if (needed > handMaxWidth && total > 1)
                step = (handMaxWidth - handTileWidth - (drawnIndex >= 0 ? drawnGap : 0)) / (total - 1);

            float x = -(step * (total - 1) + (drawnIndex >= 0 ? drawnGap : 0)) * 0.5f + index * step;
            return new Vector2(x, 0);
        }

        /// <summary>牌河格位：按 8 列换行，超出部分向上（自己）/向下（对手）</summary>
        public Vector2 RiverPosition(int seat, int index)
        {
            int col = index % riverCols;
            int row = index / riverCols;
            float x = (col - (riverCols - 1) * 0.5f) * riverColStep;
            float y = -row * riverRowStep;

            switch (seat)
            {
                case 0: return new Vector2(x, -tableHeight * 0.5f + 60f + y + row * riverRowStep); // 向上排
                case 2: return new Vector2(-x, tableHeight * 0.5f - 60f - y - row * riverRowStep);
                case 1: return new Vector2(tableWidth * 0.5f - 60f - row * riverRowStep, -x);
                case 3: return new Vector2(-tableWidth * 0.5f + 60f + row * riverRowStep, x);
                default: return Vector2.zero;
            }
        }

        /// <summary>副露区位置（贴各自牌河外侧）</summary>
        public Vector2 MeldAnchor(int seat)
        {
            switch (seat)
            {
                case 0: return new Vector2(-tableWidth * 0.5f + 20f, -tableHeight * 0.5f + 20f);
                case 2: return new Vector2(tableWidth * 0.5f - 20f, tableHeight * 0.5f - 20f);
                case 1: return new Vector2(tableWidth * 0.5f - 20f, -tableHeight * 0.5f + 20f);
                case 3: return new Vector2(-tableWidth * 0.5f + 20f, tableHeight * 0.5f - 20f);
                default: return Vector2.zero;
            }
        }

        /// <summary>旋转角：对手 180°，左右 90°/270°</summary>
        public float SeatRotation(int seat)
        {
            switch (seat)
            {
                case 0: return 0f;
                case 1: return -90f;
                case 2: return 180f;
                case 3: return 90f;
                default: return 0f;
            }
        }
    }
}
