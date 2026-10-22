using UnityEngine;
using DriftMaster.Player;

namespace DriftMaster.Camera
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float smoothTime = 0.15f;
        [SerializeField] private Vector3 velocity;
        [SerializeField] private TrackGroundProbe groundProbe;

        private Vector3 offset;

        private void Start()
        {
            if (target != null)
                offset = transform.position - target.position;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            if (groundProbe != null && !groundProbe.IsGrounded)
                return; 

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref velocity, smoothTime);
        }
    }
}
