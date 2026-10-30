using UnityEngine;
using DriftMaster.Player;

namespace DriftMaster.Audio
{
    /// <summary>
    /// Plays a drifting SFX as a one-shot when the player starts holding or
    /// releasing drift/steer input. Pitch is mapped from drift intensity at the moment of trigger.
    /// Subscribes to CarInputReader events instead of polling hardware.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    [DisallowMultipleComponent]
    public class DriftAudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerCarController carController;
        [SerializeField] private CarInputReader inputReader;

        [Header("Drift SFX Clip (one-shot)")]
        [SerializeField] private AudioClip driftClip;

        [Header("Pitch Mapping")]
        [Tooltip("Pitch when drift is gentle / just beginning.")]
        [SerializeField] private float minPitch = 0.8f;
        [Tooltip("Pitch at maximum drift intensity.")]
        [SerializeField] private float maxPitch = 1.6f;
        [Tooltip("Slip angle at which min pitch begins mapping (degrees).")]
        [SerializeField] private float minSlipAngle = 15f;
        [Tooltip("Slip angle at which max pitch is reached (degrees).")]
        [SerializeField] private float maxSlipAngle = 60f;
        [Tooltip("Max speed reference for normalizing the speed contribution.")]
        [SerializeField] private float referenceMaxSpeed = 15f;
        [Range(0f, 1f)]
        [Tooltip("Weight of slip angle vs speed in the intensity calculation.")]
        [SerializeField] private float slipWeight = 0.6f;

        private AudioSource source;

        private void Reset()
        {
            if (carController == null)
                carController = GetComponent<PlayerCarController>();
            if (inputReader == null)
                inputReader = GetComponent<CarInputReader>();
        }

        private void Awake()
        {
            if (carController == null)
                carController = GetComponent<PlayerCarController>();
            if (inputReader == null)
                inputReader = GetComponent<CarInputReader>();

            source = GetComponent<AudioSource>();
            if (driftClip != null)
            {
                source.clip = driftClip;
                source.loop = false; // one-shot, not looping
            }
            source.playOnAwake = false;
            source.spatialBlend = 1f; // 3D positional audio
            source.volume = 1f;
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.SteerStarted += PlayDriftSfx;
                inputReader.SteerCanceled += PlayDriftSfx;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.SteerStarted -= PlayDriftSfx;
                inputReader.SteerCanceled -= PlayDriftSfx;
            }
        }

        private void PlayDriftSfx()
        {
            if (source == null || driftClip == null || carController == null) return;

            // Calculate pitch based on current drift intensity
            float slip = carController.SlipAngle;
            float speed = carController.Speed;
            float slipT = Mathf.InverseLerp(minSlipAngle, maxSlipAngle, slip);
            float speedT = Mathf.InverseLerp(1f, referenceMaxSpeed, speed);
            float intensity = slipT * slipWeight + speedT * (1f - slipWeight);
            intensity = Mathf.Clamp01(intensity);
            float pitch = Mathf.Lerp(minPitch, maxPitch, intensity);

            source.pitch = pitch;
            source.Play();
        }

        private void OnValidate()
        {
            minPitch = Mathf.Max(0.01f, minPitch);
            maxPitch = Mathf.Max(minPitch, maxPitch);
            minSlipAngle = Mathf.Max(0f, minSlipAngle);
            maxSlipAngle = Mathf.Max(minSlipAngle + 0.01f, maxSlipAngle);
            referenceMaxSpeed = Mathf.Max(0.01f, referenceMaxSpeed);
            slipWeight = Mathf.Clamp01(slipWeight);

            if (carController == null)
                carController = GetComponent<PlayerCarController>();
            if (inputReader == null)
                inputReader = GetComponent<CarInputReader>();
        }
    }
}
