using System;
using UnityEngine;

namespace DriftMaster.Player
{
    /// <summary>
    /// Evaluates slip angle, drift conditions, hangover timings, and tracks drift states for a vehicle.
    /// Decouples drift analytics and state from raw motor physics.
    /// </summary>
    [DisallowMultipleComponent]
    public class CarDriftDetector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody rb;

        [Header("Drift Thresholds")]
        [Tooltip("Minimum slip angle (degrees) required to initiate a drift.")]
        [SerializeField] private float driftSlipThreshold = 15f;

        [Tooltip("Slip angle (degrees) below which drift state is dropped.")]
        [SerializeField] private float driftSlipReleaseAngle = 8f;

        [Tooltip("Minimum speed required to be eligible for drifting.")]
        [SerializeField] private float minDriftSpeed = 1f;

        [Tooltip("Time window (seconds) to sustain drift state across transient slip drops.")]
        [SerializeField] private float driftHangover = 0.4f;

        private float driftTimer;

        /// <summary>
        /// True if the car is currently meeting drift conditions or in drift hangover.
        /// </summary>
        public bool IsDrifting { get; private set; }

        /// <summary>
        /// Current angle in degrees between the car's forward vector and its actual velocity vector.
        /// </summary>
        public float SlipAngle { get; private set; }

        /// <summary>
        /// Current horizontal speed of the vehicle.
        /// </summary>
        public float Speed { get; private set; }

        /// <summary>
        /// Invoked when the car transitions from non-drifting to drifting.
        /// </summary>
        public event Action DriftStarted;

        /// <summary>
        /// Invoked when the car transitions from drifting to non-drifting.
        /// </summary>
        public event Action DriftEnded;

        /// <summary>
        /// Invoked whenever the drift state changes with the new boolean state.
        /// </summary>
        public event Action<bool> DriftStateChanged;

        private void Reset()
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
        }

        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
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

            if (rb == null) rb = GetComponent<Rigidbody>();
        }

        private void OnDisable()
        {
            ResetState();
        }

        /// <summary>
        /// Evaluates vehicle telemetry to update slip angle, hangover timers, and drift state.
        /// </summary>
        /// <param name="carRotation">Current rotation of the vehicle.</param>
        /// <param name="isGrounded">Whether the vehicle is currently grounded on the track.</param>
        /// <param name="deltaTime">Delta time step (usually Time.fixedDeltaTime).</param>
        public void Evaluate(Quaternion carRotation, bool isGrounded, float deltaTime)
        {
            if (rb == null) return;

            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Speed = horizontalVelocity.magnitude;

            if (!isGrounded)
            {
                SetDrifting(false);
                driftTimer = 0f;
                SlipAngle = 0f;
                return;
            }

            SlipAngle = CalculateSlipAngle(carRotation, horizontalVelocity, Speed);

            float slipLimit = IsDrifting ? driftSlipReleaseAngle : driftSlipThreshold;
            bool intent = SlipAngle >= slipLimit;
            bool eligible = Speed >= minDriftSpeed;

            UpdateDriftTimer(intent && eligible, deltaTime);
            bool shouldDrift = eligible && (intent || driftTimer > 0f);

            SetDrifting(shouldDrift);
        }

        /// <summary>
        /// Resets drift state, slip angle, and timers to default baseline.
        /// </summary>
        public void ResetState()
        {
            SetDrifting(false);
            driftTimer = 0f;
            SlipAngle = 0f;
            Speed = 0f;
        }

        private void SetDrifting(bool value)
        {
            if (IsDrifting == value) return;
            IsDrifting = value;

            DriftStateChanged?.Invoke(value);
            if (value)
            {
                DriftStarted?.Invoke();
            }
            else
            {
                DriftEnded?.Invoke();
            }
        }

        private float CalculateSlipAngle(Quaternion rotation, Vector3 horizontalVelocity, float speed)
        {
            if (speed <= 0.01f)
                return 0f;

            Vector3 forward = rotation * Vector3.forward;
            return Vector3.Angle(forward, horizontalVelocity);
        }

        private void UpdateDriftTimer(bool intent, float deltaTime)
        {
            if (intent)
                driftTimer = driftHangover;
            else if (driftTimer > 0f)
                driftTimer = Mathf.Max(0f, driftTimer - deltaTime);
        }
    }
}
