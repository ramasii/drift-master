using UnityEngine;
using UnityEngine.SceneManagement;
using DriftMaster.Player;
using DriftMaster.Scoring;
using DriftMaster.UI;

namespace DriftMaster.Game
{
    public class GameManager : MonoBehaviour
    {
        public enum RoundState { Playing, GameOver }

        [SerializeField] private PlayerCarController player;
        [SerializeField] private ScoreTracker scoreTracker;
        [SerializeField] private ScoreHud scoreHud;
        [SerializeField] private GameOverUi gameOverUi;

        public RoundState State { get; private set; } = RoundState.Playing;

        private void Awake() => State = RoundState.Playing;

        private void OnEnable()
        {
            if (player != null) player.FellOutOfTrack += OnFell;
        }

        private void OnDisable()
        {
            if (player != null) player.FellOutOfTrack -= OnFell;
        }

        private void Start()
        {
            scoreTracker?.StartTracking();
            scoreHud?.Show();
            gameOverUi?.Hide();
            gameOverUi?.Bind(this);
        }

        private void OnFell()
        {
            if (State != RoundState.Playing) return;
            State = RoundState.GameOver;
            scoreTracker?.Stop();
            int final = Mathf.FloorToInt(scoreTracker != null ? scoreTracker.CurrentScore : 0f);
            int high = PlayerPrefs.GetInt("HighScore", 0);
            if (final > high)
            {
                high = final;
                PlayerPrefs.SetInt("HighScore", high);
                PlayerPrefs.Save();
            }
            gameOverUi?.Show(final, high);
            scoreHud?.Hide();
        }

        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        public void MainMenu() => SceneManager.LoadScene(SceneNames.MainMenu);
    }
}