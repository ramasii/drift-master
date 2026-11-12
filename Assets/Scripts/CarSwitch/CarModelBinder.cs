using UnityEngine;
using DriftMaster.Platform;
using DriftMaster.VFX;

namespace DriftMaster.CarSwitch
{
    /// <summary>
    /// Menukar visual mobil di scene gameplay dengan model yang dipilih di main menu.
    /// Model default (child <c>Car Model</c>) diganti prefab dari <see cref="CarCatalog"/>
    /// tanpa mengubah rig/fisika Player Car.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)]
    public class CarModelBinder : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private CarCatalog catalog;

        [Header("Scene References")]
        [Tooltip("Parent visual mobil (Player Car/Car Model).")]
        [SerializeField] private Transform modelAnchor;
        [Tooltip("Wheel trail controller yang perlu me-refresh daftar trail setelah model diganti.")]
        [SerializeField] private WheelTrailController wheelTrails;

        [Header("Behaviour")]
        [Tooltip("ID mobil yang visual default-nya sudah terpasang di scene (Player Car/Car Model). " +
                 "Saat mobil ini dipilih, model default dipertahankan agar setup seperti wheel trail tidak hilang. " +
                 "Kosong = pakai mobil default katalog.")]
        [SerializeField] private string defaultModelId;

        private GameObject defaultModel;
        private GameObject spawnedModel;
        private int appliedIndex = -1;

        private void Awake()
        {
            if (modelAnchor == null)
                modelAnchor = transform.Find("Car Model");

            if (wheelTrails == null)
                wheelTrails = GetComponent<WheelTrailController>();

            if (modelAnchor != null && modelAnchor.childCount > 0)
                defaultModel = modelAnchor.GetChild(0).gameObject;

            ApplySelectedModel();
        }

        private void OnEnable()
        {
            // Pada WebGL, data tersimpan baru selesai dimuat secara async setelah scene aktif.
            BridgeSave.LoadCompleted += ApplySelectedModel;
        }

        private void OnDisable()
        {
            BridgeSave.LoadCompleted -= ApplySelectedModel;
        }

        /// <summary>Memasang ulang model sesuai pilihan yang tersimpan.</summary>
        public void ApplySelectedModel()
        {
            Apply(SelectedCarStore.GetIndex(catalog));
        }

        /// <summary>Index mobil yang visual default-nya sudah ada di scene.</summary>
        private int ResolveDefaultModelIndex()
        {
            int index = catalog.IndexOf(defaultModelId);
            return index >= 0 ? index : catalog.DefaultIndex;
        }

        /// <summary>Memasang prefab mobil pada index tertentu (otomatis di-wrap oleh katalog).</summary>
        public void Apply(int index)
        {
            if (catalog == null || catalog.Count == 0 || modelAnchor == null)
            {
                Debug.LogError($"{nameof(CarModelBinder)}: catalog atau modelAnchor belum di-assign.", this);
                return;
            }

            int defaultIndex = ResolveDefaultModelIndex();

            index = catalog.WrapIndex(index);
            if (!catalog.IsOwned(index)) index = defaultIndex;
            if (appliedIndex == index && (spawnedModel != null || (defaultModel != null && defaultModel.activeSelf)))
                return;

            if (index == defaultIndex && defaultModel != null)
            {
                DestroySpawnedModel();
                defaultModel.SetActive(true);
                appliedIndex = index;

                if (wheelTrails != null)
                    wheelTrails.RefreshTrails();
                return;
            }

            GameObject prefab = catalog.GetPrefab(index);
            if (prefab == null)
            {
                Debug.LogError($"{nameof(CarModelBinder)}: prefab mobil index {index} kosong.", this);
                return;
            }

            DestroySpawnedModel();
            if (defaultModel != null)
                defaultModel.SetActive(false);

            spawnedModel = Instantiate(prefab, modelAnchor, false);
            spawnedModel.transform.localPosition = Vector3.zero;
            spawnedModel.transform.localRotation = Quaternion.identity;
            spawnedModel.transform.localScale = prefab.transform.localScale;
            appliedIndex = index;

            if (wheelTrails != null)
                wheelTrails.RefreshTrails();
        }

        private void DestroySpawnedModel()
        {
            if (spawnedModel == null) return;
            Destroy(spawnedModel);
            spawnedModel = null;
        }
    }
}
