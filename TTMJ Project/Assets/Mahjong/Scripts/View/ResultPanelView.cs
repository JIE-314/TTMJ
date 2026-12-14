// ResultPanelView.cs —— 结算面板：金玉牌匾 + 番型逐条 + 四家积分 + 再来一局/返回大厅
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class ResultPanelView : MonoBehaviour
    {
        public CanvasGroup group;
        public RectTransform panel;
        public Image seal;
        public Image ring;
        public Text titleText;
        public Text subtitleText;
        public Text fanText;
        public Text scoreText;
        public Button againButton;
        public Button lobbyButton;
        public UIParticleFx particles;

        Sequence _seq;

        void Awake()
        {
            if (group)
            {
                group.alpha = 0f;
                group.blocksRaycasts = true;
                group.interactable = true;
            }
            if (seal) seal.gameObject.SetActive(false);
        }

        public void Show(string title, string subtitle, string fans, string scores, bool win)
        {
            gameObject.SetActive(true);
            var shade = transform.Find("Shade");
            if (shade) shade.SetAsFirstSibling();
            var againHit = transform.Find("AgainHit");
            if (againHit) againHit.SetAsLastSibling();
            var lobbyHit = transform.Find("LobbyHit");
            if (lobbyHit) lobbyHit.SetAsLastSibling();
            if (group)
            {
                group.blocksRaycasts = true;
                group.interactable = true;
            }
            if (_seq != null) _seq.Kill();
            if (group) group.alpha = 0f;
            if (panel) panel.localScale = Vector3.one * 0.9f;
            if (titleText) titleText.text = title;
            if (subtitleText) subtitleText.text = subtitle;
            if (fanText) fanText.text = fans;
            if (scoreText) scoreText.text = scores;

            if (seal)
            {
                seal.gameObject.SetActive(win);
                if (win)
                {
                    seal.rectTransform.localScale = Vector3.one * 0.62f;
                    Color c = seal.color; c.a = 1f; seal.color = c;
                    seal.rectTransform.DOKill();
                    seal.rectTransform.DOScale(1f, 0.55f).SetEase(Ease.OutQuint);
                    seal.rectTransform.DORotate(new Vector3(0f, 0f, -3f), 0.55f).SetEase(Ease.OutBack);
                    if (particles)
                    {
                        particles.Burst(new Vector2(0f, 150f), 48,
                            new Color(1f, 0.82f, 0.38f, 1f), 240f, true);
                    }
                }
            }
            if (ring)
            {
                ring.DOKill();
                ring.rectTransform.localScale = Vector3.one * 0.9f;
                Color c = ring.color; c.a = 0f; ring.color = c;
                ring.DOFade(0.5f, 0.35f).SetLink(gameObject);
                ring.rectTransform.DOScale(1.04f, 2.0f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
            }

            _seq = DOTween.Sequence().SetLink(gameObject);
            if (group) _seq.Join(group.DOFade(1f, 0.18f).SetEase(Ease.OutQuad));
            if (panel) _seq.Join(panel.DOScale(1f, 0.24f).SetEase(Ease.OutBack));
            _seq.Join(DOVirtual.DelayedCall(0.02f, () => { }));
            if (fanText)
            {
                fanText.rectTransform.localScale = Vector3.one;
                fanText.rectTransform.DOPunchScale(Vector3.one * 0.02f, 0.3f, 4, 0.5f)
                    .SetDelay(0.2f);
            }
        }

        public void Hide(bool immediate = false)
        {
            if (_seq != null) { _seq.Kill(); _seq = null; }
            if (seal) seal.DOKill();
            if (ring) ring.DOKill();
            if (immediate)
            {
                if (group) group.alpha = 0f;
                gameObject.SetActive(false);
                return;
            }
            if (group) group.DOFade(0f, 0.2f).SetLink(gameObject);
            if (panel) panel.DOScale(0.9f, 0.2f).SetEase(Ease.InQuad).SetLink(gameObject);
            DOVirtual.DelayedCall(0.2f, () => gameObject.SetActive(false)).SetLink(gameObject);
        }
    }
}
