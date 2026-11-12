using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace DriftMaster.Audio
{
    /// <summary>
    /// Persistent host for UI button SFX. Owns a 2D AudioSource and plays hover/press
    /// one-shots with randomized pitch/volume and cooldown deduplication.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiAudioChannel : MonoBehaviour
    {
        /// <summary>Prefab path under a Resources folder, without extension.</summary>
        public const string ResourcePath = "UiAudioChannel";

        [Header("References")]
        [Tooltip("Owned 2D AudioSource used for PlayOneShot. Wired in prefab; auto-found if null.")]
        [SerializeField] private AudioSource source;
        [Tooltip("Optional. When assigned, UI SFX route through this mixer group.")]
        [SerializeField] private AudioMixerGroup uiMixerGroup;

        [Header("Clips")]
        [Tooltip("Played on hover. Falls back to pressClip when null. Same clip as press by design; may be differentiated later.")]
        [SerializeField] private AudioClip hoverClip;
        [Tooltip("Played on press. Falls back to hoverClip when null. Same clip as hover by design; may be differentiated later.")]
        [SerializeField] private AudioClip pressClip;

        [Header("Volumes")]
        [Range(0f, 1f)] [SerializeField] private float hoverVolume = 0.4f;
        [Range(0f, 1f)] [SerializeField] private float pressVolume = 0.7f;
        [Range(0f, 0.25f)] [SerializeField] private float volumeVariance = 0.05f;

        [Header("Pitches")]
        [Range(0.5f, 2f)] [SerializeField] private float hoverBasePitch = 0.8f;
        [Range(0f, 0.5f)] [SerializeField] private float hoverPitchVariance = 0.06f;
        [Range(0.5f, 2f)] [SerializeField] private float pressBasePitch = 1.15f;
        [Range(0f, 0.5f)] [SerializeField] private float pressPitchVariance = 0.15f;

        [Header("Timing")]
        [SerializeField] private float minHoverInterval = 0.05f;
        [SerializeField] private float minPressInterval = 0.05f;
        [SerializeField] private float selectionGraceSeconds = 0.25f;

        private static UiAudioChannel instance;
        private static float lastHoverUnscaled = -10f;
        private static float lastPressUnscaled = -10f;
        private static float selectionGraceUntil = -10f;
        private static bool warnedMissingClips;

        public static UiAudioChannel Instance => instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            if (source == null) source = GetComponent<AudioSource>();
            if (source != null)
            {
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
                source.volume = 1f;
                source.ignoreListenerPause = true; // runtime-only property, not serialized in prefab
                source.outputAudioMixerGroup = uiMixerGroup;
            }
        }

        internal static void ResetInstance()
        {
            instance = null;
            lastHoverUnscaled = -10f;
            lastPressUnscaled = -10f;
            selectionGraceUntil = -10f;
            warnedMissingClips = false;
        }

        public static void RegisterButton(Button button)
        {
            if (button == null) return;
            if (button.GetComponent<UiButtonAudioListener>() != null) return;
            button.gameObject.AddComponent<UiButtonAudioListener>();
        }

        internal void ScanSceneButtons()
        {
            // Include inactive objects: buttons inside closed panels (pause/garage/etc.) must still get a listener.
            var buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var b in buttons) RegisterButton(b);
            selectionGraceUntil = Time.unscaledTime + selectionGraceSeconds;
        }

        internal IEnumerator DeferredRescan()
        {
            yield return new WaitForEndOfFrame();
            ScanSceneButtons();
        }

        public void PlayHover()
        {
            var clip = hoverClip != null ? hoverClip : pressClip;
            if (clip == null) { WarnClipsOnce(); return; }
            if (Time.unscaledTime - lastHoverUnscaled < minHoverInterval) return;
            lastHoverUnscaled = Time.unscaledTime;

            float pitch = Random.Range(hoverBasePitch * (1f - hoverPitchVariance),
                                      hoverBasePitch * (1f + hoverPitchVariance));
            pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            float v = hoverVolume + Random.Range(-volumeVariance, volumeVariance);
            v = Mathf.Clamp01(v);

            if (source != null)
            {
                source.pitch = pitch;
                source.PlayOneShot(clip, v);
            }
        }

        public void PlaySelectHover()
        {
            if (Time.unscaledTime < selectionGraceUntil) return;
            PlayHover();
        }

        public void PlayPress()
        {
            var clip = pressClip != null ? pressClip : hoverClip;
            if (clip == null) { WarnClipsOnce(); return; }
            if (Time.unscaledTime - lastPressUnscaled < minPressInterval) return;
            lastPressUnscaled = Time.unscaledTime;

            float pitch = Random.Range(pressBasePitch * (1f - pressPitchVariance),
                                      pressBasePitch * (1f + pressPitchVariance));
            pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            float v = pressVolume + Random.Range(-volumeVariance, volumeVariance);
            v = Mathf.Clamp01(v);

            if (source != null)
            {
                source.pitch = pitch;
                source.PlayOneShot(clip, v);
            }
        }

        private static void WarnClipsOnce()
        {
            if (warnedMissingClips) return;
            warnedMissingClips = true;
            Debug.LogWarning("[UiAudio] Both hoverClip and pressClip are null; UI buttons will be silent.");
        }

        private void Reset()
        {
            if (source == null) source = GetComponent<AudioSource>();
        }

        private void OnValidate()
        {
            if (source == null) source = GetComponent<AudioSource>();
            minHoverInterval = Mathf.Max(0f, minHoverInterval);
            minPressInterval = Mathf.Max(0f, minPressInterval);
            selectionGraceSeconds = Mathf.Max(0f, selectionGraceSeconds);
        }
    }
}
