using UnityEngine;
using DG.Tweening;

namespace DriftMaster.Transition
{
    public enum WipeDirection
    {
        LeftToRight,
        RightToLeft,
        TopToBottom,
        BottomToTop
    }

    /// <summary>
    /// Tunable settings for the scene transition wipe. Edit the asset, not the code.
    /// </summary>
    [CreateAssetMenu(menuName = "DriftMaster/Scene Transition Config", fileName = "SceneTransitionConfig")]
    public class SceneTransitionConfig : ScriptableObject
    {
        [Header("Direction")]
        [Tooltip("Direction the wipe travels. Cover enters from the opposite side and reveal exits toward this side.")]
        [SerializeField] private WipeDirection direction = WipeDirection.LeftToRight;

        [Header("Look")]
        [SerializeField] private Color wipeColor = Color.black;

        [Header("Timing")]
        [SerializeField, Min(0f)] private float coverDuration = 0.45f;
        [SerializeField, Min(0f)] private float revealDuration = 0.45f;
        [Tooltip("Extra time the screen stays fully covered after the new scene has loaded.")]
        [SerializeField, Min(0f)] private float holdDuration = 0.1f;

        [Header("Easing")]
        [SerializeField] private Ease coverEase = Ease.InOutCubic;
        [SerializeField] private Ease revealEase = Ease.InOutCubic;

        public Color WipeColor => wipeColor;
        public float CoverDuration => coverDuration;
        public float RevealDuration => revealDuration;
        public float HoldDuration => holdDuration;
        public Ease CoverEase => coverEase;
        public Ease RevealEase => revealEase;

        /// <summary>Unit vector of the wipe travel direction in canvas space.</summary>
        public Vector2 DirectionVector
        {
            get
            {
                switch (direction)
                {
                    case WipeDirection.RightToLeft: return Vector2.left;
                    case WipeDirection.TopToBottom: return Vector2.down;
                    case WipeDirection.BottomToTop: return Vector2.up;
                    default: return Vector2.right;
                }
            }
        }
    }
}
