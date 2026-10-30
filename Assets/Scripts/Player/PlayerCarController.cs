using UnityEngine;
using UnityEngine.InputSystem;
using System;
using DG.Tweening;

namespace DriftMaster.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerCarController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float acceleration = 20f;
        [SerializeField] private float maxSpeed = 15f;
        [SerializeField] private float rotationSpeed = 360f;
        [SerializeField] private float heldYaw = 90f;
        [SerializeField] private float releasedYaw = 0f;

        [Header("Physics Grip (Friction)")]
        [Tooltip("Gaya penahan menyamping saat normal. Semakin tinggi, mobil semakin stabil (tidak licin).")]
        [SerializeField] private float normalGrip = 10f;
        [Tooltip("Gaya penahan menyamping saat drift. Semakin rendah, mobil semakin meluncur/sliding.")]
        [SerializeField] private float driftGrip = 2f;

        [Header("Drift Detection")]
        [SerializeField] private float driftSlipThreshold = 15f;
        [SerializeField] private float driftSlipReleaseAngle = 8f;
        [SerializeField] private float minDriftSpeed = 1f;
        [SerializeField] private float driftHangover = 0.4f;

        [Header("Track Contact")]
        [SerializeField] private TrackGroundProbe groundProbe;
        [Tooltip("Di bawah Y ini mobil dibekukan, menunggu GameManager 处理 player jatuh.")]
        [SerializeField] private float fallKillY = -20f;

        [Header("Visual Drift Juice (DOTween)")]
        [Tooltip("Transform car model (visual) yang akan dimiringkan rotasinya saat drift.")]
        [SerializeField] private Transform carModel;
        [Tooltip("Tambahan rotasi (derajat) pada visual car model saat drifting. Contoh: 10 derajat saat drift ke sumbu X+.")]
        [SerializeField] private float driftAngleOffset = 10f;
        [Tooltip("Durasi transisi rotasi saat mulai drifting.")]
        [SerializeField] private float driftEnterDuration = 0.2f;
        [Tooltip("Durasi transisi rotasi saat berhenti drifting (kembali ke 0).")]
        [SerializeField] private float driftExitDuration = 0.25f;
        [Tooltip("Kurva interpolasi rotasi saat mulai drifting.")]
        [SerializeField] private AnimationCurve driftCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [Tooltip("Kurva interpolasi rotasi saat kembali normal (0). Jika kosong, akan menggunakan driftCurve.")]
        [SerializeField] private AnimationCurve driftReturnCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Rigidbody rb;
        [SerializeField] private bool isDrifting;
        private float driftTimer;

        public bool IsDrifting => isDrifting;
        public float SlipAngle { get; private set; }
        public float Speed { get; private set; }

        public bool IsGrounded { get; private set; }
        public bool HasFallen  { get; private set; }
        public event Action<bool> GroundedChanged; // hook untuk UI/GameManager
        public event Action FellOutOfTrack;

        private RigidbodyConstraints baseConstraints;
        private float restHeightY;

        private Tween driftTween;
        private float currentVisualAngleOffset;
        private Vector3 initialModelLocalEuler;

        private void Reset()
        {
            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            
            // Mengurangi friksi bawaan Unity agar perhitungan grip manual kita yang bekerja
            rb.linearDamping = 0.5f; 

            if (groundProbe == null) groundProbe = GetComponent<TrackGroundProbe>();
            baseConstraints = rb.constraints;   // 84: FreezePositionY | FreezeRotationX | FreezeRotationZ
            restHeightY     = transform.position.y;

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }

            if (carModel != null)
            {
                initialModelLocalEuler = carModel.localEulerAngles;
            }
        }

        private void OnValidate()
        {
            driftSlipThreshold = Mathf.Clamp(driftSlipThreshold, 1f, 89f);
            driftSlipReleaseAngle = Mathf.Clamp(
                driftSlipReleaseAngle,
                driftSlipThreshold * 0.25f,
                driftSlipThreshold - 1f);
            minDriftSpeed = Mathf.Max(0f, minDriftSpeed);
            driftHangover = Mathf.Max(0f, driftHangover);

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

        private void OnDisable()
        {
            isDrifting = false;
            driftTimer = 0f;
            SlipAngle = 0f;
            Speed = 0f;
            ResetVisualDriftJuice();
        }

        private void OnDestroy()
        {
            KillDriftTween();
        }

        private void FixedUpdate()
        {
            if (rb == null)
                return;

            // 1) Status track
            bool grounded = groundProbe != null && groundProbe.Sample(Time.fixedDeltaTime);

            // 2) Batas bawah dunia
            if (transform.position.y < fallKillY) { FreezeAtFallLimit(); return; }

            UpdateGroundedState(grounded);

            if (!IsGrounded)
            {
                isDrifting = false; driftTimer = 0f; SlipAngle = 0f;
                Speed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
                return;
            }

            bool held = IsDriftInputHeld();
            
            // Rotasi tetap menggunakan MoveRotation untuk menjaga gaya kontrol aslinya
            Quaternion newRotation = ApplyRotation(held);

            Vector3 horizontalVelocity = GetHorizontalVelocity();
            float speed = horizontalVelocity.magnitude;
            float slipAngle = GetSlipAngle(newRotation, horizontalVelocity, speed);

            Speed = speed;
            SlipAngle = slipAngle;

            float slipLimit = isDrifting ? driftSlipReleaseAngle : driftSlipThreshold;
            bool intent = slipAngle >= slipLimit;
            bool eligible = speed >= minDriftSpeed;

            UpdateDriftTimer(intent && eligible);
            isDrifting = eligible && (intent || driftTimer > 0f);

            // Menerapkan pergerakan fisika
            ApplyPhysicsMovement(newRotation);
        }

        /// <summary>
        /// Memperbarui animasi visual kemiringan rotasi car model saat drifting menggunakan DOTween.
        /// </summary>
        private void UpdateVisualDriftJuice()
        {
            if (carModel == null) return;

            float targetOffset = 0f;
            if (isDrifting && IsGrounded && !HasFallen)
            {
                targetOffset = driftAngleOffset * GetDriftDirection();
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
        /// Menentukan arah belok/drift: +1 untuk belok ke kanan / sumbu X+, -1 untuk belok ke kiri / sumbu Z+.
        /// </summary>
        private float GetDriftDirection()
        {
            bool held = IsDriftInputHeld();
            float targetYaw = held ? heldYaw : releasedYaw;
            float currentYaw = rb != null ? rb.rotation.eulerAngles.y : transform.eulerAngles.y;
            float deltaYaw = Mathf.DeltaAngle(currentYaw, targetYaw);

            if (Mathf.Abs(deltaYaw) > 1f)
            {
                return Mathf.Sign(deltaYaw);
            }

            Vector3 flatVelocity = GetHorizontalVelocity();
            if (flatVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 forward = transform.forward;
                float crossY = Vector3.Cross(flatVelocity, forward).y;
                if (Mathf.Abs(crossY) > 0.01f)
                {
                    return Mathf.Sign(crossY);
                }
            }

            return held ? Mathf.Sign(heldYaw - releasedYaw) : Mathf.Sign(releasedYaw - heldYaw);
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
        private void ResetVisualDriftJuice()
        {
            KillDriftTween();
            currentVisualAngleOffset = 0f;
            if (carModel != null)
            {
                carModel.localEulerAngles = initialModelLocalEuler;
            }
        }

        private bool IsDriftInputHeld()
        {
            return
                (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed);
        }

        private Quaternion ApplyRotation(bool held)
        {
            float targetYaw = held ? heldYaw : releasedYaw;
            Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
            Quaternion newRotation = Quaternion.RotateTowards(
                rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newRotation);
            return newRotation;
        }

        private Vector3 GetHorizontalVelocity()
        {
            return new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        }

        private float GetSlipAngle(
            Quaternion rotation, Vector3 horizontalVelocity, float speed)
        {
            if (speed <= 0.01f)
                return 0f;

            Vector3 forward = rotation * Vector3.forward;
            return Vector3.Angle(forward, horizontalVelocity);
        }

        private void UpdateDriftTimer(bool intent)
        {
            if (intent)
                driftTimer = driftHangover;
            else if (driftTimer > 0f)
                driftTimer = Mathf.Max(0f, driftTimer - Time.fixedDeltaTime);
        }

        private void ApplyPhysicsMovement(Quaternion rotation)
        {
            Vector3 forward = rotation * Vector3.forward;
            Vector3 right = rotation * Vector3.right;

            rb.AddForce(forward * acceleration, ForceMode.Acceleration);

            Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            if (flatVelocity.magnitude > maxSpeed)
            {
                Vector3 limitedVelocity = flatVelocity.normalized * maxSpeed;
                rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, limitedVelocity.z);
            }

            float lateralSpeed = Vector3.Dot(rb.linearVelocity, right);

            float currentGrip = isDrifting ? driftGrip : normalGrip;

            Vector3 lateralFriction = -right * (lateralSpeed * currentGrip);
            rb.AddForce(lateralFriction, ForceMode.Acceleration);
        }

        private void UpdateGroundedState(bool grounded)
        {
            if (IsGrounded == grounded) return;
            IsGrounded = grounded;

            if (grounded)
            {
                rb.constraints = baseConstraints;                       // Y dikunci lagi
                transform.position = new Vector3(transform.position.x, restHeightY, transform.position.z);
                Vector3 v = rb.linearVelocity; v.y = 0f;                // buang sisa velocity jatuh
                rb.linearVelocity = v;
            }
            else
            {
                rb.constraints = baseConstraints & ~RigidbodyConstraints.FreezePositionY;
            }

            GroundedChanged?.Invoke(grounded);
        }

        private void FreezeAtFallLimit()
        {
            if (HasFallen) return;
            HasFallen = true;
            rb.constraints = baseConstraints;   // berhenti jatuh di killY
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            ResetVisualDriftJuice();
            FellOutOfTrack?.Invoke();           // hook untuk GameManager nanti
        }
    }
}
