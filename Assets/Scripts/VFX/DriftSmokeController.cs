using UnityEngine;
using DriftMaster.Player;

namespace DriftMaster.VFX
{
    [DisallowMultipleComponent]
    public class DriftSmokeController : MonoBehaviour
    {
        [SerializeField] private PlayerCarController carController;
        [SerializeField] private ParticleSystem[] smokeSystems;

        private void Awake()
        {
            if (carController == null)
                carController = GetComponent<PlayerCarController>();

            if (smokeSystems == null || smokeSystems.Length == 0)
                smokeSystems = GetComponentsInChildren<ParticleSystem>(true);
        }

        private void Update()
        {
            bool drifting = carController != null && carController.IsDrifting;
            if (smokeSystems == null)
                return;

            for (int i = 0; i < smokeSystems.Length; i++)
            {
                ParticleSystem ps = smokeSystems[i];
                if (ps == null) continue;

                var emission = ps.emission;
                if (emission.enabled != drifting)
                {
                    emission.enabled = drifting;
                }
            }
        }
    }
}
