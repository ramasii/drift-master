using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DriftMaster.Game;
using DriftMaster.Transition;
using DriftMaster.Platform;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DriftMaster.UI
{
    /// <summary>
    /// View component for the main menu scene.
    /// </summary>
    public class MainMenuUi : MonoBehaviour
    {
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        private bool isLoading;

        private void Awake()
        {
#if UNITY_WEBGL
            if (quitButton != null) quitButton.gameObject.SetActive(false);
#endif
        }

        private void OnEnable()
        {
            if (playButton != null) playButton.onClick.AddListener(OnPlay);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
        }

        private void OnDisable()
        {
            if (playButton != null) playButton.onClick.RemoveListener(OnPlay);
            if (quitButton != null) quitButton.onClick.RemoveListener(OnQuit);
        }

        private void Start()
        {
            BridgeBootstrap.SendGameReady();
            BridgeSave.Load(() =>
            {
                if (highScoreText != null)
                    highScoreText.text = "High Score: " + BridgeSave.HighScore;
            });
        }

        private void OnPlay()
        {
            if (isLoading) return;
            isLoading = true;
            SceneTransitioner.Load(SceneNames.Gameplay);
        }

        private void OnQuit()
        {
#if UNITY_WEBGL
            return;
#elif UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
