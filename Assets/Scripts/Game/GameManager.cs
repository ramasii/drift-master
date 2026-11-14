using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DriftMaster.Player;
using DriftMaster.Scoring;
using DriftMaster.Transition;
using DriftMaster.UI;
using DriftMaster.Platform;

namespace DriftMaster.Game
{
    public class GameManager : MonoBehaviour
    {
        public enum RoundState { Playing, Paused, GameOver }

        [SerializeField] private PlayerCarController player;
        [SerializeField] private ScoreTracker scoreTracker;
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private UiScreenManager uiScreens;
        [SerializeField] private GameOverUi gameOverUi;
        [SerializeField] private PauseMenuUi pauseMenuUi;
        [SerializeField] private Button pauseButton;
        [SerializeField] private InterstitialAdGate interstitialAds;

        public RoundState State { get; private set; } = RoundState.Playing;

        private void Awake()
        {
            State = RoundState.Playing;
            Time.timeScale = 1f;
        }

        private void OnEnable()
        {
            if (player != null) player.FellOutOfTrack += OnFell;
            if (pauseButton != null) pauseButton.onClick.AddListener(Pause);
        }

        private void OnDisable()
        {
            if (player != null) player.FellOutOfTrack -= OnFell;
            if (pauseButton != null) pauseButton.onClick.RemoveListener(Pause);
        }

        private void OnDestroy() => Time.timeScale = 1f;

        private void Start()
        {
            if (scoreTracker != null) scoreTracker.StartTracking();
            if (gameOverUi != null) gameOverUi.Bind(this);
            if (pauseMenuUi != null) pauseMenuUi.Bind(this);
            if (uiScreens != null) uiScreens.ShowHud();
            BridgeBootstrap.SendGameReady();
        }

        public void Pause()
        {
            if (State != RoundState.Playing || pauseMenuUi == null) return;
            State = RoundState.Paused;
            Time.timeScale = 0f;

            int current = Mathf.FloorToInt(scoreTracker != null ? scoreTracker.CurrentScore : 0f);
            int high = BridgeSave.HighScore;
            if (current > high) high = current;
            int coins = coinCounter != null ? coinCounter.Count : (CoinCounter.Instance != null ? CoinCounter.Instance.Count : 0);
            pauseMenuUi.SetResult(current, high, coins);

            if (uiScreens != null) uiScreens.OpenPanel(pauseMenuUi);
            else pauseMenuUi.Open();
        }

        public void Resume()
        {
            if (State != RoundState.Paused) return;
            State = RoundState.Playing;
            Time.timeScale = 1f;
            if (uiScreens != null) uiScreens.ShowHud();
            else pauseMenuUi.Close();
        }

        private void OnFell()
        {
            if (State == RoundState.GameOver) return;
            State = RoundState.GameOver;
            Time.timeScale = 1f;
            if (scoreTracker != null) scoreTracker.Stop();

            int final = Mathf.FloorToInt(scoreTracker != null ? scoreTracker.CurrentScore : 0f);
            int high = BridgeSave.HighScore;
            if (final > high)
            {
                high = final;
                BridgeSave.SaveHighScore(high);
            }
            int coins = coinCounter != null ? coinCounter.Count : (CoinCounter.Instance != null ? CoinCounter.Instance.Count : 0);
            BridgeSave.AddCoins(coins);

            if (interstitialAds != null) interstitialAds.TryShowOnGameOver();

            if (gameOverUi == null) return;
            gameOverUi.SetResult(final, high, coins);
            if (uiScreens != null) uiScreens.OpenPanel(gameOverUi);
            else gameOverUi.Open();
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneTransitioner.Load(SceneManager.GetActiveScene().name);
        }

        public void MainMenu()
        {
            Time.timeScale = 1f;
            SceneTransitioner.Load(SceneNames.MainMenu);
        }
    }
}
