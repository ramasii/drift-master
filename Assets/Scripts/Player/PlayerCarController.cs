using UnityEngine;
using UnityEngine.InputSystem;
using System;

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

        RigidbodyConstraints baseConstraints;
        float restHeightY;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            
            // Mengurangi friksi bawaan Unity agar perhitungan grip manual kita yang bekerja
            rb.linearDamping = 0.5f; 

            if (groundProbe == null) groundProbe = GetComponent<TrackGroundProbe>();
            baseConstraints = rb.constraints;   // 84: FreezePositionY | FreezeRotationX | FreezeRotationZ
            restHeightY     = transform.position.y;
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
        }

        private void OnDisable()
        {
            isDrifting = false;
            driftTimer = 0f;
            SlipAngle = 0f;
            Speed = 0f;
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
            if (speed <= 0.001f)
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
            FellOutOfTrack?.Invoke();           // hook untuk GameManager nanti
        }
    }
}