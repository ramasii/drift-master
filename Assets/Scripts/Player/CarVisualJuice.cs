using UnityEngine;
using DG.Tweening;

namespace DriftMaster.Player
{
    /// <summary>
    /// Handles visual tilt/roll animations for the car model during drifting using DOTween.
    /// Separated from PlayerCarController to keep physics and visual presentation decoupled.
    /// </summary>
    [DisallowMultipleComponent]
    public class CarVisualJuice : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Controller mobil pemain untuk membaca state drift dan arah perputaran.")]
        [SerializeField] private PlayerCarController carController;

        [Tooltip("Transform car model (visual) yang akan dimiringkan rotasinya saat drift.")]
        [SerializeField] private Transform carModel;

        [Header("Tilt Settings (DOTween)")]
        [Tooltip("Tambahan rotasi (derajat) pada visual car model saat drifting.")]
        [SerializeField] private float driftAngleOffset = 10f;

        [Tooltip("Durasi transisi rotasi saat mulai drifting.")]
        [SerializeField] private float driftEnterDuration = 0.2f;

        [Tooltip("Durasi transisi rotasi saat berhenti drifting (kembali ke 0).")]
        [SerializeField] private float driftExitDuration = 0.25f;

        [Tooltip("Kurva interpolasi rotasi saat mulai drifting.")]
        [SerializeField] private AnimationCurve driftCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Kurva interpolasi rotasi saat kembali normal (0). Jika kosong, akan menggunakan driftCurve.")]
        [SerializeField] private AnimationCurve driftReturnCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Tween driftTween;
        private float currentVisualAngleOffset;
        private Vector3 initialModelLocalEuler;

        private void Reset()
        {
            if (carController == null)
            {
                carController = GetComponent<PlayerCarController>();
            }

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }
        }

        private void Awake()
        {
            if (carController == null)
            {
                carController = GetComponent<PlayerCarController>();
            }

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }

            if (carModel != null)
            {
                initialModelLocalEuler = carModel.localEulerAngles;
            }
        }

        private void OnEnable()
        {
            if (carController != null)
            {
                carController.FellOutOfTrack += ResetVisualDriftJuice;
            }
        }

        private void OnDisable()
        {
            if (carController != null)
            {
                carController.FellOutOfTrack -= ResetVisualDriftJuice;
            }

            ResetVisualDriftJuice();
        }

        private void OnDestroy()
        {
            KillDriftTween();
        }

        private void OnValidate()
        {
            driftEnterDuration = Mathf.Max(0.01f, driftEnterDuration);
            driftExitDuration = Mathf.Max(0.01f, driftExitDuration);

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }
        }

        private void Update()
        {
            UpdateVisualDriftJuice();
        }

        /// <summary>
        /// Memperbarui animasi visual kemiringan rotasi car model saat drifting menggunakan DOTween.
        /// </summary>
        private void UpdateVisualDriftJuice()
        {
            if (carModel == null || carController == null) return;

            float targetOffset = 0f;
            if (carController.IsDrifting && carController.IsGrounded && !carController.HasFallen)
            {
                targetOffset = driftAngleOffset * carController.GetDriftDirection();
            }

            // Hanya jalankan tween jika target rotasi offset berubah
            if (Mathf.Abs(targetOffset - currentVisualAngleOffset) > 0.01f)
            {
                currentVisualAngleOffset = targetOffset;
                KillDriftTween();

                bool enteringDrift = Mathf.Abs(targetOffset) > 0.01f;
                float duration = enteringDrift ? driftEnterDuration : driftExitDuration;
                AnimationCurve activeCurve = enteringDrift
                    ? (driftCurve != null && driftCurve.length > 0 ? driftCurve : AnimationCurve.EaseInOut(0f, 0f, 1f, 1f))
                    : (driftReturnCurve != null && driftReturnCurve.length > 0 ? driftReturnCurve : driftCurve);

                Vector3 targetEuler = new Vector3(
                    initialModelLocalEuler.x,
                    initialModelLocalEuler.y + targetOffset,
                    initialModelLocalEuler.z);

                driftTween = carModel.DOLocalRotate(targetEuler, duration, RotateMode.Fast);

                if (activeCurve != null && activeCurve.length > 0)
                {
                    driftTween.SetEase(activeCurve);
                }
            }
        }

        /// <summary>
        /// Menghentikan tween drift aktif jika ada.
        /// </summary>
        private void KillDriftTween()
        {
            if (driftTween != null && driftTween.IsActive())
            {
                driftTween.Kill();
            }
            driftTween = null;
        }

        /// <summary>
        /// Mengembalikan rotasi visual car model ke rotasi awal.
        /// </summary>
        public void ResetVisualDriftJuice()
        {
            KillDriftTween();
            currentVisualAngleOffset = 0f;
            if (carModel != null)
            {
                carModel.localEulerAngles = initialModelLocalEuler;
            }
        }
    }
}
