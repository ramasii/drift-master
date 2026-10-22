using UnityEngine;

namespace DriftMaster.Scoring
{
    /// <summary>
    /// Accumulates horizontal distance traveled by a target Transform as the score.
    /// </summary>
    public class ScoreTracker : MonoBehaviour
    {
        [SerializeField] private Transform target;

        /// <summary>Current accumulated score in meters (float).</summary>
        public float CurrentScore { get; private set; }

        /// <summary>Score as an int (floor).</summary>
        public int DisplayScore => Mathf.FloorToInt(CurrentScore);

        /// <summary>Whether tracking is active.</summary>
        public bool IsTracking { get; private set; }

        private Vector2 lastPosition;

        /// <summary>Records baseline lastPosition from target and enables tracking.</summary>
        public void StartTracking()
        {
            if (target != null)
                lastPosition = new Vector2(target.position.x, target.position.z);
            IsTracking = true;
        }

        /// <summary>Disables tracking.</summary>
        public void Stop() => IsTracking = false;

        private void Update()
        {
            if (!IsTracking || target == null) return;
            Vector2 current = new Vector2(target.position.x, target.position.z);
            CurrentScore += Vector2.Distance(current, lastPosition);
            lastPosition = current;
        }
    }
}