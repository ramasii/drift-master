using UnityEngine;

namespace DriftMaster.Transition
{
    /// <summary>
    /// Spawns the persistent transition prefab before the first scene loads,
    /// so any scene (including Gameplay opened directly in the editor) has it.
    /// </summary>
    public static class SceneTransitionBootstrap
    {
        /// <summary>Prefab path under a Resources folder, without extension.</summary>
        public const string PrefabResourcePath = "SceneTransition";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (SceneTransitioner.Instance != null) return;

            var prefab = Resources.Load<SceneTransitioner>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogWarning($"[SceneTransition] Prefab 'Resources/{PrefabResourcePath}' not found. Scenes will load without a transition.");
                return;
            }

            Object.Instantiate(prefab);
        }
    }
}
