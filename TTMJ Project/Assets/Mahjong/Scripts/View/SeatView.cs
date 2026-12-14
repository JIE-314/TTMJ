// SeatView.cs —— 四家信息卡：头像、昵称、积分、张数/定缺、回合高亮
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class SeatView : MonoBehaviour
    {
        public Image panel;
        public Image glow;
        public Image avatar;
        public Image avatarFrame;
        public Text avatarText;
        public Text nameText;
        public Text scoreText;
        public Text statusText;
        public Text dealerText;
        public CanvasGroup group;

        Color _glowBase;
        Tween _glowTween;

        void Awake()
        {
            if (glow)
            {
                _glowBase = glow.color;
                Color c = _glowBase; c.a = 0f; glow.color = c;
            }
            if (dealerText) dealerText.gameObject.SetActive(false);
        }

        public void Bind(string displayName, string initial, int score, bool isDealer, Color avatarColor)
        {
            if (nameText) nameText.text = displayName;
            if (avatarText) avatarText.text = initial;
            if (avatar) avatar.color = avatarColor;
            if (dealerText) dealerText.gameObject.SetActive(isDealer);
            SetScore(score);
        }

        public void SetDealer(bool isDealer)
        {
            if (dealerText) dealerText.gameObject.SetActive(isDealer);
        }

        public void SetScore(int score, bool animate = false)
        {
            if (!scoreText) return;
            scoreText.text = score.ToString();
            scoreText.color = score > 0 ? new Color(0.88f, 0.74f, 0.36f) :
                              score < 0 ? new Color(0.86f, 0.42f, 0.36f) :
                              new Color(0.72f, 0.78f, 0.74f);
            if (animate)
            {
                scoreText.rectTransform.DOKill();
                scoreText.rectTransform.localScale = Vector3.one;
                scoreText.rectTransform.DOPunchScale(Vector3.one * 0.08f, 0.24f, 6, 0.6f);
            }
        }

        public void SetStatus(string status)
        {
            if (statusText) statusText.text = status;
        }

        public void SetTurn(bool active)
        {
            if (!glow) return;
            if (_glowTween != null) { _glowTween.Kill(); _glowTween = null; }
            glow.DOKill();
            if (active)
            {
                Color c = _glowBase;
                c.a = 0.85f;
                glow.color = c;
                glow.rectTransform.localScale = Vector3.one * 1.02f;
                _glowTween = glow.rectTransform.DOScale(1.08f, 0.8f)
                    .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
            else
            {
                Color c = _glowBase; c.a = 0f; glow.color = c;
                glow.rectTransform.localScale = Vector3.one;
            }
        }
    }
}
