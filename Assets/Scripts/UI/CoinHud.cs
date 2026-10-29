using UnityEngine;
using TMPro;
using DriftMaster.Scoring;

namespace DriftMaster.UI
{
    /// <summary>
    /// HUD showing collected coin count during play.
    /// </summary>
    public class CoinHud : MonoBehaviour
    {
        [SerializeField] private CoinCounter coinCounter;
        [SerializeField] private TMP_Text coinText;

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);

        private void OnEnable()
        {
            if (coinCounter != null) coinCounter.Changed += OnChanged;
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
            if (coinText != null) coinText.text = "Coins: " + count;
        }
    }
}
