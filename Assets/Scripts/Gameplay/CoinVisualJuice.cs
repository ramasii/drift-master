using UnityEngine;
using DG.Tweening;

namespace DriftMaster.Gameplay
{
    /// <summary>
    /// Handles visual polish, animations, and "juiciness" for coins (spawn pop-in, idle bobbing, rotation, collect burst).
    /// Fully configurable via the Inspector to avoid hardcoded values.
    /// </summary>
    [DisallowMultipleComponent]
    public class CoinVisualJuice : MonoBehaviour
    {
        [Header("Target References")]
        [Tooltip("Transform to animate. Defaults to this GameObject's transform if null.")]
        [SerializeField] private Transform targetTransform;

        [Tooltip("Renderers to affect (e.g., fading on collect). Defaults to all child renderers if empty.")]
        [SerializeField] private Renderer[] renderers;

        [Header("Idle Particle VFX")]
        [Tooltip("Looping particle system active while coin is idling.")]
        [SerializeField] private ParticleSystem idleParticles;

        [Header("Spawn Pop-in")]
        [SerializeField] private Vector3 spawnStartScale = Vector3.zero;
        [SerializeField] private Vector3 normalScale = new Vector3(0.5f, 0.5f, 0.5f);
        [SerializeField] private float spawnDuration = 0.35f;
        [SerializeField] private Ease spawnEase = Ease.OutBack;

        [Header("Idle Bobbing")]
        [SerializeField] private bool enableBobbing = true;
        [SerializeField] private float bobHeight = 0.25f;
        [SerializeField] private float bobDuration = 0.8f;
        [SerializeField] private Ease bobEase = Ease.InOutSine;
        [SerializeField] private LoopType bobLoopType = LoopType.Yoyo;

        [Header("Idle Rotation")]
        [SerializeField] private bool enableRotation = true;
        [SerializeField] private Vector3 rotationEuler = new Vector3(0f, 360f, 0f);
        [SerializeField] private float rotationDuration = 2f;
        [SerializeField] private Ease rotationEase = Ease.Linear;
        [SerializeField] private RotateMode rotateMode = RotateMode.LocalAxisAdd;

        [Header("Collect Burst")]
        [SerializeField] private Vector3 collectScale = new Vector3(0.7f, 0.7f, 0.7f);
        [SerializeField] private float collectScaleDuration = 0.15f;
        [SerializeField] private Ease collectScaleEase = Ease.OutQuad;
        [SerializeField] private float collectJumpHeight = 0.8f;
        [SerializeField] private float collectJumpDuration = 0.25f;
        [SerializeField] private Ease collectJumpEase = Ease.OutQuad;

        [Header("Collect Fade")]
        [SerializeField] private bool fadeOnCollect = true;
        [SerializeField] private float fadeDuration = 0.25f;
        [SerializeField] private float fadeTargetAlpha = 0f;

        private Vector3 initialLocalPosition;
        private Color[] originalRendererColors;
        private bool isInitialized;

        private void Reset()
        {
            targetTransform = transform;
            renderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(), r => !(r is ParticleSystemRenderer));
            idleParticles = GetComponentInChildren<ParticleSystem>();
            normalScale = transform.localScale;
            collectScale = transform.localScale * 1.4f;
        }

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void OnDisable()
        {
            KillTweens();
        }

        /// <summary>
        /// Cache references and original material colors for restoration when reused.
        /// </summary>
        private void InitializeIfNeeded()
        {
            if (isInitialized) return;

            if (targetTransform == null)
            {
                targetTransform = transform;
            }

            initialLocalPosition = targetTransform.localPosition;

            if (renderers == null || renderers.Length == 0)
            {
                renderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(), r => !(r is ParticleSystemRenderer));
            }

            if (idleParticles == null)
            {
                idleParticles = GetComponentInChildren<ParticleSystem>();
            }

            if (renderers != null && renderers.Length > 0)
            {
                originalRendererColors = new Color[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && renderers[i].material != null && renderers[i].material.HasProperty("_BaseColor"))
                    {
                        originalRendererColors[i] = renderers[i].material.color;
                    }
                    else if (renderers[i] != null && renderers[i].material != null && renderers[i].material.HasProperty("_Color"))
                    {
                        originalRendererColors[i] = renderers[i].material.color;
                    }
                }
            }

            isInitialized = true;
        }

        /// <summary>
        /// Plays spawn pop-in and starts the idle floating/spinning loop.
        /// </summary>
        public void PlaySpawnAndIdle()
        {
            InitializeIfNeeded();
            KillTweens();
            RestoreVisualState();

            initialLocalPosition = targetTransform.localPosition;
            targetTransform.localScale = spawnStartScale;

            // Spawn pop-in
            targetTransform.DOScale(normalScale, spawnDuration).SetEase(spawnEase);

            // Idle bobbing
            if (enableBobbing)
            {
                targetTransform.DOLocalMoveY(initialLocalPosition.y + bobHeight, bobDuration)
                    .SetLoops(-1, bobLoopType)
                    .SetEase(bobEase);
            }

            // Idle rotation
            if (enableRotation)
            {
                targetTransform.DORotate(rotationEuler, rotationDuration, rotateMode)
                    .SetLoops(-1, LoopType.Restart)
                    .SetEase(rotationEase);
            }

            if (idleParticles != null)
            {
                idleParticles.Clear();
                idleParticles.Play();
            }
        }

        /// <summary>
        /// Plays collect burst animation (scaling, jumping upward, and fading out).
        /// </summary>
        public void PlayCollectJuice()
        {
            InitializeIfNeeded();
            KillTweens();

            Vector3 currentPos = targetTransform.localPosition;
            targetTransform.DOScale(collectScale, collectScaleDuration).SetEase(collectScaleEase);
            targetTransform.DOLocalMoveY(currentPos.y + collectJumpHeight, collectJumpDuration).SetEase(collectJumpEase);

            if (idleParticles != null)
            {
                idleParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (fadeOnCollect && renderers != null)
            {
                foreach (var r in renderers)
                {
                    if (r != null && r.material != null)
                    {
                        r.material.DOFade(fadeTargetAlpha, fadeDuration);
                    }
                }
            }
        }

        /// <summary>
        /// Restores renderers' visibility and alpha/color.
        /// </summary>
        public void RestoreVisualState()
        {
            if (renderers == null) return;

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = true;
                    if (originalRendererColors != null && i < originalRendererColors.Length && renderers[i].material != null)
                    {
                        renderers[i].material.color = originalRendererColors[i];
                    }
                }
            }
        }

        /// <summary>
        /// Cancels all active DOTween animations on the transform and materials.
        /// </summary>
        public void KillTweens()
        {
            if (targetTransform != null)
            {
                targetTransform.DOKill();
            }

            if (renderers != null)
            {
                foreach (var r in renderers)
                {
                    if (r != null && r.material != null)
                    {
                        r.material.DOKill();
                    }
                }
            }

            if (idleParticles != null)
            {
                idleParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
}
