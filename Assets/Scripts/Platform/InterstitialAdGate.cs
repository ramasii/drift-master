using UnityEngine;
#if UNITY_WEBGL
using Playgama;
#endif

namespace DriftMaster.Platform
{
    /// <summary>
    /// Gerbang interstitial ads yang bisa diatur lewat Inspector: jeda minimum antar iklan
    /// dan jumlah game over minimum sebelum iklan boleh tampil.
    /// Statistik sesi disimpan statis supaya restart scene tidak mereset hitungan.
    /// </summary>
    public class InterstitialAdGate : MonoBehaviour
    {
        [Header("Interstitial Ads")]
        [SerializeField] private bool adsEnabled = true;

        [SerializeField, Min(0f)]
        [Tooltip("Jeda minimum (detik) sejak iklan terakhir tampil sebelum iklan berikutnya boleh tampil.")]
        private float minSecondsBetweenAds = 120f;

        [SerializeField, Min(0)]
        [Tooltip("Jumlah game over minimum sejak game dibuka sebelum iklan boleh tampil sama sekali.")]
        private int minGameOversBeforeAds = 3;

        [SerializeField]
        [Tooltip("Nama placement yang dikirim ke Playgama Bridge.")]
        private string placement = "game_over";

        private static int gameOverCount;
        private static float lastAdShownAt;
        private static bool hasShownAd;

        /// <summary>Reset statistik sesi saat masuk play mode (domain reload dimatikan di project ini).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            gameOverCount = 0;
            lastAdShownAt = 0f;
            hasShownAd = false;
        }

        /// <summary>
        /// Dipanggil sekali setiap game over. Menaikkan hitungan lalu menampilkan interstitial
        /// hanya jika semua syarat di Inspector terpenuhi.
        /// </summary>
        /// <returns>True bila interstitial benar-benar diminta tampil.</returns>
        public bool TryShowOnGameOver()
        {
            gameOverCount++;

            if (!adsEnabled) return false;
            if (gameOverCount < minGameOversBeforeAds) return false;
            if (hasShownAd && Time.realtimeSinceStartup - lastAdShownAt < minSecondsBetweenAds) return false;
            if (!IsInterstitialAvailable()) return false;

            // Catat percobaan sekarang juga: event state dari bridge belum tentu datang,
            // dan jeda tetap harus dihormati walau iklan gagal tampil (no fill).
            hasShownAd = true;
            lastAdShownAt = Time.realtimeSinceStartup;

#if UNITY_WEBGL
            Bridge.advertisement.ShowInterstitial(placement);
#endif
            return true;
        }

        private static bool IsInterstitialAvailable()
        {
#if UNITY_WEBGL
            return Bridge.advertisement != null && Bridge.advertisement.isInterstitialSupported;
#else
            return false;
#endif
        }
    }
}
