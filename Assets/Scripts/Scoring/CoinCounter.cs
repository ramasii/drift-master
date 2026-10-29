using System;
using UnityEngine;

namespace DriftMaster.Scoring
{
    /// <summary>
    /// Tracks collected coins during a run.
    /// </summary>
    public class CoinCounter : MonoBehaviour
    {
        public static CoinCounter Instance { get; private set; }

        public int Count { get; private set; }

        public event Action<int> Changed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Add(int amount)
        {
            Count += amount;
            Changed?.Invoke(Count);
        }

        public void ResetCount()
        {
            Count = 0;
            Changed?.Invoke(Count);
        }
    }
}
