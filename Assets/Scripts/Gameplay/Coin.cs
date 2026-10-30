using UnityEngine;
using DriftMaster.Player;
using DriftMaster.Scoring;

namespace DriftMaster.Gameplay
{
    /// <summary>
    /// Collectible coin trigger. Increments CoinCounter on contact with the player.
    /// Delegates visual juiciness (animations, effects) to <see cref="CoinVisualJuice"/>.
    /// </summary>
    public class Coin : MonoBehaviour
    {
        [Header("Coin Settings")]
        [SerializeField] private int value = 1;

        [Header("Visual Juice")]
        [SerializeField] private CoinVisualJuice visualJuice;

        private Collider triggerCollider;
        private bool collected;

        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
            if (visualJuice == null)
            {
                visualJuice = GetComponent<CoinVisualJuice>();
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

            CoinCounter.Instance?.Add(value);
            // Keep GameObject active so it can be re-enabled when the segment is reused.
        }
    }
}
