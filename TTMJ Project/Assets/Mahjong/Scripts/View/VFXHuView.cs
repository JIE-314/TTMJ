// VFXHuView.cs —— 胡牌特写：朱砂金印砸下 + 金色环 + 金雨粒子
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class VFXHuView : MonoBehaviour
    {
        public CanvasGroup group;
        public Image seal;
        public Image ring;
        public UIParticleFx particles;

        Sequence _seq;

        void Awake()
        {
            if (group) group.alpha = 0f;
        }

        public void Play()
        {
            gameObject.SetActive(true);
            if (_seq != null) _seq.Kill();
            if (group) group.alpha = 0f;
            if (seal)
            {
                seal.gameObject.SetActive(true);
                seal.rectTransform.localScale = Vector3.one * 0.58f;
                seal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                Color c = seal.color; c.a = 0f; seal.color = c;
            }
            if (ring)
            {
                ring.gameObject.SetActive(true);
                ring.rectTransform.localScale = Vector3.one * 0.7f;
                Color c = ring.color; c.a = 0f; ring.color = c;
            }

            _seq = DOTween.Sequence().SetLink(gameObject);
            if (group) _seq.Append(group.DOFade(1f, 0.12f));
            if (seal)
            {
                _seq.Join(seal.DOFade(1f, 0.16f).SetEase(Ease.OutQuad));
                _seq.Join(seal.rectTransform.DOScale(1f, 0.5f).SetEase(Ease.OutQuint));
                _seq.Join(seal.rectTransform.DORotate(Vector3.zero, 0.45f).SetEase(Ease.OutBack));
            }
            if (ring)
            {
                _seq.Join(ring.DOFade(0.55f, 0.25f));
                _seq.Join(ring.rectTransform.DOScale(1.12f, 0.7f).SetEase(Ease.OutCubic));
            }
            if (particles)
            {
                particles.Burst(Vector2.zero, 72, new Color(1f, 0.78f, 0.30f, 1f), 300f, true);
                particles.Burst(new Vector2(0f, 80f), 36, new Color(1f, 0.42f, 0.18f, 1f), 220f, false);
            }
            _seq.AppendInterval(0.7f);
            if (group) _seq.Append(group.DOFade(0f, 0.35f));
            if (seal) _seq.Join(seal.rectTransform.DOScale(1.08f, 0.35f).SetEase(Ease.InQuad));
            _seq.OnComplete(() =>
            {
                gameObject.SetActive(false);
                if (seal) seal.gameObject.SetActive(false);
                if (ring) ring.gameObject.SetActive(false);
            });
        }
    }
}
