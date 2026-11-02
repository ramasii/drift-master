using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace DriftMaster.Transition
{
    /// <summary>
    /// View for the transition: owns the full-screen image and tweens it
    /// onto the screen (cover) and off the screen (reveal). Knows nothing about scene loading.
    /// </summary>
    public class ScreenWipe : MonoBehaviour
    {
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Image panelImage;

        private Tween activeTween;

        /// <summary>Slide the image from off-screen onto the screen until it covers everything.</summary>
        public Tween Cover(SceneTransitionConfig config)
        {
            Prepare(config);
            panel.anchoredPosition = -TravelOffset(config);
            panel.gameObject.SetActive(true);

            return Play(panel.DOAnchorPos(Vector2.zero, config.CoverDuration).SetEase(config.CoverEase));
        }

        /// <summary>Slide the image off the opposite side of the screen, then hide it.</summary>
        public Tween Reveal(SceneTransitionConfig config)
        {
            Prepare(config);
            panel.anchoredPosition = Vector2.zero;
            panel.gameObject.SetActive(true);

            return Play(panel.DOAnchorPos(TravelOffset(config), config.RevealDuration)
                .SetEase(config.RevealEase)
                .OnComplete(Hide));
        }

        public void Hide()
        {
            KillActive();
            if (panel != null) panel.gameObject.SetActive(false);
        }

        private void OnDestroy() => KillActive();

        private void Prepare(SceneTransitionConfig config)
        {
            KillActive();
            if (panelImage != null) panelImage.color = config.WipeColor;
        }

        private Vector2 TravelOffset(SceneTransitionConfig config)
        {
            Vector2 size = canvasRect.rect.size;
            Vector2 dir = config.DirectionVector;
            return new Vector2(dir.x * size.x, dir.y * size.y);
        }

        private Tween Play(Tween tween)
        {
            activeTween = tween.SetUpdate(true).SetLink(gameObject);
            return activeTween;
        }

        private void KillActive()
        {
            if (activeTween != null && activeTween.IsActive()) activeTween.Kill();
            activeTween = null;
        }
    }
}
