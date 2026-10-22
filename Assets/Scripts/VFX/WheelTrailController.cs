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
        [SerializeField] private TrailRenderer[] trails;

        private void Awake()
        {
            if (carController == null)
                carController = GetComponent<PlayerCarController>();

            if (trails == null || trails.Length == 0)
                trails = GetComponentsInChildren<TrailRenderer>(true);
        }

        private void LateUpdate()
        {
            bool drifting = carController != null && carController.IsDrifting;
            if (trails == null)
                return;

            for (int i = 0; i < trails.Length; i++)
            {
                if (trails[i] != null)
                    trails[i].emitting = drifting;
            }
        }
    }
}
