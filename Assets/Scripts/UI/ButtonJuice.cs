using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace DriftMaster.UI
{
    [DisallowMultipleComponent]
    public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Target")]
        [SerializeField] private RectTransform target;

        [Header("Scales")]
        [SerializeField] private Vector3 normalScale = Vector3.one;
        [SerializeField] private Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1.1f);
        [SerializeField] private Vector3 pressScale = new Vector3(0.9f, 0.9f, 0.9f);

        [Header("Durations")]
        [SerializeField] private float hoverInDuration = 0.15f;
        [SerializeField] private float hoverOutDuration = 0.15f;
        [SerializeField] private float pressDownDuration = 0.08f;
        [SerializeField] private float pressUpDuration = 0.12f;

        [Header("Curves")]
        [SerializeField] private AnimationCurve hoverInCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve hoverOutCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve pressDownCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve pressUpCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private bool isHovered;
        private Tween activeTween;

        private void Reset()
        {
            target = GetComponent<RectTransform>();
            normalScale = transform.localScale;
            hoverScale = normalScale * 1.1f;
            pressScale = normalScale * 0.9f;
        }

        private void Awake()
        {
            if (target == null) target = GetComponent<RectTransform>();
            if (target != null) normalScale = target.localScale;
        }

        private void OnDisable()
        {
            KillTween();
            if (target != null) target.localScale = normalScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            AnimateTo(hoverScale, hoverInDuration, hoverInCurve);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            AnimateTo(normalScale, hoverOutDuration, hoverOutCurve);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            KillTween();
            activeTween = target.DOScale(pressScale, pressDownDuration).SetEase(pressDownCurve).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Vector3 destination = isHovered ? hoverScale : normalScale;
            KillTween();
            activeTween = target.DOScale(destination, pressUpDuration).SetEase(pressUpCurve).SetUpdate(true);
        }

        private void AnimateTo(Vector3 destination, float duration, AnimationCurve curve)
        {
            if (target == null) return;
            KillTween();
            activeTween = target.DOScale(destination, duration).SetEase(curve).SetUpdate(true);
        }

        private void KillTween()
        {
            if (activeTween != null && activeTween.IsActive()) activeTween.Kill();
            if (target != null) target.DOKill();
        }
    }
}