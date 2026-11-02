using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DriftMaster.Track
{
    /// <summary>
    /// Builds the endless drift track by pulling segments from a pool and placing them
    /// along the next pattern direction. Spawns are paced by <see cref="spawnInterval"/>,
    /// except for the very first segment which appears immediately. While the initial fill
    /// (up to <see cref="targetActiveSegments"/>) is running with <see cref="animateInitialSpawn"/>,
    /// the rise animation plays without its start delay.
    /// </summary>
    public class TrackGenerator : MonoBehaviour
    {
        [SerializeField] private GameObject trackPrefab;
        [SerializeField] private Transform player;
        [SerializeField] private TrackPatternSet patternSet;
        [SerializeField] private float segmentSize = 10f;
        [SerializeField] private int targetActiveSegments = 12;
        [SerializeField] private int minimumActiveSegments = 4;
        [SerializeField] private int initialSegments = 5;
        [SerializeField] private float despawnDistance = 30f;
        [Header("Spawn Timing")]
        [Tooltip("Jeda antar spawn/reuse segmen track (detik). Segmen pertama selalu muncul tanpa jeda, " +
                 "segmen berikutnya termasuk saat pengisian awal menunggu selama ini. " +
                 "Jangan melebihi waktu tempuh satu segmen (segmentSize / maxSpeed) agar track tidak tertinggal.")]
        [SerializeField] private float spawnInterval = 0.25f;

        [Tooltip("Mainkan animasi naik untuk segmen awal saat Start. Matikan agar segmen di bawah mobil tidak hilang saat game mulai.")]
        [SerializeField] private bool animateInitialSpawn;

        private ObjectPool<GameObject> pool;
        private readonly List<GameObject> activeSegments = new List<GameObject>();

        public event Action<GameObject, Vector3> SegmentSpawned;

        private Vector3 nextSpawnPosition;
        private int phaseIndex;
        private int directionIndex;
        private int repeatIndex;
        private int lastPhaseIndex = -1;

        private readonly TrackIntroQueue introQueue = new TrackIntroQueue();

        private float spawnCooldown;
        private bool isInitialFill;

        private void Awake()
        {
            pool = new ObjectPool<GameObject>(
                createFunc: CreateSegment,
                actionOnGet: segment =>
                {
                    ClearSpawnedCoins(segment);
                    segment.SetActive(true);
                },
                actionOnRelease: segment =>
                {
                    ClearSpawnedCoins(segment);
                    segment.SetActive(false);
                },
                actionOnDestroy: Destroy,
                collectionCheck: true,
                defaultCapacity: 20,
                maxSize: 100);

            nextSpawnPosition = Vector3.zero;
        }

        private void Start()
        {
            if (trackPrefab == null || patternSet == null || patternSet.phases == null || patternSet.phases.Length == 0)
            {
                Debug.LogError("TrackGenerator is missing required references or pattern data.", this);
                enabled = false;
                return;
            }

            // The first segment spawns immediately so the car always has ground under it.
            isInitialFill = true;
            introQueue.Reset();
            SpawnNext(animateInitialSpawn);
            spawnCooldown = spawnInterval;
        }

        private void Update()
        {
            if (player == null)
                return;

            DespawnBehindPlayer();

            if (spawnCooldown > 0f)
                spawnCooldown = Mathf.Max(0f, spawnCooldown - Time.deltaTime);

            while (activeSegments.Count < targetActiveSegments && spawnCooldown <= 0f)
            {
                SpawnNext(isInitialFill ? animateInitialSpawn : true);
                spawnCooldown = spawnInterval;
            }

            if (activeSegments.Count >= initialSegments && isInitialFill)
                isInitialFill = false;
        }

        private GameObject CreateSegment()
        {
            GameObject segment = Instantiate(trackPrefab);
            segment.SetActive(false);
            return segment;
        }

        private void SpawnNext(bool animateSpawn)
        {
            Vector3 direction = GetNextDirection();
            if (direction.sqrMagnitude <= Mathf.Epsilon)
                direction = Vector3.forward;

            direction.Normalize();

            Vector3 spawnPosition = nextSpawnPosition;
            GameObject segment = pool.Get();
            segment.transform.position = spawnPosition;

            bool skipStartDelay = isInitialFill && animateSpawn;
            ApplySpawnJuice(segment, spawnPosition, animateSpawn, skipStartDelay);

            activeSegments.Add(segment);

            SegmentSpawned?.Invoke(segment, direction);

            nextSpawnPosition += direction * segmentSize;
        }

        private void ApplySpawnJuice(GameObject segment, Vector3 spawnPosition, bool animate, bool skipStartDelay)
        {
            TrackSegmentVisualJuice spawnJuice = segment.GetComponent<TrackSegmentVisualJuice>();
            if (spawnJuice == null)
                return;

            if (animate)
                spawnJuice.PlayRise(spawnPosition, introQueue, skipStartDelay);
            else
                spawnJuice.SnapTo(spawnPosition);
        }

        private Vector3 GetNextDirection()
        {
            if (patternSet == null || patternSet.phases.Length == 0)
                return Vector3.forward;

            if (phaseIndex < 0 || phaseIndex >= patternSet.phases.Length)
            {
                phaseIndex = 0;
                repeatIndex = 0;
                directionIndex = 0;
            }

            TrackPatternPhase phase = patternSet.phases[phaseIndex];

            if (phase.directions == null || phase.directions.Length == 0)
                return Vector3.forward;

            Vector3 direction;

            if (patternSet.mode == TrackPatternMode.RandomizeSpawn)
            {
                direction = phase.directions[UnityEngine.Random.Range(0, phase.directions.Length)];
            }
            else
            {
                direction = phase.directions[directionIndex];
            }

            directionIndex++;

            if (directionIndex >= phase.directions.Length)
            {
                directionIndex = 0;
                repeatIndex++;

                if (repeatIndex >= Mathf.Max(1, phase.repeatCount))
                {
                    repeatIndex = 0;
                    lastPhaseIndex = phaseIndex;
                    phaseIndex++;

                    if (phaseIndex >= patternSet.phases.Length)
                    {
                        if (patternSet.phases.Length <= 1)
                        {
                            phaseIndex = 0;
                        }
                        else if (patternSet.mode == TrackPatternMode.Loop)
                        {
                            phaseIndex = 0;
                        }
                        else
                        {
                            do
                            {
                                phaseIndex = UnityEngine.Random.Range(0, patternSet.phases.Length);
                            }
                            while (phaseIndex == lastPhaseIndex);
                        }
                    }
                }
            }

            return direction;
        }

        private void DespawnBehindPlayer()
        {
            for (int i = activeSegments.Count - 1; i >= 0; i--)
            {
                if (activeSegments.Count <= minimumActiveSegments)
                    break;

                GameObject segment = activeSegments[i];
                Vector3 toSegment = segment.transform.position - player.position;
                float behindDistance = -Vector3.Dot(toSegment, player.forward);

                if (behindDistance > despawnDistance)
                {
                    pool.Release(segment);
                    activeSegments.RemoveAt(i);
                }
            }
        }

        private static void ClearSpawnedCoins(GameObject segment)
        {
            // Remove coins from previous use so pooled segments don't carry stale coins.
            for (int i = segment.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = segment.transform.GetChild(i);
                if (child.GetComponent("Coin") != null)
                    Destroy(child.gameObject);
            }
        }

        private void OnValidate()
        {
            spawnInterval = Mathf.Max(0f, spawnInterval);
        }
    }
}
