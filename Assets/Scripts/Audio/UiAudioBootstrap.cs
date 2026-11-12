using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DriftMaster.Audio
{
    public static class UiAudioBootstrap
    {
        private static bool sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            UiAudioChannel.ResetInstance();
            sceneHooked = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (UiAudioChannel.Instance != null) return;

            var prefab = Resources.Load<GameObject>(UiAudioChannel.ResourcePath);
            if (prefab == null)
            {
                Debug.LogWarning("[UiAudio] Prefab 'Resources/UiAudioChannel' not found. UI buttons will be silent.");
                return;
            }

            Object.Instantiate(prefab);
            Object.DontDestroyOnLoad(UiAudioChannel.Instance.gameObject);

            ScanAll();

            if (!sceneHooked)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
                sceneHooked = true;
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var channel = UiAudioChannel.Instance;
            if (channel == null) return;
            ScanAll();
            channel.StartCoroutine(channel.DeferredRescan());
        }

        private static void ScanAll()
        {
            var channel = UiAudioChannel.Instance;
            if (channel == null) return;
            var buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var b in buttons) UiAudioChannel.RegisterButton(b);
            channel.ScanSceneButtons();
        }
    }
}
