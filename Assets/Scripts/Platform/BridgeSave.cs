using System;
using System.Collections.Generic;
using UnityEngine;
using DriftMaster.CarSwitch;
#if UNITY_WEBGL
using Playgama;
#endif

namespace DriftMaster.Platform
{
    /// <summary>
    /// Sumber tunggal progres pemain (high score, coins, mobil dimiliki &amp; terpilih).
    /// Mobil dikenali lewat ID unik dari <see cref="CarCatalog"/> (bukan index), sehingga
    /// mengubah urutan entri katalog tidak menggeser kepemilikan/pilihan.
    /// Menulis/membaca lewat Playgama Bridge storage saat build WebGL dan PlayerPrefs di editor/platform lain,
    /// dengan fallback ke PlayerPrefs bila bridge belum siap supaya load tidak pernah macet.
    /// </summary>
    public static class BridgeSave
    {
        public const string HighScoreKey = "HighScore";
        public const string TotalCoinsKey = "TotalCoins";
        public const string SelectedCarKey = "SelectedCarId";
        public const string OwnedCarIdsKey = "OwnedCarIds";

        // Key lama berbasis index; dihapus saat reset supaya tidak ada sisa data.
        private const string LegacySelectedCarKey = "SelectedCarIndex";
        private const string LegacyOwnedCarMaskKey = "OwnedCarMask";

        private const char OwnedIdSeparator = ',';

        public static int HighScore { get; private set; }
        public static int TotalCoins { get; private set; }
        /// <summary>ID mobil terpilih yang tersimpan (kosong = pakai mobil default katalog).</summary>
        public static string SelectedCarId { get; private set; } = string.Empty;
        public static bool Loaded { get; private set; }

        private static readonly HashSet<string> ownedCarIds = new HashSet<string>();
        private static bool loading;
        private static readonly List<Action> pendingCallbacks = new List<Action>();

        public static event Action LoadCompleted;

        /// <summary>
        /// Editor selalu memakai PlayerPrefs. Bridge storage hanya ada di build WebGL; memakainya di editor
        /// membuat reset dari Inspector (edit mode) menulis ke tempat berbeda dari yang dibaca saat Play.
        /// </summary>
        private static bool UseBridge => !Application.isEditor;

        /// <summary>
        /// Reset semua state statis di awal play mode. Wajib karena project memakai Enter Play Mode
        /// Options tanpa domain reload, sehingga nilai sesi sebelumnya (termasuk flag loading) bisa nyangkut.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            HighScore = 0;
            TotalCoins = 0;
            SelectedCarId = string.Empty;
            ownedCarIds.Clear();
            Loaded = false;
            loading = false;
            pendingCallbacks.Clear();
            LoadCompleted = null;
        }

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
            if (!UseBridge)
            {
                LoadFromPlayerPrefs();
                CompleteLoad();
                return;
            }

            var storage = Bridge.storage;
            if (storage == null)
            {
                Debug.LogWarning("[BridgeSave] Bridge storage belum siap; load memakai PlayerPrefs.");
                LoadFromPlayerPrefs();
                CompleteLoad();
                return;
            }

            try
            {
                storage.Get(new List<string> { HighScoreKey, TotalCoinsKey, SelectedCarKey, OwnedCarIdsKey }, (success, values) =>
                {
                    if (!ApplyStorageValues(success, values))
                        LoadFromPlayerPrefs();
                    CompleteLoad();
                });
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BridgeSave] Load dari bridge storage gagal ({e.GetType().Name}: {e.Message}); fallback ke PlayerPrefs.");
                LoadFromPlayerPrefs();
                CompleteLoad();
            }
#else
            LoadFromPlayerPrefs();
            CompleteLoad();
