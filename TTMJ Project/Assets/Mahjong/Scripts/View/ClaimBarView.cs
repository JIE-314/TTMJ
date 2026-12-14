// ClaimBarView.cs —— 碰/杠/胡/过 操作条：只控制显示与动效，点击回调由控制器绑定
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class ClaimBarView : MonoBehaviour
    {
        public CanvasGroup group;
        public RectTransform body;
        public Button pengButton;
        public Button gangButton;
        public Button huButton;
        public Button passButton;

        Sequence _seq;

        void Awake()
        {
            if (group) group.alpha = 0f;
        }

        public void Show(bool peng, bool gang, bool hu)
        {
            if (pengButton) pengButton.gameObject.SetActive(peng);
            if (gangButton) gangButton.gameObject.SetActive(gang);
            if (huButton) huButton.gameObject.SetActive(hu);
            if (passButton) passButton.gameObject.SetActive(true);

            int n = 1;
            if (peng) n++;
            if (gang) n++;
            if (hu) n++;

            int idx = 0;
            if (peng) Place(pengButton, idx++, n);
            if (gang) Place(gangButton, idx++, n);
            if (hu) Place(huButton, idx++, n);
            Place(passButton, idx, n);

            gameObject.SetActive(true);
            if (group) group.alpha = 0f;
            if (body) body.localScale = Vector3.one * 0.92f;
            if (_seq != null) _seq.Kill();
            _seq = DOTween.Sequence().SetLink(gameObject);
            if (group) _seq.Join(group.DOFade(1f, 0.12f));
            if (body) _seq.Join(body.DOScale(1f, 0.16f).SetEase(Ease.OutBack));
        }

        static void Place(Button b, int index, int count)
        {
            if (!b) return;
            var rt = b.transform as RectTransform;
            if (rt) rt.anchoredPosition = new Vector2((index - (count - 1) * 0.5f) * 112f, 0f);
        }

        public void Hide(bool immediate = false)
        {
            if (_seq != null) { _seq.Kill(); _seq = null; }
            if (immediate || !gameObject.activeSelf)
            {
                if (group) group.alpha = 0f;
                gameObject.SetActive(false);
                return;
            }
            if (group) group.DOFade(0f, 0.12f).SetLink(gameObject);
            if (body) body.DOScale(0.94f, 0.12f).SetLink(gameObject);
            DOVirtual.DelayedCall(0.12f, () => gameObject.SetActive(false)).SetLink(gameObject);
        }
    }
}
