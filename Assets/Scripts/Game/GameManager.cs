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
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private UiScreenManager uiScreens;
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
            if (scoreTracker != null) scoreTracker.StartTracking();
            if (gameOverUi != null) gameOverUi.Bind(this);
            if (uiScreens != null) uiScreens.ShowHud();
        }

        private void OnFell()
        {
            if (State != RoundState.Playing) return;
            State = RoundState.GameOver;
            if (scoreTracker != null) scoreTracker.Stop();

            int final = Mathf.FloorToInt(scoreTracker != null ? scoreTracker.CurrentScore : 0f);
            int high = PlayerPrefs.GetInt("HighScore", 0);
            if (final > high)
            {
                high = final;
                PlayerPrefs.SetInt("HighScore", high);
                PlayerPrefs.Save();
            }
            int coins = coinCounter != null ? coinCounter.Count : (CoinCounter.Instance != null ? CoinCounter.Instance.Count : 0);

            if (gameOverUi == null) return;
            gameOverUi.SetResult(final, high, coins);
            if (uiScreens != null) uiScreens.OpenPanel(gameOverUi);
            else gameOverUi.Open();
        }

        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        public void MainMenu() => SceneManager.LoadScene(SceneNames.MainMenu);
    }
}
