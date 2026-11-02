using UnityEngine;

namespace DriftMaster.Track
{
    /// <summary>
    /// Chains segment intro delays so intros happen one after another.
    /// A segment starts counting its own start delay only after the previous segment's delay has finished.
    /// </summary>
    public class TrackIntroQueue
    {
        private float lastDelayEndTime;

        /// <summary>
        /// Reserves the next slot in the chain.
        /// </summary>
        /// <param name="startDelay">The segment's own start delay (seconds).</param>
        /// <returns>Seconds from now until this segment's intro should begin.</returns>
        public float Enqueue(float startDelay)
        {
            float now = Time.time;
            float delayEndTime = Mathf.Max(now, lastDelayEndTime) + Mathf.Max(0f, startDelay);
            lastDelayEndTime = delayEndTime;
            return delayEndTime - now;
        }

        public void Reset()
        {
            lastDelayEndTime = 0f;
        }
    }
}
