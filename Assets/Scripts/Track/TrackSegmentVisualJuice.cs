using UnityEngine;

namespace DriftMaster.Track
{
    /// <summary>
    /// "Position by distance": the segment sits at its real (placed) position when it is near the
    /// player car and sinks lower the farther it is from the car.
    /// The mapping is fully designer-driven through <see cref="heightByDistance"/>.
    /// The generator calls <see cref="Initialize"/> after positioning the segment.
    /// </summary>
    [DisallowMultipleComponent]
    public class TrackSegmentVisualJuice : MonoBehaviour
    {
        [Header("Position By Distance")]
        [Tooltip("Jarak (XZ, satuan world) dari player car di mana segmen sudah turun penuh. " +
                 "Sumbu X kurva dinormalisasi: 0 = tepat di player, 1 = jarak ini.")]
        [SerializeField] private float maxDistance = 40f;

        [Tooltip("Seberapa jauh segmen turun ke bawah (satuan world) saat nilai kurva = 0.")]
        [SerializeField] private float lowerDistance = 5f;

        [Tooltip("Kurva posisi berdasarkan jarak. X = jarak ternormalisasi (0 = dekat player, 1 = maxDistance). " +
                 "Y = 1 posisi sebenarnya (bisa dilewati car), Y = 0 turun penuh sejauh lowerDistance.")]
        [SerializeField] private AnimationCurve heightByDistance = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private Transform target;
        private Vector3 restingPosition;

        private void Awake()
        {
            restingPosition = transform.position;
        }

        private void OnDisable()
        {
            target = null;
            transform.position = restingPosition;
        }

        private void LateUpdate()
        {
            ApplyPosition();
        }

        /// <summary>
        /// Sets the segment's real world position and the player car used to measure distance,
        /// then applies the distance-based position immediately (no pop on the first frame).
        /// </summary>
        /// <param name="worldPosition">Real world position of the segment.</param>
        /// <param name="distanceTarget">Player car transform. Null keeps the segment at its real position.</param>
        public void Initialize(Vector3 worldPosition, Transform distanceTarget)
        {
            restingPosition = worldPosition;
            target = distanceTarget;
            ApplyPosition();
        }

        /// <summary>
        /// Places the segment at its real position and stops distance-based lowering until <see cref="Initialize"/> is called again.
        /// </summary>
        public void SnapTo(Vector3 worldPosition)
        {
            restingPosition = worldPosition;
            target = null;
            transform.position = worldPosition;
        }

        private void ApplyPosition()
        {
            if (target == null)
            {
                transform.position = restingPosition;
                return;
            }

            Vector3 offset = restingPosition - target.position;
            offset.y = 0f;

            float normalizedDistance = maxDistance > Mathf.Epsilon
                ? Mathf.Clamp01(offset.magnitude / maxDistance)
                : 1f;

            float height = heightByDistance.Evaluate(normalizedDistance);
            transform.position = restingPosition + Vector3.down * (lowerDistance * (1f - height));
        }

        private void OnValidate()
        {
            maxDistance = Mathf.Max(0f, maxDistance);
            lowerDistance = Mathf.Max(0f, lowerDistance);
        }
    }
}
