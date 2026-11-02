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
            BridgeSave.Load();
#if UNITY_WEBGL
            if (Bridge.platform != null)
            {
                Bridge.platform.audioStateChanged += OnAudioStateChanged;
                Bridge.platform.pauseStateChanged += OnPauseStateChanged;
                ApplyAudio(Bridge.platform.isAudioEnabled);
            }
#endif
        }

        private void OnDestroy()
        {
#if UNITY_WEBGL
            if (Bridge.platform != null)
            {
                Bridge.platform.audioStateChanged -= OnAudioStateChanged;
                Bridge.platform.pauseStateChanged -= OnPauseStateChanged;
            }
#endif
        }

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