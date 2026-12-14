// UIButtonFX.cs —— 按钮悬停/按下/点击反馈，统一走 DOTween，不依赖 Animator Controller
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TTMJ.View
{
    public class UIButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        public Graphic glow;
        public float hoverScale = 1.04f;
        public float pressScale = 0.96f;

        Button _button;
        Vector3 _baseScale;
        bool _hover;

        void Awake()
        {
            _button = GetComponent<Button>();
            _baseScale = transform.localScale;
        }

        bool CanInteract()
        {
            return !_button || _button.IsInteractable();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!CanInteract()) return;
            _hover = true;
            transform.DOKill();
            transform.DOScale(_baseScale * hoverScale, 0.12f).SetEase(Ease.OutQuad).SetLink(gameObject);
            if (glow) glow.DOFade(0.35f, 0.12f).SetLink(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hover = false;
            transform.DOKill();
            transform.DOScale(_baseScale, 0.1f).SetEase(Ease.OutQuad).SetLink(gameObject);
            if (glow) glow.DOFade(0f, 0.1f).SetLink(gameObject);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CanInteract()) return;
            transform.DOKill();
            transform.DOScale(_baseScale * pressScale, 0.07f).SetEase(Ease.OutQuad).SetLink(gameObject);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!CanInteract()) return;
            transform.DOKill();
            transform.DOScale(_baseScale * (_hover ? hoverScale : 1f), 0.1f).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!CanInteract()) return;
            var audio = GetComponentInParent<TTMJAudio>();
            if (audio) audio.Play("click");
        }
    }
}
