using System.Collections.Generic;
using UnityEngine;
using DriftMaster.Player;

namespace DriftMaster.VFX
{
    /// <summary>
    /// Toggles rear-wheel trail renderers based on PlayerCarController.IsDrifting.
    /// </summary>
    [DisallowMultipleComponent]
    public class WheelTrailController : MonoBehaviour
    {
        [SerializeField] private PlayerCarController carController;

        [Tooltip("Trail renderers to toggle. Leave empty to use every TrailRenderer found in the children.")]
        [SerializeField] private TrailRenderer[] trails;

        private readonly List<TrailRenderer> activeTrails = new List<TrailRenderer>();

        private void Awake()
        {
            if (carController == null)
                carController = GetComponent<PlayerCarController>();

            RefreshTrails();
        }

        private void LateUpdate()
        {
            bool drifting = carController != null && carController.IsDrifting;

            for (int i = 0; i < activeTrails.Count; i++)
            {
                if (activeTrails[i] != null)
                    activeTrails[i].emitting = drifting;
            }
        }

        /// <summary>
        /// Rebuilds the runtime trail list. Uses the manually assigned trails when they are active,
        /// otherwise collects every active TrailRenderer in the children. Inactive trails (for example
        /// from a car model that was swapped out) are ignored.
        /// </summary>
        [ContextMenu("Refresh Trails")]
        public void RefreshTrails()
        {
            activeTrails.Clear();

            if (trails != null)
            {
                for (int i = 0; i < trails.Length; i++)
                {
                    if (trails[i] != null && trails[i].gameObject.activeInHierarchy && !activeTrails.Contains(trails[i]))
                        activeTrails.Add(trails[i]);
                }
            }

            if (activeTrails.Count == 0)
                activeTrails.AddRange(GetComponentsInChildren<TrailRenderer>(false));

            for (int i = 0; i < activeTrails.Count; i++)
                activeTrails[i].emitting = false;
        }
    }
}
