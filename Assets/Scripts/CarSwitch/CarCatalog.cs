using System;
using System.Collections.Generic;
using UnityEngine;
using DriftMaster.Platform;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Daftar model mobil yang bisa dipilih pemain (single source of truth urutan & jumlah mobil).
    /// Tambah mobil baru cukup dengan menambahkan entri ke list ini lewat Inspector.
    /// Kepemilikan & pilihan disimpan berdasarkan ID entri, jadi urutan list boleh diubah bebas.
    /// </summary>
    [CreateAssetMenu(fileName = "CarCatalog", menuName = "DriftMaster/Car Catalog")]
    public class CarCatalog : ScriptableObject
    {
        private const int GeneratedIdLength = 8;

        [Serializable]
        private class CarEntry
        {
            [Tooltip("ID unik & permanen (dipakai untuk save). Dibuat otomatis, jangan diubah setelah ada pemain yang menyimpan progres.")]
            public string id;

            [Tooltip("Prefab visual mobil.")]
            public GameObject prefab;

            [Tooltip("Harga mobil ini (koin). Nilai negatif dianggap 0.")]
            public int price;

            [Tooltip("Dimiliki sejak awal tanpa dibeli. Minimal satu entri harus dicentang.")]
            public bool ownedByDefault;
        }

        [Tooltip("Daftar mobil. Satu entri = ID + prefab + harga. Urutan hanya mengatur urutan carousel, bukan kepemilikan.")]
        [SerializeField] private CarEntry[] carEntries;

        /// <summary>Jumlah mobil yang terdaftar.</summary>
        public int Count => carEntries != null ? carEntries.Length : 0;

        /// <summary>Index mobil default: entri pertama yang ownedByDefault, atau 0.</summary>
        public int DefaultIndex
        {
            get
            {
                for (int i = 0; i < Count; i++)
                {
                    if (carEntries[i] != null && carEntries[i].ownedByDefault) return i;
                }
                return 0;
            }
        }

        /// <summary>ID mobil default.</summary>
        public string DefaultId => GetId(DefaultIndex);

        /// <summary>Mengubah index apa pun (termasuk negatif) menjadi index valid secara looping.</summary>
        public int WrapIndex(int index)
        {
            int count = Count;
            if (count == 0) return 0;
            return ((index % count) + count) % count;
        }

        /// <summary>Prefab pada index (otomatis di-wrap).</summary>
        public GameObject GetPrefab(int index)
        {
            if (Count == 0) return null;
            CarEntry entry = carEntries[WrapIndex(index)];
            return entry != null ? entry.prefab : null;
        }

        /// <summary>Harga mobil pada index (otomatis di-wrap). Kosong/pendek = 0.</summary>
        public int GetPrice(int index)
        {
            if (Count == 0) return 0;
            CarEntry entry = carEntries[WrapIndex(index)];
            return entry == null ? 0 : Mathf.Max(0, entry.price);
        }

        /// <summary>ID mobil pada index (otomatis di-wrap). Kosong bila katalog kosong.</summary>
        public string GetId(int index)
        {
            if (Count == 0) return string.Empty;
            CarEntry entry = carEntries[WrapIndex(index)];
            return entry != null && entry.id != null ? entry.id : string.Empty;
        }

        /// <summary>Index entri dengan ID ini, atau -1 bila tidak ada.</summary>
        public int IndexOf(string id)
        {
            if (string.IsNullOrEmpty(id)) return -1;
            for (int i = 0; i < Count; i++)
            {
                if (carEntries[i] != null && carEntries[i].id == id) return i;
            }
            return -1;
        }

        /// <summary>Apakah mobil pada index ini dimiliki (default atau sudah dibeli).</summary>
        public bool IsOwned(int index)
        {
            if (Count == 0) return false;
            CarEntry entry = carEntries[WrapIndex(index)];
            if (entry == null) return false;
            return entry.ownedByDefault || BridgeSave.IsOwned(entry.id);
        }

        [ContextMenu("Reset Owned Cars")]
        private void ResetOwnedCars()
        {
            BridgeSave.ResetOwnedCars(DefaultId);
            Debug.Log($"[CarCatalog] Kepemilikan mobil direset: hanya mobil default (ID '{DefaultId}') dimiliki, seleksi ke default.", this);
        }

#if UNITY_EDITOR
        /// <summary>
        /// Menjamin tiap entri punya ID unik: entri baru/kosong dan hasil duplikasi (ID kembar) diberi ID baru,
        /// dan minimal satu mobil default selalu ada.
        /// </summary>
        private void OnValidate()
        {
            if (carEntries == null || carEntries.Length == 0) return;

            var seen = new HashSet<string>();
            bool changed = false;
            bool hasDefault = false;

            for (int i = 0; i < carEntries.Length; i++)
            {
                CarEntry entry = carEntries[i];
                if (entry == null) continue;

                string clean = SanitizeId(entry.id);
                if (string.IsNullOrEmpty(clean) || !seen.Add(clean))
                {
                    do { clean = GenerateId(); } while (!seen.Add(clean));
                }

                if (clean != entry.id)
                {
                    entry.id = clean;
                    changed = true;
                }

                hasDefault |= entry.ownedByDefault;
            }

            if (!hasDefault && carEntries[0] != null)
            {
                carEntries[0].ownedByDefault = true;
                changed = true;
            }

            if (changed) UnityEditor.EditorUtility.SetDirty(this);
        }

        // Koma dipakai sebagai pemisah di save, jadi tidak boleh ada di dalam ID.
        private static string SanitizeId(string id)
        {
            return string.IsNullOrEmpty(id) ? string.Empty : id.Trim().Replace(',', '_');
        }

        private static string GenerateId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, GeneratedIdLength);
        }
#endif
    }
}
