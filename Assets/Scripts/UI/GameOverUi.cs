using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DriftMaster.Game;

namespace DriftMaster.UI
{
    /// <summary>
    /// View component for the game over panel.
    /// </summary>
    public class GameOverUi : MonoBehaviour
    {
        [SerializeField] private TMP_Text finalScoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private GameManager manager;
        private bool bound;

        public void Bind(GameManager m)
        {
            if (bound) return;
            manager = m;
            if (restartButton != null && manager != null)
                restartButton.onClick.AddListener(manager.Restart);
            if (mainMenuButton != null && manager != null)
                mainMenuButton.onClick.AddListener(manager.MainMenu);
            bound = true;
        }

        public void Show(float finalScore, int highScore)
        {
            if (finalScoreText != null) finalScoreText.text = "Final Score: " + Mathf.FloorToInt(finalScore);
            if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}