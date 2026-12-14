// ToastView.cs —— 局内提示条：淡入 + 上浮 + 自动淡出
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class ToastView : MonoBehaviour
    {
        public CanvasGroup group;
        public Text label;
        public RectTransform body;

        Sequence _seq;

        void Awake()
        {
            if (group) group.alpha = 0f;
        }

        public void Show(string message, float duration = 1.4f)
        {
            if (!label) return;
            label.text = message;
            gameObject.SetActive(true);
            if (_seq != null) _seq.Kill();
            if (group) group.alpha = 0f;
            if (body)
            {
                body.anchoredPosition = new Vector2(0f, 8f);
                body.localScale = Vector3.one * 0.94f;
            }
            _seq = DOTween.Sequence().SetLink(gameObject);
            if (group) _seq.Join(group.DOFade(1f, 0.12f));
            if (body)
            {
                _seq.Join(body.DOAnchorPos(Vector2.zero, 0.18f).SetEase(Ease.OutCubic));
                _seq.Join(body.DOScale(1f, 0.18f).SetEase(Ease.OutBack));
            }
            _seq.AppendInterval(Mathf.Max(0.2f, duration));
            if (group) _seq.Append(group.DOFade(0f, 0.18f));
            _seq.OnComplete(() => gameObject.SetActive(false));
        }

        public void Hide()
        {
            if (_seq != null) { _seq.Kill(); _seq = null; }
            if (group) group.alpha = 0f;
            gameObject.SetActive(false);
        }
    }
}
