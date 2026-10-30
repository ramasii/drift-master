using UnityEngine;
using UnityEngine.Pool;

namespace DriftMaster.VFX
{
    /// <summary>
    /// High-performance VFX Pool Manager for Coin Pickup particle effects.
    /// Eliminates runtime GC allocations for WebGL targets.
    /// </summary>
    [DisallowMultipleComponent]
    public class CoinVFXManager : MonoBehaviour
    {
        public static CoinVFXManager Instance { get; private set; }

        [Header("Prefab Reference")]
        [Tooltip("Prefab containing the 3-layer Shuriken Particle System.")]
        [SerializeField] private ParticleSystem coinPickupVfxPrefab;

        [Header("Pool Settings")]
        [SerializeField] private int defaultPoolCapacity = 15;
        [SerializeField] private int maxPoolSize = 30;

        private IObjectPool<ParticleSystem> vfxPool;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            InitializePool();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void InitializePool()
        {
            vfxPool = new ObjectPool<ParticleSystem>(
                createFunc: CreateVfxInstance,
                actionOnGet: OnGetFromPool,
                actionOnRelease: OnReleaseToPool,
                actionOnDestroy: OnDestroyVfxInstance,
                collectionCheck: false,
                defaultCapacity: defaultPoolCapacity,
                maxSize: maxPoolSize
            );
        }

        private ParticleSystem CreateVfxInstance()
        {
            ParticleSystem instance = Instantiate(coinPickupVfxPrefab, transform);

            CoinVFXReturnHook hook = instance.gameObject.GetComponent<CoinVFXReturnHook>();
            if (hook == null)
            {
                hook = instance.gameObject.AddComponent<CoinVFXReturnHook>();
            }
            hook.Initialize(this);

            instance.gameObject.SetActive(false);
            return instance;
        }

        private void OnGetFromPool(ParticleSystem ps)
        {
            ps.gameObject.SetActive(true);
        }

        private void OnReleaseToPool(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);
        }

        private void OnDestroyVfxInstance(ParticleSystem ps)
        {
            if (ps != null)
            {
                Destroy(ps.gameObject);
            }
        }

        /// <summary>
        /// Spawns a coin pickup particle effect at the designated world position and rotation.
        /// </summary>
        /// <param name="position">World position to spawn the VFX.</param>
        /// <param name="rotation">Optional rotation (default: identity).</param>
        public void PlayCoinPickupVFX(Vector3 position, Quaternion rotation = default)
        {
            if (coinPickupVfxPrefab == null || vfxPool == null) return;

            ParticleSystem vfx = vfxPool.Get();
            Transform vfxTransform = vfx.transform;
            vfxTransform.SetPositionAndRotation(position, rotation == default ? Quaternion.identity : rotation);

            vfx.Play(true);
        }

        /// <summary>
        /// Internal callback used by CoinVFXReturnHook to recycle finished particles.
        /// </summary>
        internal void ReleaseVFX(ParticleSystem ps)
        {
            if (vfxPool != null && ps != null && ps.gameObject.activeSelf)
            {
                vfxPool.Release(ps);
            }
        }
    }

    /// <summary>
    /// Helper component attached to pooled VFX instances to detect when particle emission concludes.
    /// Uses OnParticleSystemStopped to prevent Coroutine allocations.
    /// </summary>
    [DisallowMultipleComponent]
    public class CoinVFXReturnHook : MonoBehaviour
    {
        private CoinVFXManager manager;
        private ParticleSystem ps;

        public void Initialize(CoinVFXManager vfxManager)
        {
            manager = vfxManager;
            ps = GetComponent<ParticleSystem>();

            if (ps != null)
            {
                var main = ps.main;
                main.stopAction = ParticleSystemStopAction.Callback;
            }
        }

        private void OnParticleSystemStopped()
        {
            if (manager != null && ps != null)
            {
                manager.ReleaseVFX(ps);
            }
        }
    }
}
