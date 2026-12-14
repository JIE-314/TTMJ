// UIIdleFloat.cs —— 标题/徽章/悬浮牌的呼吸与漂浮
using DG.Tweening;
using UnityEngine;

namespace TTMJ.View
{
    public class UIIdleFloat : MonoBehaviour
    {
        public float amplitude = 8f;
        public float duration = 2.4f;
        public float delay = 0f;
        public float rotateAmplitude = 0f;

        void Start()
        {
            var rt = transform as RectTransform;
            if (!rt) return;
            float baseY = rt.anchoredPosition.y;
            var seq = DOTween.Sequence().SetLink(gameObject);
            seq.AppendInterval(delay);
            seq.Append(rt.DOAnchorPosY(baseY + amplitude, duration).SetEase(Ease.InOutSine))
               .Append(rt.DOAnchorPosY(baseY, duration).SetEase(Ease.InOutSine))
               .SetLoops(-1, LoopType.Restart);
            if (Mathf.Abs(rotateAmplitude) > 0.01f)
            {
                float baseRot = rt.localEulerAngles.z;
                rt.DORotate(new Vector3(0f, 0f, baseRot + rotateAmplitude), duration * 1.4f)
                    .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
        }
    }
}
