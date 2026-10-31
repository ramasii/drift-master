using UnityEngine;
using TMPro;
using DriftMaster.Scoring;

namespace DriftMaster.UI
{
    /// <summary>
    /// HUD text showing collected coin count during play.
    /// Visibility is controlled by <see cref="UiScreenManager"/>.
    /// </summary>
    public class CoinHud : MonoBehaviour
    {
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private TMP_Text coinText;

        private void OnEnable()
        {
            if (coinCounter == null) return;
            coinCounter.Changed += OnChanged;
            UpdateText(coinCounter.Count);
        }

        private void OnDisable()
        {
            if (coinCounter != null) coinCounter.Changed -= OnChanged;
        }

        private void Start()
        {
            UpdateText(coinCounter != null ? coinCounter.Count : 0);
        }

        private void OnChanged(int count) => UpdateText(count);

        private void UpdateText(int count)
        {
            if (coinText != null) coinText.text = "" + count;
        }
    }
}
