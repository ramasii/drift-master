using UnityEngine;
using System;

namespace DriftMaster.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerCarController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private CarInputReader inputReader;
        [SerializeField] private CarDriftDetector driftDetector;
        [SerializeField] private TrackGroundProbe groundProbe;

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

        [Header("Track Contact")]
        [Tooltip("Di bawah Y ini mobil dibekukan, menunggu GameManager menangani player jatuh.")]
        [SerializeField] private float fallKillY = -20f;

        private Rigidbody rb;

        public bool IsDrifting => driftDetector != null && driftDetector.IsDrifting;
        public float SlipAngle => driftDetector != null ? driftDetector.SlipAngle : 0f;
        public float Speed => driftDetector != null ? driftDetector.Speed : (rb != null ? GetHorizontalVelocity().magnitude : 0f);

        public bool IsGrounded { get; private set; }
        public bool HasFallen  { get; private set; }
        public event Action<bool> GroundedChanged; // hook untuk UI/GameManager
        public event Action FellOutOfTrack;

        private RigidbodyConstraints baseConstraints;
        private float restHeightY;

        private void Reset()
        {
            if (inputReader == null) inputReader = GetComponent<CarInputReader>();
            if (driftDetector == null) driftDetector = GetComponent<CarDriftDetector>();
            if (groundProbe == null) groundProbe = GetComponent<TrackGroundProbe>();
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            
            // Mengurangi friksi bawaan Unity agar perhitungan grip manual kita yang bekerja
            rb.linearDamping = 0.5f; 

            if (inputReader == null) inputReader = GetComponent<CarInputReader>();
            if (driftDetector == null) driftDetector = GetComponent<CarDriftDetector>();
            if (groundProbe == null) groundProbe = GetComponent<TrackGroundProbe>();

            baseConstraints = rb.constraints;   // FreezePositionY | FreezeRotationX | FreezeRotationZ
            restHeightY     = transform.position.y;
        }

        private void OnValidate()
        {
            if (inputReader == null) inputReader = GetComponent<CarInputReader>();
            if (driftDetector == null) driftDetector = GetComponent<CarDriftDetector>();
            if (groundProbe == null) groundProbe = GetComponent<TrackGroundProbe>();
        }

        private void OnDisable()
        {
            if (driftDetector != null)
            {
                driftDetector.ResetState();
            }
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
                driftDetector?.Evaluate(rb.rotation, false, Time.fixedDeltaTime);
                return;
            }

            bool held = inputReader != null && inputReader.IsSteerHeld;
            
            // Rotasi tetap menggunakan MoveRotation untuk menjaga gaya kontrol aslinya
            Quaternion newRotation = ApplyRotation(held);

            // Evaluasi status drift via drift detector
            driftDetector?.Evaluate(newRotation, true, Time.fixedDeltaTime);

            // Menerapkan pergerakan fisika
            ApplyPhysicsMovement(newRotation);
        }

        /// <summary>
        /// Menentukan arah belok/drift: +1 untuk belok ke kanan / sumbu X+, -1 untuk belok ke kiri / sumbu Z+.
        /// </summary>
        public float GetDriftDirection()
        {
            bool held = inputReader != null && inputReader.IsSteerHeld;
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

        private void ApplyPhysicsMovement(Quaternion rotation)
        {
            Vector3 forward = rotation * Vector3.forward;
            Vector3 right = rotation * Vector3.right;

            rb.AddForce(forward * acceleration, ForceMode.Acceleration);

            Vector3 flatVelocity = GetHorizontalVelocity();
            if (flatVelocity.magnitude > maxSpeed)
            {
                Vector3 limitedVelocity = flatVelocity.normalized * maxSpeed;
                rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, limitedVelocity.z);
            }

            float lateralSpeed = Vector3.Dot(rb.linearVelocity, right);

            float currentGrip = IsDrifting ? driftGrip : normalGrip;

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
            FellOutOfTrack?.Invoke();           // hook untuk GameManager
        }
    }
}
