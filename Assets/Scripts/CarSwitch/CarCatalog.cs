using UnityEngine;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Daftar model mobil yang bisa dipilih pemain (single source of truth urutan & jumlah mobil).
    /// Tambah mobil baru cukup dengan menambahkan prefab ke list ini lewat Inspector.
    /// </summary>
    [CreateAssetMenu(fileName = "CarCatalog", menuName = "DriftMaster/Car Catalog")]
    public class CarCatalog : ScriptableObject
    {
        [Tooltip("Prefab visual mobil, berurutan. Pivot prefab harus di titik dasar mobil (sama seperti Car Model).")]
        [SerializeField] private GameObject[] carModelPrefabs;

        /// <summary>Jumlah mobil yang terdaftar.</summary>
        public int Count => carModelPrefabs != null ? carModelPrefabs.Length : 0;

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
            return Count == 0 ? null : carModelPrefabs[WrapIndex(index)];
        }
    }
}
