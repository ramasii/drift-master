using UnityEngine;
using DriftMaster.Track;

namespace DriftMaster.Gameplay
{
    /// <summary>
    /// Spawns coins above track segments independently, with a configurable chance.
    /// </summary>
    public class CoinGenerator : MonoBehaviour
    {
        [SerializeField] private TrackGenerator trackGenerator;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private float coinHeight = 1.5f;
        [Range(0f, 1f)]
        [SerializeField] private float spawnChance = 0.35f;

        private Vector3? lastDir;
        private Vector3? currentDir;
        private GameObject pendingSegment;

        private void OnEnable()
        {
            if (trackGenerator != null)
                trackGenerator.SegmentSpawned += OnSegmentSpawned;
        }

        private void OnDisable()
        {
            if (trackGenerator != null)
                trackGenerator.SegmentSpawned -= OnSegmentSpawned;
        }

        private void OnSegmentSpawned(GameObject segment, Vector3 direction)
        {
            if (coinPrefab == null) return;
            // The newly spawned segment is the "next" direction for the pending segment.
            // Decide whether the pending (middle) segment is straight.
            if (pendingSegment != null && lastDir.HasValue && currentDir.HasValue)
            {
                if (lastDir.Value == currentDir.Value && direction == currentDir.Value)
                {
                    if (Random.value <= spawnChance)
                    {
                        GameObject coin = Instantiate(coinPrefab, pendingSegment.transform);
                        coin.transform.localPosition = new Vector3(0f, coinHeight, 0f);
                    }
                }
            }

            // Advance history.
            lastDir = currentDir;
            currentDir = direction;
            pendingSegment = segment;
        }
    }
}
