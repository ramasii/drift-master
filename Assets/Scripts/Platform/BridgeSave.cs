using System;
using UnityEngine;
#if UNITY_WEBGL
using Playgama;
#endif

namespace DriftMaster.Platform
{
    public static class BridgeSave
    {
        public const string HighScoreKey = "HighScore";
        public const string TotalCoinsKey = "TotalCoins";

        public static int HighScore { get; private set; }
        public static int TotalCoins { get; private set; }
        public static bool Loaded { get; private set; }

        public static void Load(Action onLoaded = null)
        {
#if UNITY_WEBGL
            Bridge.storage.Get(new System.Collections.Generic.List<string> { HighScoreKey, TotalCoinsKey }, (success, values) =>
            {
                if (success && values != null)
                {
                    if (values.Count > 0 && int.TryParse(values[0], out var hs)) HighScore = hs;
                    if (values.Count > 1 && int.TryParse(values[1], out var tc)) TotalCoins = tc;
                }
                Loaded = true;
                onLoaded?.Invoke();
            });
#else
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            TotalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
            Loaded = true;
            onLoaded?.Invoke();
#endif
        }

        public static void SaveHighScore(int value)
        {
            if (value <= HighScore) return;
            HighScore = value;
#if UNITY_WEBGL
            Bridge.storage.Set(HighScoreKey, value);
#else
            PlayerPrefs.SetInt(HighScoreKey, value);
            PlayerPrefs.Save();
#endif
        }

        public static void AddCoins(int amount)
        {
            TotalCoins += amount;
#if UNITY_WEBGL
            Bridge.storage.Set(TotalCoinsKey, TotalCoins);
#else
            PlayerPrefs.SetInt(TotalCoinsKey, TotalCoins);
            PlayerPrefs.Save();
#endif
        }
    }
}