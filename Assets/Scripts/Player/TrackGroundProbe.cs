using UnityEngine;

namespace DriftMaster.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public class TrackGroundProbe : MonoBehaviour
    {
        [SerializeField] private LayerMask trackMask; // 0 = auto cari layer "Track"
        [SerializeField] private float reattachGrace = 0.05f;  // anti-flicker (detik)

        public bool IsGrounded { get; private set; }
        public Vector3 GroundPoint { get; private set; }
        public Vector3 GroundNormal { get; private set; } = Vector3.up;

        private Collider triggerCollider;
        private int overlapCount;
        private float graceTimer;

        private void Awake()
        {
            if (trackMask.value == 0)
            {
                trackMask = LayerMask.GetMask("Track");
                if (trackMask.value == 0)
                    Debug.LogWarning("Layer \"Track\" belum dibuat; probe tidak akan mendeteksi track.", this);
            }

            triggerCollider = null;
            foreach (var c in GetComponents<Collider>())
            {
                if (c.isTrigger) { triggerCollider = c; break; }
            }
            if (triggerCollider == null)
            {
                var box = gameObject.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(1f, 0.2f, 1f);
                box.center = new Vector3(0f, -0.1f, 0f);
                triggerCollider = box;
            }
        }

        private bool IsTrack(Collider other) => (trackMask.value & (1 << other.gameObject.layer)) != 0;

        private void OnTriggerEnter(Collider other)
        {
            if (IsTrack(other)) overlapCount++;
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsTrack(other)) overlapCount = Mathf.Max(0, overlapCount - 1);
        }

        public bool Sample(float deltaTime)
        {
            bool grounded = overlapCount > 0;

            if (grounded)
            {
                graceTimer = reattachGrace;
                GroundPoint = triggerCollider != null ? triggerCollider.bounds.center : transform.position;
                GroundNormal = Vector3.up;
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
            reattachGrace = Mathf.Max(0f, reattachGrace);
        }
    }
}