#endif
        }

        private static bool ApplyStorageValues(bool success, List<string> values)
        {
            if (!success) return false;
            if (values == null) return true;

            if (values.Count > 0 && int.TryParse(values[0], out var highScore)) HighScore = highScore;
            if (values.Count > 1 && int.TryParse(values[1], out var totalCoins)) TotalCoins = totalCoins;
            SelectedCarId = values.Count > 2 && values[2] != null ? values[2].Trim() : string.Empty;
            ParseOwnedIds(values.Count > 3 ? values[3] : null);
            return true;
        }

        private static void LoadFromPlayerPrefs()
        {
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            TotalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
            SelectedCarId = PlayerPrefs.GetString(SelectedCarKey, string.Empty).Trim();
            ParseOwnedIds(PlayerPrefs.GetString(OwnedCarIdsKey, string.Empty));
        }

        private static void ParseOwnedIds(string raw)
        {
            ownedCarIds.Clear();
            if (string.IsNullOrEmpty(raw)) return;

            foreach (string part in raw.Split(OwnedIdSeparator))
            {
                string id = part.Trim();
                if (id.Length > 0) ownedCarIds.Add(id);
            }
        }

        private static string SerializeOwnedIds()
        {
            return string.Join(OwnedIdSeparator.ToString(), ownedCarIds);
        }

        private static void CompleteLoad()
        {
            if (Loaded) return;

            Loaded = true;
            loading = false;

            var callbacks = pendingCallbacks.ToArray();
            pendingCallbacks.Clear();
            foreach (var callback in callbacks) InvokeSafely(callback);
            InvokeSafely(LoadCompleted);
        }

        private static void InvokeSafely(Action callback)
        {
            if (callback == null) return;
            try
            {
                callback.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Tulis satu nilai ke bridge storage bila tersedia, jika tidak ke PlayerPrefs.
        /// Semua penulisan lewat sini supaya bridge yang belum siap tidak melempar NullReferenceException.
        /// </summary>
        private static void WriteStorageInt(string key, int value)
        {
#if UNITY_WEBGL
            if (UseBridge)
            {
                try
                {
                    var storage = Bridge.storage;
                    if (storage != null)
                    {
                        storage.Set(key, value);
                        return;
                    }

                    Debug.LogWarning($"[BridgeSave] Bridge storage belum siap; '{key}' hanya disimpan di PlayerPrefs.");
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[BridgeSave] Gagal menulis '{key}' ke bridge storage ({e.GetType().Name}: {e.Message}); fallback ke PlayerPrefs.");
                }
            }
#endif
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

        private static void WriteStorageString(string key, string value)
        {
#if UNITY_WEBGL
            if (UseBridge)
            {
                try
                {
                    var storage = Bridge.storage;
                    if (storage != null)
                    {
                        storage.Set(key, value);
                        return;
                    }

                    Debug.LogWarning($"[BridgeSave] Bridge storage belum siap; '{key}' hanya disimpan di PlayerPrefs.");
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[BridgeSave] Gagal menulis '{key}' ke bridge storage ({e.GetType().Name}: {e.Message}); fallback ke PlayerPrefs.");
                }
            }
#endif
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
        }

        public static void SetSelectedCar(string id)
        {
            SelectedCarId = id ?? string.Empty;
            WriteStorageString(SelectedCarKey, SelectedCarId);
        }

        public static void SaveHighScore(int value)
        {
            if (value <= HighScore) return;
            HighScore = value;
            WriteStorageInt(HighScoreKey, value);
        }

        public static void AddCoins(int amount)
        {
            TotalCoins += amount;
            WriteStorageInt(TotalCoinsKey, TotalCoins);
        }

        /// <summary>Apakah mobil dengan ID ini sudah dibeli. Mobil default katalog dicek lewat <see cref="CarCatalog.IsOwned"/>.</summary>
        public static bool IsOwned(string id)
        {
            return !string.IsNullOrEmpty(id) && ownedCarIds.Contains(id);
        }

        public static void SetOwned(string id, bool owned)
        {
            if (string.IsNullOrEmpty(id)) return;

            bool changed = owned ? ownedCarIds.Add(id) : ownedCarIds.Remove(id);
            if (!changed) return;

            WriteStorageString(OwnedCarIdsKey, SerializeOwnedIds());
        }

        /// <summary>Hapus semua kepemilikan dan kembalikan seleksi ke mobil default.</summary>
        public static void ResetOwnedCars(string defaultCarId)
        {
            ownedCarIds.Clear();
            SelectedCarId = defaultCarId ?? string.Empty;
            SelectedCarStore.ClearSelection();

            WriteStorageString(OwnedCarIdsKey, string.Empty);
            WriteStorageString(SelectedCarKey, SelectedCarId);

            // Bersihkan sisa data format lama (berbasis index).
            PlayerPrefs.DeleteKey(LegacySelectedCarKey);
            PlayerPrefs.DeleteKey(LegacyOwnedCarMaskKey);
            PlayerPrefs.Save();

            if (loading && !Loaded)
                Debug.LogWarning("[BridgeSave] ResetOwnedCars: load masih berjalan; hasil load bisa menimpa nilai in-memory.");

            if (Loaded && Application.isPlaying)
                InvokeSafely(LoadCompleted);
        }

        public static bool SpendCoins(int amount)
        {
            if (amount < 0) return false;
            if (TotalCoins < amount) return false;
            TotalCoins -= amount;
            WriteStorageInt(TotalCoinsKey, TotalCoins);
            return true;
        }
    }
}
