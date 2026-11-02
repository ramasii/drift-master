using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

namespace DriftMaster.Transition
{
    /// <summary>
    /// Orchestrates a scene change: wipe covers screen -> load scene -> wipe leaves screen.
    /// Persists across scenes. Use <see cref="Load(string)"/> from anywhere.
    /// </summary>
    public class SceneTransitioner : MonoBehaviour
    {
        [SerializeField] private SceneTransitionConfig config;
        [SerializeField] private ScreenWipe wipe;

        public static SceneTransitioner Instance { get; private set; }

        public bool IsBusy { get; private set; }

        /// <summary>Load a scene with the transition. Falls back to a plain load if no transitioner exists.</summary>
        public static void Load(string sceneName)
        {
            if (Instance != null) Instance.LoadScene(sceneName);
            else SceneManager.LoadScene(sceneName);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            wipe.Hide();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void LoadScene(string sceneName)
        {
            if (IsBusy) return;
            StartCoroutine(Run(sceneName));
        }

        private IEnumerator Run(string sceneName)
        {
            IsBusy = true;

            yield return wipe.Cover(config).WaitForCompletion();

            yield return SceneManager.LoadSceneAsync(sceneName);

            if (config.HoldDuration > 0f)
                yield return new WaitForSecondsRealtime(config.HoldDuration);

            yield return wipe.Reveal(config).WaitForCompletion();

            IsBusy = false;
        }
    }
}
