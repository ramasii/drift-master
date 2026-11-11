using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using DriftMaster.Platform;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Mengatur pergantian model mobil di menu secara looping.
    /// Selama transisi hanya ada 2 model di scene: model lama (keluar ke endpoint) dan model baru
    /// (masuk dari endpoint ke posisi tengah). Ukuran model mengikuti kedekatannya dengan endpoint tengah
    /// lewat <see cref="scaleByProximity"/>: di endpoint samping ukurannya 0, di tengah ukurannya 1.
    /// Setelah selesai, model lama di-destroy sehingga tersisa 1 model di <see cref="displayAnchor"/>.
    /// </summary>
    public class CarSwitcher : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private CarCatalog catalog;
        [Tooltip("Index mobil yang ditampilkan pertama kali.")]
        [SerializeField] private int startIndex;

        [Header("Scene References")]
        [Tooltip("Parent model mobil yang sedang ditampilkan (Player Car/Car Model).")]
        [SerializeField] private Transform displayAnchor;
        [SerializeField] private Transform endpointLeft;
        [SerializeField] private Transform endpointMiddle;
        [SerializeField] private Transform endpointRight;

        [Header("UI")]
        [Tooltip("Tombol kanan: mobil berikutnya masuk dari endpoint kanan.")]
        [SerializeField] private Button nextButton;
        [Tooltip("Tombol kiri: mobil sebelumnya masuk dari endpoint kiri.")]
        [SerializeField] private Button previousButton;

        [Header("Transition")]
        [SerializeField, Min(0.01f)] private float transitionDuration = 0.45f;
        [Tooltip("Ease untuk pergerakan posisi (dan otomatis scale, karena scale mengikuti posisi).")]
        [SerializeField] private Ease transitionEase = Ease.OutCubic;
        [Tooltip("Kurva ukuran model. X = kedekatan ke endpoint tengah (0 = di endpoint samping, 1 = di tengah). " +
                 "Y = pengali scale prefab (0 = hilang, 1 = ukuran normal). Nilai Y di atas 1 membuat efek pop.")]
        [SerializeField] private AnimationCurve scaleByProximity = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        private GameObject currentModel;
        private int currentIndex;
        private Vector3 anchorOffset;
        private Tween transition;

        /// <summary>Index mobil yang sedang dipilih (di dalam <see cref="CarCatalog"/>).</summary>
        public int CurrentIndex => currentIndex;

        public static event System.Action<int> SelectionChanged;

        private bool IsTransitioning => transition != null && transition.IsActive();

        private void Awake()
        {
            if (!HasValidReferences())
            {
                enabled = false;
                return;
            }

            // Selisih posisi anchor model terhadap endpoint tengah (mis. offset Y Car Model),
            // dipakai agar model di endpoint lain punya offset yang sama.
            anchorOffset = displayAnchor.position - endpointMiddle.position;

            ClearDisplayAnchor();
            currentIndex = BridgeSave.Loaded ? SelectedCarStore.GetIndex(catalog) : catalog.WrapIndex(startIndex);
            currentModel = Spawn(currentIndex, displayAnchor.position, displayAnchor.rotation, displayAnchor);
            ResetLocalPose(currentModel.transform);
        }

        private void OnEnable()
        {
            BridgeSave.LoadCompleted += OnSaveLoaded;
            if (nextButton != null) nextButton.onClick.AddListener(SwitchNext);
            if (previousButton != null) previousButton.onClick.AddListener(SwitchPrevious);
        }

        private void OnDisable()
        {
            BridgeSave.LoadCompleted -= OnSaveLoaded;
            if (nextButton != null) nextButton.onClick.RemoveListener(SwitchNext);
            if (previousButton != null) previousButton.onClick.RemoveListener(SwitchPrevious);

            // Selesaikan transisi yang masih berjalan agar tidak ada model sisa.
            if (IsTransitioning) transition.Complete(true);
        }

        /// <summary>
        /// Pada WebGL pilihan tersimpan baru selesai dimuat setelah menu tampil;
        /// sinkronkan model yang ditampilkan tanpa mengganggu transisi yang sedang berjalan.
        /// </summary>
        private void OnSaveLoaded()
        {
            if (IsTransitioning || catalog == null || displayAnchor == null) return;

            int savedIndex = SelectedCarStore.GetIndex(catalog);
            if (savedIndex == currentIndex) return;

            if (currentModel != null) Destroy(currentModel);

            currentModel = Spawn(savedIndex, displayAnchor.position, displayAnchor.rotation, displayAnchor);
            ResetLocalPose(currentModel.transform);
            currentIndex = savedIndex;
            SelectionChanged?.Invoke(currentIndex);
        }

        private void SwitchNext() => Switch(1, endpointRight, endpointLeft);

        private void SwitchPrevious() => Switch(-1, endpointLeft, endpointRight);

        private void Switch(int direction, Transform entry, Transform exit)
        {
            if (IsTransitioning || catalog.Count < 2) return;

            int targetIndex = catalog.WrapIndex(currentIndex + direction);
            Quaternion rotation = displayAnchor.rotation;

            // Simpan lebih awal agar pemilihan tetap terbawa walau pemain langsung menekan Play
            // saat animasi transisi masih berjalan.
            SelectedCarStore.Set(catalog, targetIndex);
            SelectionChanged?.Invoke(targetIndex);

            GameObject outgoing = currentModel;
            Vector3 outgoingBaseScale = catalog.GetPrefab(currentIndex).transform.localScale;
            Vector3 incomingBaseScale = catalog.GetPrefab(targetIndex).transform.localScale;

            Vector3 middlePosition = endpointMiddle.position + anchorOffset;
            Vector3 entryPosition = entry.position + anchorOffset;
            Vector3 exitPosition = exit.position + anchorOffset;

            GameObject incoming = Spawn(targetIndex, entryPosition, rotation, transform);
            incoming.transform.localScale = incomingBaseScale * EvaluateScale(0f);

            // Lepas model lama dari anchor agar tidak ikut efek shake/juice Car Model selama bergerak.
            outgoing.transform.SetParent(transform, true);

            float progress = 0f;
            transition = DOTween.To(() => progress, value => progress = value, 1f, transitionDuration)
                .SetEase(transitionEase)
                .OnUpdate(() =>
                {
                    // Model lama menjauh dari tengah (proximity 1 -> 0), model baru mendekat (0 -> 1).
                    ApplyPose(outgoing, middlePosition, exitPosition, outgoingBaseScale, progress, 1f - progress);
                    ApplyPose(incoming, entryPosition, middlePosition, incomingBaseScale, progress, progress);
                })
                .OnComplete(() => FinishSwitch(outgoing, incoming, targetIndex, incomingBaseScale));
        }

        private void ApplyPose(GameObject model, Vector3 from, Vector3 to, Vector3 baseScale, float positionProgress, float proximity)
        {
            if (model == null) return;
            model.transform.position = Vector3.LerpUnclamped(from, to, positionProgress);
            model.transform.localScale = baseScale * EvaluateScale(proximity);
        }

        private float EvaluateScale(float proximity)
        {
            return Mathf.Max(0f, scaleByProximity.Evaluate(Mathf.Clamp01(proximity)));
        }

        private void FinishSwitch(GameObject outgoing, GameObject incoming, int targetIndex, Vector3 incomingBaseScale)
        {
            if (outgoing != null) Destroy(outgoing);

            if (incoming != null)
            {
                incoming.transform.SetParent(displayAnchor, false);
                ResetLocalPose(incoming.transform);
                incoming.transform.localScale = incomingBaseScale;
            }

            currentModel = incoming;
            currentIndex = targetIndex;
            transition = null;
        }

        private GameObject Spawn(int index, Vector3 position, Quaternion rotation, Transform parent)
        {
            return Instantiate(catalog.GetPrefab(index), position, rotation, parent);
        }

        private void ClearDisplayAnchor()
        {
            for (int i = displayAnchor.childCount - 1; i >= 0; i--)
            {
                Destroy(displayAnchor.GetChild(i).gameObject);
            }
        }

        private static void ResetLocalPose(Transform model)
        {
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.identity;
        }

        private bool HasValidReferences()
        {
            bool valid = true;

            if (catalog == null || catalog.Count == 0)
            {
                Debug.LogError($"{nameof(CarSwitcher)}: {nameof(catalog)} kosong atau tidak punya mobil.", this);
                valid = false;
            }

            if (displayAnchor == null || endpointLeft == null || endpointMiddle == null || endpointRight == null)
            {
                Debug.LogError($"{nameof(CarSwitcher)}: anchor/endpoint belum di-assign.", this);
                valid = false;
            }

            return valid;
        }
    }
}
