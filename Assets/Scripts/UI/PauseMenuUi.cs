using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DriftMaster.Game;

namespace DriftMaster.UI
{
    /// <summary>
    /// View component for the pause menu panel.
    /// Visibility is controlled by <see cref="UiScreenManager"/>.
    /// </summary>
    public class PauseMenuUi : UiPanel
    {
        [SerializeField] private TMP_Text finalScoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private TMP_Text coinScoreText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private bool bound;

        public void Bind(GameManager manager)
        {
            if (bound || manager == null) return;
            if (resumeButton != null) resumeButton.onClick.AddListener(manager.Resume);
            if (restartButton != null) restartButton.onClick.AddListener(manager.Restart);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(manager.MainMenu);
            bound = true;
        }

        public void SetResult(float finalScore, int highScore, int coins = 0)
        {
            if (finalScoreText != null) finalScoreText.text = "Score: " + Mathf.FloorToInt(finalScore);
            if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
            if (coinScoreText != null) coinScoreText.text = coins.ToString();
        }
    }
}
