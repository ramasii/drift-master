using UnityEngine;
using TMPro;
using DriftMaster.Scoring;

namespace DriftMaster.UI
{
    /// <summary>
    /// HUD text showing current score during play.
    /// Visibility is controlled by <see cref="UiScreenManager"/>.
    /// </summary>
    public class ScoreHud : MonoBehaviour
    {
        [SerializeField] private ScoreTracker scoreTracker;
        [SerializeField] private TMP_Text scoreText;

        private void Update()
        {
            if (scoreTracker == null || scoreText == null) return;
            scoreText.text = "Score: " + Mathf.FloorToInt(scoreTracker.CurrentScore);
        }
    }
}
