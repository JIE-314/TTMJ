// TileAnimator.cs —— 无插件依赖的协程动画（DOTween 缺失时的降级方案）
// 首选 TileTween.cs（DOTween）；本文件保留用于：不想引插件、或需要在 Core 外部快速验证
using System;
using System.Collections;
using UnityEngine;

namespace TTMJ.View
{
    public static class EaseUtil
    {
        public static float Linear(float t) => t;
        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
        public static float OutQuint(float t) => 1f - Mathf.Pow(1f - t, 5f);
        public static float InOutQuad(float t) => t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
        public static float OutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }

    public class TileAnimator : MonoBehaviour
    {
        [SerializeField] float defaultDuration = 0.18f;

        /// <summary>位移 + 可选缩放，返回值可用于 StartCoroutine</summary>
        public static IEnumerator Move(RectTransform rt, Vector2 to, float duration,
            Func<float, float> ease = null, Action onDone = null)
        {
            if (!rt) yield break;
            Vector2 from = rt.anchoredPosition;
            float t = 0f;
            ease = ease ?? EaseUtil.OutCubic;
            while (t < duration)
            {
                t += Time.deltaTime;
                rt.anchoredPosition = Vector2.LerpUnclamped(from, to, ease(Mathf.Clamp01(t / duration)));
                yield return null;
            }
            rt.anchoredPosition = to;
            onDone?.Invoke();
        }

        public static IEnumerator Scale(Transform tr, float from, float to, float duration,
            Func<float, float> ease = null, Action onDone = null)
        {
            if (!tr) yield break;
            float t = 0f;
            ease = ease ?? EaseUtil.OutBack;
            tr.localScale = Vector3.one * from;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.LerpUnclamped(from, to, ease(Mathf.Clamp01(t / duration)));
                tr.localScale = Vector3.one * k;
                yield return null;
            }
            tr.localScale = Vector3.one * to;
            onDone?.Invoke();
        }

        /// <summary>翻牌：前半程压扁到 0，回调换图，后半程展开</summary>
        public static IEnumerator Flip(RectTransform rt, float duration, Action swapFace)
        {
            if (!rt) yield break;
            float half = duration * 0.5f;
            float t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / half);
                rt.localScale = new Vector3(Mathf.Lerp(1f, 0.02f, k), 1f, 1f);
                yield return null;
            }
            swapFace?.Invoke();
            t = 0f;
            while (t < half)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / half);
                rt.localScale = new Vector3(Mathf.Lerp(0.02f, 1f, EaseUtil.OutBack(k)), 1f, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        /// <summary>飘字：上浮 + 淡出</summary>
        public static IEnumerator Float(CanvasGroup cg, RectTransform rt, float distance = 60f, float duration = 0.9f)
        {
            if (!cg || !rt) yield break;
            Vector2 from = rt.anchoredPosition;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                rt.anchoredPosition = from + new Vector2(0, distance * EaseUtil.OutCubic(k));
                cg.alpha = 1f - k;
                yield return null;
            }
            cg.alpha = 0f;
        }
    }
}
