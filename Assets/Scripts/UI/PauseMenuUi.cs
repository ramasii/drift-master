using UnityEngine;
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
    }
}
