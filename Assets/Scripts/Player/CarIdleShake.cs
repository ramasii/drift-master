using UnityEngine;
using DG.Tweening;

namespace DriftMaster.Player
{
    /// <summary>
    /// Menambahkan animasi idle "shaky" pada car model (perubahan scale) menggunakan DOTween,
    /// mensimulasikan mesin menyala. Dipisahkan dari PlayerCarController agar tetap modular.
    /// </summary>
    [DisallowMultipleComponent]
    public class CarIdleShake : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Controller mobil pemain; dipakai untuk menonaktifkan shake saat mobil jatuh.")]
        [SerializeField] private PlayerCarController carController;

        [Tooltip("Transform car model (visual) yang akan di-shake skalanya.")]
        [SerializeField] private Transform carModel;

        [Header("Idle Shake Settings (DOTween)")]
        [Tooltip("Durasi satu siklus shake.")]
        [SerializeField] private float shakeDuration = 0.6f;

        [Tooltip("Kekuatan shake pada sumbu X (skala relatif).")]
        [SerializeField] private float shakeStrengthX = 0.02f;

        [Tooltip("Kekuatan shake pada sumbu Y (skala relatif).")]
        [SerializeField] private float shakeStrengthY = 0.01f;

        [Tooltip("Kekuatan shake pada sumbu Z (skala relatif).")]
        [SerializeField] private float shakeStrengthZ = 0.02f;

        [Tooltip("Jumlah getaran per siklus.")]
        [SerializeField] private int vibrato = 8;

        [Tooltip("Randomness arah getaran (0-180).")]
        [SerializeField] private float randomness = 90f;

        [Tooltip("Fade out getaran di akhir siklus.")]
        [SerializeField] private bool fadeOut = false;

        private Tween idleTween;
        private Vector3 initialScale;

        private void Reset()
        {
            if (carController == null)
            {
                carController = GetComponent<PlayerCarController>();
            }

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }
        }

        private void Awake()
        {
            if (carController == null)
            {
                carController = GetComponent<PlayerCarController>();
            }

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }

            if (carModel != null)
            {
                initialScale = carModel.localScale;
            }
        }

        private void OnEnable()
        {
            StartShake();
        }

        private void OnDisable()
        {
            StopShake();
        }

        private void OnDestroy()
        {
            StopShake();
        }

        private void Update()
        {
            if (carController != null && carController.HasFallen)
            {
                StopShake();
                return;
            }

            if (idleTween == null || !idleTween.IsActive())
            {
                StartShake();
            }
        }

        private void OnValidate()
        {
            shakeDuration = Mathf.Max(0.01f, shakeDuration);
            vibrato = Mathf.Max(1, vibrato);
            randomness = Mathf.Clamp(randomness, 0f, 180f);

            if (carModel == null)
            {
                carModel = transform.Find("Car Model");
            }
        }

        private void StartShake()
        {
            if (carModel == null) return;
            if (idleTween != null && idleTween.IsActive()) return;

            Vector3 strength = new Vector3(shakeStrengthX, shakeStrengthY, shakeStrengthZ);
            idleTween = carModel.DOShakeScale(shakeDuration, strength, vibrato, randomness, fadeOut)
                .SetLoops(-1, LoopType.Restart);
        }

        private void StopShake()
        {
            if (idleTween != null && idleTween.IsActive())
            {
                idleTween.Kill();
            }
            idleTween = null;

            if (carModel != null)
            {
                carModel.localScale = initialScale;
            }
        }
    }
}
