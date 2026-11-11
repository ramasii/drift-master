using UnityEngine;
using DriftMaster.Platform;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Single source of truth untuk index mobil yang dipilih pemain.
    /// Nilai runtime langsung dipakai antar-scene (menu -> gameplay), sedangkan
    /// <see cref="BridgeSave"/> menyimpannya agar pilihan tetap ada setelah aplikasi dibuka ulang.
    /// </summary>
    public static class SelectedCarStore
    {
        private static bool hasRuntimeSelection;
        private static int runtimeIndex;

        /// <summary>Index mobil yang sedang dipilih (belum di-wrap ke jumlah katalog).</summary>
        public static int Index => hasRuntimeSelection ? runtimeIndex : BridgeSave.SelectedCarIndex;

        /// <summary>
        /// Memperbarui preview pilihan di memori TANPA menulis ke storage.
        /// Dipakai untuk browsing mobil locked di carousel: tampilan berubah, tetapi
        /// <see cref="BridgeSave.SelectedCarIndex"/> (storage) tidak berubah.
        /// </summary>
        public static void SetPreview(int index)
        {
            runtimeIndex = Mathf.Max(0, index);
            hasRuntimeSelection = true;
        }

        /// <summary>
        /// Dipanggil saat pemain memilih mobil baru dari menu: selalu update preview in-memory,
        /// tetapi persist ke <see cref="BridgeSave"/> HANYA jika mobil sudah dimiliki
        /// (mobil locked hanya preview, tidak mengubah storage).
        /// </summary>
        public static void Set(int index)
        {
            runtimeIndex = Mathf.Max(0, index);
            hasRuntimeSelection = true;
            if (BridgeSave.IsOwned(runtimeIndex))
                BridgeSave.SetSelectedCar(runtimeIndex);
        }
    }
}
