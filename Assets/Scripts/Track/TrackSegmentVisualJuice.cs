using DG.Tweening;
using UnityEngine;

namespace DriftMaster.Track
{
    /// <summary>
    /// Raises a pooled track segment from below into its placed position using DOTween.
    /// The generator calls <see cref="PlayRise"/> after positioning the segment.
    /// </summary>
    [DisallowMultipleComponent]
    public class TrackSegmentVisualJuice : MonoBehaviour
    {
        [Header("Rise Animation")]
        [Tooltip("Seberapa jauh segmen dimulai di bawah posisi akhirnya (satuan world).")]
        [SerializeField] private float riseDistance = 5f;

        [Tooltip("Durasi naik sampai posisi akhir (detik).")]
        [SerializeField] private float riseDuration = 0.45f;

        [Tooltip("Easing DOTween untuk gerakan naik.")]
        [SerializeField] private Ease riseEase = Ease.OutCubic;

        [Tooltip("Jeda sebelum animasi naik dimulai (detik).")]
        [SerializeField] private float startDelay;

        private Tween riseTween;
        private Vector3 restingPosition;

        private void Awake()
        {
            restingPosition = transform.position;
        }

        private void OnDisable()
        {
            KillRiseTween();
            transform.position = restingPosition;
        }

        private void OnDestroy()
        {
            KillRiseTween();
        }

        /// <summary>
        /// Starts the rise from below toward the given final world position.
        /// </summary>
        /// <param name="worldPosition">Final world position of the segment.</param>
        /// <param name="skipStartDelay">When true, the configured <see cref="startDelay"/> is ignored.</param>
        public void PlayRise(Vector3 worldPosition, bool skipStartDelay = false)
        {
            KillRiseTween();

            restingPosition = worldPosition;
            transform.position = restingPosition + Vector3.down * riseDistance;

            riseTween = transform
                .DOMove(restingPosition, riseDuration)
                .SetEase(riseEase)
                .SetDelay(skipStartDelay ? 0f : startDelay)
                .OnComplete(SnapToRestingPosition);
        }

        /// <summary>
        /// Places the segment immediately without playing the rise animation.
        /// </summary>
        public void SnapTo(Vector3 worldPosition)
        {
            KillRiseTween();

            restingPosition = worldPosition;
            transform.position = worldPosition;
        }

        private void SnapToRestingPosition()
        {
            transform.position = restingPosition;
            riseTween = null;
        }

        private void KillRiseTween()
        {
            if (riseTween != null && riseTween.IsActive())
                riseTween.Kill();

            riseTween = null;
        }

        private void OnValidate()
        {
            riseDistance = Mathf.Max(0f, riseDistance);
            riseDuration = Mathf.Max(0f, riseDuration);
            startDelay = Mathf.Max(0f, startDelay);
        }
    }
}
