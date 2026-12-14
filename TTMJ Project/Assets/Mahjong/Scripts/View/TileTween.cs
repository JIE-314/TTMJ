// TileTween.cs —— 基于 DOTween 的手感动画（推荐主用）
// 依赖：DOTween 免费版（Asset Store 搜 "DOTween (HOTween v2)"，导入后 Tools → Demigiant → DOTween Utility Panel → Setup）
// 约定：任何对同一 RectTransform 的新动画，先 DOKill，避免连点叠出鬼畜位移

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TTMJ.View
{
    public static class TileTween
    {
        /// <summary>位移到目标点（默认 OutCubic，180ms 出牌手感）</summary>
        public static Tween Move(RectTransform rt, Vector2 to, float duration = 0.18f,
            Ease ease = Ease.OutCubic, bool unscaled = false)
        {
            if (!rt) return null;
            rt.DOKill();
            var t = rt.DOAnchorPos(to, duration).SetEase(ease).SetLink(rt.gameObject);
            if (unscaled) t.SetUpdate(true);
            return t;
        }

        /// <summary>抬牌 / 落牌：相对当前位置上下移动</summary>
        public static Tween Raise(RectTransform rt, float offsetY = 22f, float duration = 0.09f,
            Ease ease = Ease.OutBack)
        {
            if (!rt) return null;
            rt.DOKill();
            return rt.DOAnchorPosY(rt.anchoredPosition.y + offsetY, duration)
                     .SetEase(ease)
                     .SetLink(rt.gameObject);
        }

        /// <summary>点一下的「弹一下」，用于按钮/牌面反馈</summary>
        public static Tween Punch(RectTransform rt, float strength = 1.06f, float duration = 0.18f)
        {
            if (!rt) return null;
            return rt.DOPunchScale(Vector3.one * (strength - 1f), duration, 6, 0.6f)
                     .SetLink(rt.gameObject);
        }

        /// <summary>发牌：从牌墙飞到位，带逐张延迟（52 张 × 25ms ≈ 1.8s）</summary>
        public static Sequence Deal(RectTransform rt, Vector2 from, Vector2 to,
            float delay = 0f, float duration = 0.06f)
        {
            if (!rt) return null;
            rt.DOKill();
            rt.anchoredPosition = from;
            rt.localScale = Vector3.one * 0.92f;

            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.AppendInterval(delay)
               .Append(rt.DOAnchorPos(to, duration).SetEase(Ease.Linear))
               .Join(rt.DOScale(1f, duration).SetEase(Ease.OutQuad));
            return seq;
        }

        /// <summary>翻牌：压扁 → 换图 → 弹开（摸牌 / 暗杠亮牌）</summary>
        public static Sequence Flip(RectTransform rt, float duration, Action swapFace)
        {
            if (!rt) return null;
            rt.DOKill();
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Append(rt.DOScaleX(0.02f, duration * 0.5f).SetEase(Ease.InQuad))
               .AppendCallback(() => swapFace?.Invoke())
               .Append(rt.DOScaleX(1f, duration * 0.5f).SetEase(Ease.OutBack));
            return seq;
        }

        /// <summary>胡牌印章：从 0.6 缩放砸下 + 回弹</summary>
        public static Sequence Stamp(RectTransform rt, float duration = 0.52f, Action onDone = null)
        {
            if (!rt) return null;
            rt.DOKill();
            rt.localScale = Vector3.one * 0.6f;
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Append(rt.DOScale(1.04f, duration * 0.7f).SetEase(Ease.OutQuint))
               .Append(rt.DOScale(1f, duration * 0.3f).SetEase(Ease.OutBack));
            if (onDone != null) seq.OnComplete(() => onDone());
            return seq;
        }

        /// <summary>飘字：上浮 + 淡出（需要 CanvasGroup）</summary>
        public static Sequence Float(RectTransform rt, CanvasGroup cg, float distance = 60f, float duration = 0.9f)
        {
            if (!rt || !cg) return null;
            rt.DOKill();
            cg.DOKill();
            cg.alpha = 1f;
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Join(rt.DOAnchorPosY(rt.anchoredPosition.y + distance, duration).SetEase(Ease.OutCubic))
               .Join(cg.DOFade(0f, duration).SetEase(Ease.InQuad));
            return seq;
        }

        /// <summary>弹窗：遮罩淡入 + 面板 OutBack（200ms）</summary>
        public static Sequence Popup(CanvasGroup panel, RectTransform body,
            float fade = 0.15f, float pop = 0.2f)
        {
            var seq = DOTween.Sequence().SetLink(panel.gameObject);
            panel.alpha = 0f;
            body.localScale = Vector3.one * 0.9f;
            seq.Append(panel.DOFade(1f, fade).SetEase(Ease.OutQuad))
               .Join(body.DOScale(1f, pop).SetEase(Ease.OutBack));
            return seq;
        }

        /// <summary>统一打断：换局 / 重连跳终态时必须调用</summary>
        public static void Kill(RectTransform rt, bool complete = false)
        {
            if (!rt) return;
            rt.DOKill(complete);
        }

        /// <summary>把 Graphic 的透明度一起做掉（Image / TMP_Text 通用）</summary>
        public static Tween Fade(Graphic g, float to, float duration = 0.2f, bool unscaled = false)
        {
            if (!g) return null;
            g.DOKill();
            var t = g.DOFade(to, duration).SetLink(g.gameObject);
            if (unscaled) t.SetUpdate(true);
            return t;
        }

        /// <summary>倒计时告急：每秒红一下（返回持续 Tween，切状态时 Kill）</summary>
        public static Tween Pulse(Graphic g, float duration = 1f)
        {
            if (!g) return null;
            g.DOKill();
            return g.DOFade(0.55f, duration * 0.5f)
                     .SetLoops(-1, LoopType.Yoyo)
                     .SetEase(Ease.InOutQuad)
                     .SetLink(g.gameObject);
        }
    }
}
