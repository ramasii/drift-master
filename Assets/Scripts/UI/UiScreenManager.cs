using UnityEngine;

namespace DriftMaster.UI
{
    /// <summary>
    /// Single owner of "which UI is visible".
    /// While a <see cref="UiPanel"/> is open: Dark Background alpha = 1 and every HUD element is hidden.
    /// When no panel is open: Dark Background alpha = 0 and the HUD is shown again.
    /// </summary>
    public class UiScreenManager : MonoBehaviour
    {
        private const float BackgroundVisible = 1f;
        private const float BackgroundHidden = 0f;

        [Header("Background")]
        [SerializeField] private CanvasGroup darkBackground;

        [Header("HUD (hidden while a panel is open)")]
        [SerializeField] private GameObject[] hudElements;

        [Header("Panels")]
        [SerializeField] private UiPanel[] panels;

        private UiPanel current;

        public UiPanel Current => current;

        /// <summary>Close every panel and show the in-game HUD.</summary>
        public void ShowHud()
        {
            CloseAllPanels();
            SetBackground(false);
            SetHudActive(true);
        }

        /// <summary>Open a panel exclusively: dark background on, HUD off.</summary>
        public void OpenPanel(UiPanel panel)
        {
            if (panel == null) return;

            CloseAllPanels();
            SetHudActive(false);
            SetBackground(true);

            current = panel;
            current.Open();
        }

        /// <summary>Close the active panel and return to the HUD.</summary>
        public void ClosePanel() => ShowHud();

        private void CloseAllPanels()
        {
            if (panels != null)
            {
                foreach (var p in panels)
                    if (p != null) p.Close();
            }

            if (current != null) current.Close();
            current = null;
        }

        private void SetBackground(bool visible)
        {
            if (darkBackground == null) return;
            darkBackground.alpha = visible ? BackgroundVisible : BackgroundHidden;
            darkBackground.blocksRaycasts = visible;
            darkBackground.interactable = visible;
        }

        private void SetHudActive(bool active)
        {
            if (hudElements == null) return;
            foreach (var go in hudElements)
                if (go != null) go.SetActive(active);
        }
    }
}
