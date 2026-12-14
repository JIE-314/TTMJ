// HandView.cs —— 自己的 13/14 张手牌：排序、重叠排列、摸牌单独抬起、点选
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.View
{
    public class HandView : MonoBehaviour
    {
        [Header("依赖")]
        public TileView tilePrefab;
        public TileSpriteLibrary library;

        [Header("布局（UI 像素）")]
        public float tileWidth = 78f;       // 单张牌显示宽度
        public float overlap = 56f;         // 相邻牌步进（< width 即重叠）
        public float drawnGap = 24f;        // 摸牌与手牌的间隔
        public float maxWidth = 1180f;      // 超宽时自动压缩步进

        readonly List<TileView> _views = new List<TileView>(16);

        public int SelectedTileId { get; private set; } = -1;

        /// <summary>渲染手牌；drawnId 为刚摸的那张（会单独放在最右侧）</summary>
        public void Render(List<int> tileIds, int drawnId = -1)
        {
            // 排序：万→筒→条→字，同编码按 Copy
            var sorted = new List<int>(tileIds);
            sorted.Sort((a, b) =>
            {
                int c = a / 4, d = b / 4;
                return c != d ? c.CompareTo(d) : (a % 4).CompareTo(b % 4);
            });

            var normal = new List<int>(sorted.Count);
            foreach (var id in sorted)
                if (id != drawnId) normal.Add(id);

            int total = normal.Count + (drawnId >= 0 ? 1 : 0);
            float step = overlap;
            float needed = step * (total - 1) + tileWidth + (drawnId >= 0 ? drawnGap : 0);
            if (needed > maxWidth && total > 1)
                step = (maxWidth - tileWidth - (drawnId >= 0 ? drawnGap : 0)) / (total - 1);

            Ensure(total);
            float x = -(step * (total - 1) + (drawnId >= 0 ? drawnGap : 0)) * 0.5f;

            for (int i = 0; i < normal.Count; i++)
            {
                var v = _views[i];
                v.gameObject.SetActive(true);
                v.Bind(normal[i], library, true);
                v.SetBasePosition(new Vector2(x, 0));
                v.ClearSelection();
                x += step;
            }

            if (drawnId >= 0)
            {
                x += drawnGap - step;
                var v = _views[total - 1];
                v.gameObject.SetActive(true);
                v.Bind(drawnId, library, true);
                v.SetBasePosition(new Vector2(x, 0));
                v.ClearSelection();
            }

            SelectedTileId = -1;
        }

        void Ensure(int count)
        {
            while (_views.Count < count)
            {
                var v = Instantiate(tilePrefab, transform);
                _views.Add(v);
            }
            for (int i = count; i < _views.Count; i++)
                _views[i].gameObject.SetActive(false);
        }

        /// <summary>点选：同一时刻只允许一张抬起</summary>
        public void Select(TileView target)
        {
            foreach (var v in _views)
                if (v != target) v.ClearSelection();
            target.ToggleSelected();
            SelectedTileId = target.IsSelected ? target.TileId : -1;
        }

        public void ClearSelection()
        {
            foreach (var v in _views) v.ClearSelection();
            SelectedTileId = -1;
        }

        /// <summary>出牌动画结束后移除该张（由 Match 状态驱动时不需要手动调用）</summary>
        public void PlayOut(TileView tile)
        {
            if (!tile) return;
            tile.gameObject.SetActive(false);
        }
    }
}
