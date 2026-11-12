using UnityEngine;
#if UNITY_WEBGL
using Playgama;
using Playgama.Modules.Platform;
#endif

namespace DriftMaster.Platform
{
    /// <summary>
    /// Central integration point for Playgama Bridge: storage load, audio/pause state, game_ready.
    /// Attach to a GameObject in each scene or rely on auto-spawn.
    /// </summary>
    public class BridgeBootstrap : MonoBehaviour
    {
        private static bool _gameReadySent;
        private static BridgeBootstrap _instance;

#if UNITY_WEBGL
        private bool platformSubscribed;
#endif

        /// <summary>Reset state statis di awal play mode (project memakai Enter Play Mode tanpa domain reload).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _gameReadySent = false;
            _instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoSpawn()
        {
#if UNITY_WEBGL
            if (_instance != null) return;
            var go = new GameObject("BridgeBootstrap");
            _instance = go.AddComponent<BridgeBootstrap>();
            DontDestroyOnLoad(go);
#endif
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Load dijalankan di Start, bukan Awake: saat itu semua Awake scene sudah selesai sehingga
        /// Bridge singleton (Playgama) sudah terinisialisasi dan BridgeSave.Load tidak kena storage null.
        /// </summary>
        private void Start()
        {
            BridgeSave.Load();
#if UNITY_WEBGL
            SubscribePlatform();
#endif
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
#if UNITY_WEBGL
            UnsubscribePlatform();
#endif
        }

#if UNITY_WEBGL
        private void SubscribePlatform()
        {
            var platform = Bridge.platform;
            if (platform == null) return;

            platform.audioStateChanged -= OnAudioStateChanged;
            platform.pauseStateChanged -= OnPauseStateChanged;
            platform.audioStateChanged += OnAudioStateChanged;
            platform.pauseStateChanged += OnPauseStateChanged;
            platformSubscribed = true;
            ApplyAudio(platform.isAudioEnabled);
        }

        private void UnsubscribePlatform()
        {
            if (!platformSubscribed) return;
            platformSubscribed = false;

            var platform = Bridge.platform;
            if (platform == null) return;

            platform.audioStateChanged -= OnAudioStateChanged;
            platform.pauseStateChanged -= OnPauseStateChanged;
        }
#endif

        private void OnAudioStateChanged(bool enabled) => ApplyAudio(enabled);

        private void ApplyAudio(bool enabled)
        {
            AudioListener.volume = enabled ? 1f : 0f;
        }

        private void OnPauseStateChanged(bool paused)
        {
            Time.timeScale = paused ? 0f : 1f;
        }

        public static void SendGameReady()
        {
            if (_gameReadySent) return;
            _gameReadySent = true;
#if UNITY_WEBGL
            Bridge.platform.SendMessage(PlatformMessage.GameReady);
#endif
        }
    }
}
