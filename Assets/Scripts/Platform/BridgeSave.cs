using System;
using System.Collections.Generic;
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
        public const string SelectedCarKey = "SelectedCarIndex";
        public const string OwnedCarMaskKey = "OwnedCarMask";

        public static int HighScore { get; private set; }
        public static int TotalCoins { get; private set; }
        public static int SelectedCarIndex { get; private set; }
        public static bool Loaded { get; private set; }

        private static int ownedCarMask = 1;
        private static bool loading;
        private static readonly List<Action> pendingCallbacks = new List<Action>();

        public static event Action LoadCompleted;

        public static void Load(Action onLoaded = null)
        {
            if (Loaded)
            {
                onLoaded?.Invoke();
                return;
            }

            if (onLoaded != null) pendingCallbacks.Add(onLoaded);
            if (loading) return;
            loading = true;

#if UNITY_WEBGL
            Bridge.storage.Get(new List<string> { HighScoreKey, TotalCoinsKey, SelectedCarKey, OwnedCarMaskKey }, (success, values) =>
            {
                if (success && values != null)
                {
                    if (values.Count > 0 && int.TryParse(values[0], out var hs)) HighScore = hs;
                    if (values.Count > 1 && int.TryParse(values[1], out var tc)) TotalCoins = tc;
                    if (values.Count > 2 && int.TryParse(values[2], out var car)) SelectedCarIndex = car;
                    if (values.Count > 3 && int.TryParse(values[3], out var mask)) ownedCarMask = mask;
                }
                else
                {
                    ownedCarMask = 1;
                }
                CompleteLoad();
            });
#else
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            TotalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
            SelectedCarIndex = PlayerPrefs.GetInt(SelectedCarKey, 0);
            ownedCarMask = PlayerPrefs.GetInt(OwnedCarMaskKey, 1);
            CompleteLoad();
#endif
        }

        private static void CompleteLoad()
        {
            ownedCarMask |= 1;

            if (!IsOwned(SelectedCarIndex))
            {
                int sanitized = 0;
                for (int i = SelectedCarIndex; i >= 0; i--)
                {
                    if (IsOwned(i)) { sanitized = i; break; }
                }
                SelectedCarIndex = sanitized;
            }

            Loaded = true;
            loading = false;

            var callbacks = pendingCallbacks.ToArray();
            pendingCallbacks.Clear();
            foreach (var callback in callbacks) callback?.Invoke();
            LoadCompleted?.Invoke();
        }

        public static void SetSelectedCar(int index)
        {
            SelectedCarIndex = Mathf.Max(0, index);
#if UNITY_WEBGL
            Bridge.storage.Set(SelectedCarKey, SelectedCarIndex);
#else
            PlayerPrefs.SetInt(SelectedCarKey, SelectedCarIndex);
            PlayerPrefs.Save();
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

        public static bool IsOwned(int index)
        {
            if (index <= 0) return true;
            if (index >= 32) return false;
            return (ownedCarMask & (1 << index)) != 0;
        }

        public static void SetOwned(int index, bool owned)
        {
            if (index <= 0) return;
            if (index >= 32) return;
            if (owned)
                ownedCarMask |= (1 << index);
            else
                ownedCarMask &= ~(1 << index);
            ownedCarMask |= 1;
#if UNITY_WEBGL
            Bridge.storage.Set(OwnedCarMaskKey, ownedCarMask);
#else
            PlayerPrefs.SetInt(OwnedCarMaskKey, ownedCarMask);
            PlayerPrefs.Save();
#endif
        }

        public static bool SpendCoins(int amount)
        {
            if (amount < 0) return false;
            if (TotalCoins < amount) return false;
            TotalCoins -= amount;
#if UNITY_WEBGL
            Bridge.storage.Set(TotalCoinsKey, TotalCoins);
#else
            PlayerPrefs.SetInt(TotalCoinsKey, TotalCoins);
            PlayerPrefs.Save();
#endif
            return true;
        }
    }
}
