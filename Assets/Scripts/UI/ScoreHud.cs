using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DriftMaster.Scoring;

namespace DriftMaster.UI
{
    /// <summary>
    /// HUD showing current score during play.
    /// </summary>
    public class ScoreHud : MonoBehaviour
    {
        [SerializeField] private ScoreTracker scoreTracker;
        [SerializeField] private TMP_Text scoreText;

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);

        private void Update()
        {
            if (scoreTracker == null || scoreText == null) return;
            scoreText.text = "Score: " + Mathf.FloorToInt(scoreTracker.CurrentScore);
        }
    }
}