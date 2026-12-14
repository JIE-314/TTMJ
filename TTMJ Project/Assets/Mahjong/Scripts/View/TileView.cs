// TileView.cs —— 单张牌的表现层（预制体版）
// 设计：牌面 / 侧影 / 金色选中光 / 选中描边 四层，全部由 Tile.prefab 序列化引用。
using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TTMJ.View
{
    /// <summary>单张牌：只负责显示、点选反馈与点击转发，不含任何麻将规则判断。</summary>
    public class TileView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("预制体引用")]
        public Image face;
        public Image shadow;
        public Image glow;
        public Image border;
        public CanvasGroup group;
        public RectTransform rect;

        public event Action<TileView> Clicked;

        public int TileId { get; private set; } = -1;
        public int Code { get { return TileId / 4; } }
        public bool FaceUp { get; private set; } = true;
        public bool IsSelected { get; private set; }
        public RectTransform Rect { get { return rect != null ? rect : (RectTransform)transform; } }

        Vector2 _basePos;
        bool _interactable = true;
        bool _hover;

        void Awake()
        {
            if (!rect) rect = transform as RectTransform;
            if (!group) group = GetComponent<CanvasGroup>();
        }

        public void Bind(int tileId, TileSpriteLibrary lib, bool faceUp = true)
        {
            TileId = tileId;
            FaceUp = faceUp;
            if (face && lib)
            {
                face.enabled = true;
                face.sprite = faceUp ? lib.FaceOf(tileId / 4) : lib.back;
            }
            if (shadow) shadow.enabled = faceUp;
            SetSelected(false, false);
        }

        public void SetFaceUp(bool up, TileSpriteLibrary lib)
        {
            FaceUp = up;
            if (face && lib) face.sprite = up ? lib.FaceOf(TileId / 4) : lib.back;
            if (shadow) shadow.enabled = up;
        }

        public void SetInteractable(bool on)
        {
            _interactable = on;
            if (face) face.raycastTarget = on;
            if (!on && _hover)
            {
                _hover = false;
                if (!IsSelected && rect) rect.DOScale(1f, 0.08f).SetLink(gameObject);
            }
        }

        public void SetBasePosition(Vector2 pos)
        {
            _basePos = pos;
            if (!rect) return;
            rect.DOKill();
            rect.anchoredPosition = pos;
            rect.localScale = Vector3.one;
            SetGlow(false, false);
        }

        public Vector2 BasePosition { get { return _basePos; } }

        public bool ToggleSelected()
        {
            SetSelected(!IsSelected, true);
            return IsSelected;
        }

        public void SetSelected(bool selected, bool animate)
        {
            IsSelected = selected;
            if (!rect) return;

            rect.DOKill();
            float targetY = _basePos.y + (selected ? 24f : 0f);
            if (animate)
            {
                rect.DOAnchorPosY(targetY, selected ? 0.12f : 0.10f)
                    .SetEase(selected ? Ease.OutBack : Ease.OutCubic)
                    .SetLink(gameObject);
                rect.DOScale(selected ? 1.045f : 1f, 0.12f)
                    .SetEase(Ease.OutQuad)
                    .SetLink(gameObject);
            }
            else
            {
                rect.anchoredPosition = new Vector2(_basePos.x, targetY);
                rect.localScale = Vector3.one;
            }
            SetGlow(selected, animate);
        }

        void SetGlow(bool on, bool animate)
        {
            if (glow)
            {
                glow.DOKill();
                if (animate)
                    glow.DOFade(on ? 0.95f : 0f, 0.12f).SetEase(Ease.OutQuad).SetLink(gameObject);
                else
                {
                    Color c = glow.color; c.a = on ? 0.95f : 0f; glow.color = c;
                }
            }
            if (border)
            {
                border.DOKill();
                if (animate)
                    border.DOFade(on ? 0.85f : 0f, 0.12f).SetEase(Ease.OutQuad).SetLink(gameObject);
                else
                {
                    Color c = border.color; c.a = on ? 0.85f : 0f; border.color = c;
                }
            }
        }

        public void ClearSelection()
        {
            SetSelected(false, false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_interactable) Clicked?.Invoke(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_interactable || IsSelected || !rect) return;
            _hover = true;
            rect.DOKill();
            rect.DOScale(1.025f, 0.09f).SetEase(Ease.OutQuad).SetLink(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_hover) return;
            _hover = false;
            if (rect && !IsSelected)
                rect.DOScale(1f, 0.08f).SetEase(Ease.OutQuad).SetLink(gameObject);
        }
    }
}
