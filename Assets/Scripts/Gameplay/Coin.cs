using UnityEngine;
using DriftMaster.Player;
using DriftMaster.Scoring;
using DriftMaster.VFX;

namespace DriftMaster.Gameplay
{
    /// <summary>
    /// Collectible coin trigger. Increments CoinCounter on contact with the player.
    /// Delegates visual juiciness (animations, effects) to <see cref="CoinVisualJuice"/>,
    /// triggers pickup VFX via <see cref="CoinVFXManager"/>, and plays collection audio
    /// with dynamic pitch shift to prevent monotonic repetition.
    /// </summary>
    public class Coin : MonoBehaviour
    {
        [Header("Coin Settings")]
        [SerializeField] private int value = 1;

        [Header("Visual Juice")]
        [SerializeField] private CoinVisualJuice visualJuice;

        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip collectClip;
        [Range(0f, 1f)]
        [SerializeField] private float volume = 0.85f;

        [Header("Pitch Shift")]
        [Tooltip("Base audio pitch.")]
        [SerializeField] private float basePitch = 1.0f;
        [Tooltip("Random pitch jitter added to each pickup so consecutive sounds differ slightly.")]
        [SerializeField] private float randomPitchVariance = 0.05f;
        [Tooltip("Increases pitch with rapid consecutive coin pickups.")]
        [SerializeField] private bool enableComboPitch = true;
        [Tooltip("Pitch increment added per consecutive coin collected.")]
        [SerializeField] private float pitchStepPerCombo = 0.06f;
        [Tooltip("Maximum allowed pitch during combos.")]
        [SerializeField] private float maxPitch = 1.45f;
        [Tooltip("Time in seconds before the combo pitch resets to base.")]
        [SerializeField] private float comboTimeout = 1.0f;

        private static float lastCollectTime = -10f;
        private static int comboCount = 0;

        private Collider triggerCollider;
        private bool collected;

        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
            if (visualJuice == null)
            {
                visualJuice = GetComponent<CoinVisualJuice>();
            }

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        private void OnEnable()
        {
            collected = false;
            if (triggerCollider != null)
            {
                triggerCollider.enabled = true;
            }

            if (visualJuice != null)
            {
                visualJuice.PlaySpawnAndIdle();
            }
        }

        private void OnDisable()
        {
            if (visualJuice != null)
            {
                visualJuice.KillTweens();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;
            if (other.GetComponentInParent<PlayerCarController>() == null) return;

            collected = true;
            if (triggerCollider != null)
            {
                triggerCollider.enabled = false;
            }

            if (visualJuice != null)
            {
                visualJuice.PlayCollectJuice();
            }

            PlayCollectAudio();

            CoinVFXManager.Instance?.PlayCoinPickupVFX(transform.position);

            CoinCounter.Instance?.Add(value);
            // Keep GameObject active so it can be re-enabled when the segment is reused.
        }

        private void PlayCollectAudio()
        {
            if (audioSource == null && collectClip == null) return;

            float pitch = basePitch;

            if (enableComboPitch)
            {
                float now = Time.time;
                if (now - lastCollectTime <= comboTimeout)
                {
                    comboCount++;
                }
                else
                {
                    comboCount = 0;
                }
                lastCollectTime = now;

                pitch += comboCount * pitchStepPerCombo;
                pitch = Mathf.Min(pitch, maxPitch);
            }

            if (randomPitchVariance > 0f)
            {
                pitch += Random.Range(-randomPitchVariance, randomPitchVariance);
            }

            if (audioSource != null)
            {
                audioSource.pitch = pitch;
                if (collectClip != null)
                {
                    audioSource.PlayOneShot(collectClip, volume);
                }
                else
                {
                    audioSource.Play();
                }
            }
        }
    }
}
