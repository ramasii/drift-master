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

            Vector3 desiredPosition;
            if (groundProbe != null && !groundProbe.IsGrounded)
            {
                // Follow only XZ while airborne; keep current Y.
                desiredPosition = new Vector3(
                    target.position.x + offset.x,
                    transform.position.y,
                    target.position.z + offset.z);
            }
            else
            {
                desiredPosition = target.position + offset;
            }

            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref velocity, smoothTime);
        }
    }
}
