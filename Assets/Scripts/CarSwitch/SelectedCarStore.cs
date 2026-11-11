using UnityEngine;
using DriftMaster.Platform;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Single source of truth untuk mobil yang dipilih pemain, dikenali lewat ID (bukan index).
    /// Nilai runtime langsung dipakai antar-scene (menu -> gameplay), sedangkan
    /// <see cref="BridgeSave"/> menyimpannya agar pilihan tetap ada setelah aplikasi dibuka ulang.
    /// </summary>
    public static class SelectedCarStore
    {
        private static bool hasRuntimeSelection;
        private static string runtimeId = string.Empty;

        /// <summary>ID mobil yang sedang dipilih (preview runtime jika ada, jika tidak yang tersimpan).</summary>
        public static string Id => hasRuntimeSelection ? runtimeId : BridgeSave.SelectedCarId;

        /// <summary>
        /// Index mobil terpilih di katalog. ID tidak dikenal (mis. entri dihapus) atau mobil tersimpan
        /// yang tidak dimiliki jatuh ke mobil default katalog.
        /// </summary>
        public static int GetIndex(CarCatalog catalog)
        {
            if (catalog == null || catalog.Count == 0) return 0;

            int index = catalog.IndexOf(Id);
            if (index < 0 || (!hasRuntimeSelection && !catalog.IsOwned(index)))
                index = catalog.DefaultIndex;
            return index;
        }

        /// <summary>
        /// Memperbarui preview pilihan di memori TANPA menulis ke storage.
        /// Dipakai untuk browsing mobil locked di carousel: tampilan berubah, tetapi
        /// <see cref="BridgeSave.SelectedCarId"/> (storage) tidak berubah.
        /// </summary>
        public static void SetPreview(CarCatalog catalog, int index)
        {
            if (catalog == null) return;
            runtimeId = catalog.GetId(index);
            hasRuntimeSelection = true;
        }

        /// <summary>
        /// Dipanggil saat pemain memilih mobil baru dari menu: selalu update preview in-memory,
        /// tetapi persist ke <see cref="BridgeSave"/> HANYA jika mobil sudah dimiliki
        /// (mobil locked hanya preview, tidak mengubah storage).
        /// </summary>
        public static void Set(CarCatalog catalog, int index)
        {
            if (catalog == null) return;
            runtimeId = catalog.GetId(index);
            hasRuntimeSelection = true;
            if (catalog.IsOwned(index))
                BridgeSave.SetSelectedCar(runtimeId);
        }

        /// <summary>Bersihkan state runtime; Id kembali membaca BridgeSave.SelectedCarId.</summary>
        public static void ClearSelection()
        {
            hasRuntimeSelection = false;
            runtimeId = string.Empty;
        }
    }
}
