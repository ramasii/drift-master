using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using DriftMaster.Game;
using DriftMaster.Transition;
using DriftMaster.Platform;
using DriftMaster.CarSwitch;
using Coffee.UIExtensions;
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

        [Header("Coins")]
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private string coinsFormat = "Coins: {0}";

        [Header("Car Purchase")]
        [SerializeField] private CarCatalog catalog;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text buyButtonText;
        [Tooltip("Root \"Locked Cue\". Null-safe.")]
        [SerializeField] private CanvasGroup lockedCue;
        [Tooltip("Child \"Buy Particle/Particle System\". Null-safe.")]
        [SerializeField] private UIParticle buyParticle;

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
            if (buyButton != null) buyButton.onClick.AddListener(OnBuyClick);
            BridgeSave.LoadCompleted += RefreshSelection;
            BridgeSave.LoadCompleted += RefreshCoins;
            CarSwitcher.SelectionChanged += OnSelectionChanged;
        }

        private void OnDisable()
        {
            if (playButton != null) playButton.onClick.RemoveListener(OnPlay);
            if (quitButton != null) quitButton.onClick.RemoveListener(OnQuit);
            if (buyButton != null) buyButton.onClick.RemoveListener(OnBuyClick);
            BridgeSave.LoadCompleted -= RefreshSelection;
            BridgeSave.LoadCompleted -= RefreshCoins;
            CarSwitcher.SelectionChanged -= OnSelectionChanged;
        }

        private void Start()
        {
            BridgeBootstrap.SendGameReady();
            BridgeSave.Load(() =>
            {
                if (highScoreText != null)
                    highScoreText.text = "High Score: " + BridgeSave.HighScore;
                RefreshSelection();
                RefreshCoins();
            });
            RefreshSelection();
            RefreshCoins();
        }

        private void OnSelectionChanged(int index)
        {
            RefreshSelection();
        }

        private int SelectedCatalogIndex() => SelectedCarStore.GetIndex(catalog);

        private bool IsOwned(int index) => catalog == null || catalog.IsOwned(index);

        /// <summary>Kosongkan teks sampai data selesai dimuat, supaya tidak sempat menampilkan 0 palsu.</summary>
        private void RefreshCoins()
        {
            if (coinsText == null) return;
            coinsText.text = BridgeSave.Loaded
                ? string.Format(coinsFormat, BridgeSave.TotalCoins)
                : string.Empty;
        }

        private void SetLockedCueVisible(bool visible)
        {
            if (lockedCue == null) return;
            lockedCue.alpha = visible ? 1f : 0f;
            lockedCue.blocksRaycasts = visible;
            lockedCue.interactable = visible;
        }

        private void PlayBuyParticle()
        {
            if (buyParticle == null) return;
            buyParticle.Stop();
            buyParticle.Clear();
            buyParticle.Play();
        }

        private void RefreshSelection()
        {
            int index = SelectedCatalogIndex();
            bool owned = IsOwned(index);
            int price = catalog != null ? catalog.GetPrice(index) : 0;

            if (playButton != null) playButton.interactable = owned;
            if (buyButton != null) buyButton.gameObject.SetActive(!owned);
            if (!owned && buyButtonText != null) buyButtonText.text = $"Buy {price}";
            bool showCue = !owned && BridgeSave.Loaded;
            SetLockedCueVisible(showCue);
        }

        private void OnBuyClick()
        {
            int index = SelectedCatalogIndex();
            if (IsOwned(index))
            {
                RefreshSelection();
                return;
            }

            int price = catalog != null ? catalog.GetPrice(index) : 0;
            if (!BridgeSave.SpendCoins(price))
            {
                if (buyButton != null)
                    buyButton.transform.DOPunchScale(Vector3.one * 0.15f, 0.35f, 6, 0.5f);
                return;
            }

            BridgeSave.SetOwned(catalog.GetId(index), true);
            SelectedCarStore.Set(catalog, index);
            PlayBuyParticle();
            RefreshSelection();
            RefreshCoins();
        }

        private void OnPlay()
        {
            if (!IsOwned(SelectedCatalogIndex()))
            {
                RefreshSelection();
                return;
            }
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
