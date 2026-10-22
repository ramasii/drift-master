using UnityEngine;

namespace DriftMaster.Player
{
    [DisallowMultipleComponent]
    public class TrackGroundProbe : MonoBehaviour
    {
        [SerializeField] private LayerMask trackMask; // 0 = auto cari layer "Track"
        [SerializeField] private float snapDistance = 0.3f;    // > 0.175 (celah mobil di atas track)
        [SerializeField] private float minGroundNormalY = 0.7f;// toleransi kemiringan ~45°
        [SerializeField] private float reattachGrace = 0.05f;  // anti-flicker (detik)

        public bool IsGrounded { get; private set; }
        public Vector3 GroundPoint { get; private set; }
        public Vector3 GroundNormal { get; private set; } = Vector3.up;

        private float bottomOffset; // jarak origin RB -> dasar collider
        private float graceTimer;

        private void Awake()
        {
            if (trackMask.value == 0)
            {
                trackMask = LayerMask.GetMask("Track");
                if (trackMask.value == 0)
                    Debug.LogWarning("Layer \"Track\" belum dibuat; probe tidak akan mendeteksi track.", this);
            }

            var col = GetComponent<Collider>();
            bottomOffset = col != null ? col.bounds.min.y - transform.position.y : 0f;
        }

        public bool Sample(float deltaTime)
        {
            bool hit = Physics.Raycast(
                transform.position + Vector3.down * bottomOffset,
                Vector3.down, out RaycastHit h,
                snapDistance, trackMask, QueryTriggerInteraction.Ignore);

            bool grounded = hit && h.normal.y >= minGroundNormalY;

            if (grounded)
            {
                graceTimer = reattachGrace;
                GroundPoint = h.point;
                GroundNormal = h.normal;
            }
            else if (graceTimer > 0f)
            {
                graceTimer -= deltaTime;
                grounded = true;
            }

            return IsGrounded = grounded;
        }

        private void OnValidate()
        {
            snapDistance     = Mathf.Max(0.05f, snapDistance);
            minGroundNormalY = Mathf.Clamp(minGroundNormalY, 0.1f, 1f);
            reattachGrace    = Mathf.Max(0f, reattachGrace);
        }
    }
}