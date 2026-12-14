// OpponentHandView.cs —— 对手手牌背面：只保留底色牌背图，避免给 13 张牌挂整套高光/阴影
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class OpponentHandView : MonoBehaviour
    {
        public Image backPrefab;
        public GameObject backTemplate;
        public Sprite backSprite;
        public TileSpriteLibrary library;
        public float step = 34f;
        public Vector2 backSize = new Vector2(42f, 58f);
        public int capacity = 15;

        readonly List<Image> _backs = new List<Image>(15);
        Image _rack;

        void EnsureRack()
        {
            if (_rack) return;
            var go = new GameObject("Rack", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2((capacity - 1) * step + backSize.x + 16f, backSize.y + 16f);
            _rack = go.GetComponent<Image>();
            _rack.color = new Color(0.02f, 0.055f, 0.04f, 0.8f);
            _rack.raycastTarget = false;
            var edge = go.AddComponent<Outline>();
            edge.effectColor = new Color(0.85f, 0.7f, 0.35f, 0.55f);
            edge.effectDistance = new Vector2(1f, -1f);
        }

        public void SetCount(int count)
        {
            count = Mathf.Clamp(count, 0, capacity);
            EnsureRack();
            Ensure(count);
            float startX = -(count - 1) * step * 0.5f;
            for (int i = 0; i < _backs.Count; i++)
            {
                var img = _backs[i];
                if (!img) continue;
                bool show = i < count;
                img.gameObject.SetActive(show);
                if (!show) continue;
                if (library && library.back) img.sprite = library.back;
                else if (backSprite) img.sprite = backSprite;
                img.rectTransform.sizeDelta = backSize;
                img.rectTransform.anchoredPosition = new Vector2(startX + i * step, 0f);
                img.rectTransform.localScale = Vector3.one;
                Color c = Color.white; c.a = 1f; img.color = c;
            }
        }

        void Ensure(int count)
        {
            while (_backs.Count < count)
            {
                Image img = null;
                if (backTemplate)
                {
                    var go = Instantiate(backTemplate, transform);
                    img = go ? go.GetComponentInChildren<Image>(true) : null;
                }
                else if (backPrefab)
                {
                    img = Instantiate(backPrefab, transform);
                }
                if (!img)
                {
                    var go = new GameObject("Back", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(transform, false);
                    img = go.GetComponent<Image>();
                    img.sprite = library && library.back ? library.back : backSprite;
                }
                img.raycastTarget = false;
                if (!img.GetComponent<Outline>())
                {
                    var outline = img.gameObject.AddComponent<Outline>();
                    outline.effectColor = new Color(0.92f, 0.76f, 0.38f, 0.9f);
                    outline.effectDistance = new Vector2(1.5f, -1.5f);
                }
                _backs.Add(img);
            }
        }

        public void PlayDeal(float delay = 0f)
        {
            for (int i = 0; i < _backs.Count; i++)
            {
                var img = _backs[i];
                if (!img || !img.gameObject.activeSelf) continue;
                img.rectTransform.DOKill();
                img.color = Color.white; // 不靠淡入保证可见，避免 Tween 被中断时牌背消失
                img.rectTransform.localScale = Vector3.one * 0.82f;
                var seq = DOTween.Sequence().SetLink(img.gameObject);
                seq.AppendInterval(delay + i * 0.012f)
                   .Append(img.rectTransform.DOScale(1f, 0.12f).SetEase(Ease.OutBack));
            }
        }

        public void Clear()
        {
            for (int i = 0; i < _backs.Count; i++)
                if (_backs[i]) _backs[i].gameObject.SetActive(false);
        }
    }
}
