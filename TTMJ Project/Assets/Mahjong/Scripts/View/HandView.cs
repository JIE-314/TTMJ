// HandView.cs —— 自己的手牌：排序、重叠排列、摸牌抬起、点选、发牌/摸牌动画
// 布局全部手算，不使用 LayoutGroup，避免每帧 Rebuild。
using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace TTMJ.View
{
    public class HandView : MonoBehaviour
    {
        [Header("预制体与图库")]
        public TileView tilePrefab;
        public TileSpriteLibrary library;

        [Header("布局（1600×900 基准）")]
        public float tileWidth = 78f;
        public float overlap = 56f;
        public float drawnGap = 26f;
        public float maxWidth = 1240f;

        public event Action<TileView> TileClicked;

        readonly List<TileView> _views = new List<TileView>(18);
        public int SelectedTileId { get; private set; } = -1;
        public int ActiveCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _views.Count; i++) if (_views[i] && _views[i].gameObject.activeSelf) n++;
                return n;
            }
        }

        /// <summary>渲染手牌；drawnId 为刚摸的那张（单独放最右侧并抬起）</summary>
        public void Render(List<int> tileIds, int drawnId = -1)
        {
            if (tileIds == null) tileIds = new List<int>();
            var sorted = new List<int>(tileIds);
            sorted.Sort((a, b) =>
            {
                int c = a / 4, d = b / 4;
                return c != d ? c.CompareTo(d) : (a % 4).CompareTo(b % 4);
            });

            var normal = new List<int>(sorted.Count);
            for (int i = 0; i < sorted.Count; i++)
                if (sorted[i] != drawnId) normal.Add(sorted[i]);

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
                v.SetInteractable(true);
                v.SetBasePosition(new Vector2(x, 0));
                x += step;
            }

            if (drawnId >= 0)
            {
                x += drawnGap - step;
                var v = _views[total - 1];
                v.gameObject.SetActive(true);
                v.Bind(drawnId, library, true);
                v.SetInteractable(true);
                v.SetBasePosition(new Vector2(x, 0));
            }

            SelectedTileId = -1;
        }

        void Ensure(int count)
        {
            while (_views.Count < count)
            {
                var v = Instantiate(tilePrefab, transform);
                if (v)
                {
                    v.Clicked += HandleTileClicked;
                    _views.Add(v);
                }
            }
            for (int i = count; i < _views.Count; i++)
                if (_views[i]) _views[i].gameObject.SetActive(false);
        }

        void HandleTileClicked(TileView tile)
        {
            TileClicked?.Invoke(tile);
        }

        /// <summary>点选：同一时刻只允许一张抬起</summary>
        public void Select(TileView target)
        {
            if (!target) return;
            for (int i = 0; i < _views.Count; i++)
                if (_views[i] && _views[i] != target) _views[i].ClearSelection();
            bool selected = target.ToggleSelected();
            SelectedTileId = selected ? target.TileId : -1;
        }

        public void ClearSelection()
        {
            for (int i = 0; i < _views.Count; i++)
                if (_views[i]) _views[i].ClearSelection();
            SelectedTileId = -1;
        }

        public void SetInteractable(bool on)
        {
            for (int i = 0; i < _views.Count; i++)
                if (_views[i] && _views[i].gameObject.activeSelf) _views[i].SetInteractable(on);
        }

        public TileView GetView(int tileId)
        {
            for (int i = 0; i < _views.Count; i++)
                if (_views[i] && _views[i].gameObject.activeSelf && _views[i].TileId == tileId) return _views[i];
            return null;
        }

        /// <summary>发牌：从牌墙方向逐张飞入，间隔默认 18ms</summary>
        public void PlayDeal(Vector2 from, float perTileDelay = 0.018f)
        {
            int n = 0;
            for (int i = 0; i < _views.Count; i++)
            {
                var v = _views[i];
                if (!v || !v.gameObject.activeSelf || !v.rect) continue;
                var rt = v.rect;
                rt.DOKill();
                rt.anchoredPosition = from;
                rt.localScale = Vector3.one * 0.82f;
                if (v.group) v.group.alpha = 0f;

                var seq = DOTween.Sequence().SetLink(v.gameObject);
                seq.AppendInterval(n * perTileDelay)
                   .Append(rt.DOAnchorPos(v.BasePosition, 0.085f).SetEase(Ease.OutCubic))
                   .Join(rt.DOScale(1f, 0.085f).SetEase(Ease.OutBack));
                if (v.group) seq.Join(v.group.DOFade(1f, 0.06f));
                n++;
            }
        }

        /// <summary>摸牌：新摸的牌从牌墙飞到最右侧</summary>
        public void PlayDraw(Vector2 from)
        {
            int last = -1;
            for (int i = 0; i < _views.Count; i++)
                if (_views[i] && _views[i].gameObject.activeSelf) last = i;
            if (last < 0) return;
            var v = _views[last];
            if (!v || !v.rect) return;
            var rt = v.rect;
            rt.DOKill();
            rt.anchoredPosition = from;
            rt.localScale = Vector3.one * 0.9f;
            var seq = DOTween.Sequence().SetLink(v.gameObject);
            seq.Append(rt.DOAnchorPos(v.BasePosition, 0.14f).SetEase(Ease.OutCubic))
               .Join(rt.DOScale(1f, 0.14f).SetEase(Ease.OutBack));
        }

        public void ClearAll()
        {
            for (int i = 0; i < _views.Count; i++)
                if (_views[i]) _views[i].gameObject.SetActive(false);
            SelectedTileId = -1;
        }
    }
}
