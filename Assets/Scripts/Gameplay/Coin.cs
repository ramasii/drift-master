using UnityEngine;
using DriftMaster.Player;
using DriftMaster.Scoring;

namespace DriftMaster.Gameplay
{
    /// <summary>
    /// Collectible coin trigger. Increments CoinCounter on contact with the player.
    /// </summary>
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int value = 1;

        private Collider triggerCollider;
        private Renderer[] renderers;
        private bool collected;

        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
            renderers = GetComponentsInChildren<Renderer>();
        }

        private void OnEnable()
        {
            collected = false;
            if (triggerCollider != null) triggerCollider.enabled = true;
            foreach (var r in renderers)
                if (r != null) r.enabled = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;
            if (other.GetComponentInParent<PlayerCarController>() == null) return;

            collected = true;
            if (triggerCollider != null) triggerCollider.enabled = false;
            foreach (var r in renderers)
                if (r != null) r.enabled = false;

            CoinCounter.Instance?.Add(value);
            // Keep GameObject active so it can be re-enabled when the segment is reused.
        }
    }
}
