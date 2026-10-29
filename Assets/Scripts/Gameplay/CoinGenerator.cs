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

        private void OnSegmentSpawned(GameObject segment)
        {
            if (segment == null || coinPrefab == null) return;
            if (Random.value > spawnChance) return;

            GameObject coin = Instantiate(coinPrefab, segment.transform);
            coin.transform.localPosition = new Vector3(0f, coinHeight, 0f);
        }
    }
}
