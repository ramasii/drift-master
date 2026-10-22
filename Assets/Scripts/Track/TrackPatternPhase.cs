using System;
using UnityEngine;

namespace DriftMaster.Track
{
    [Serializable]
    public class TrackPatternPhase
    {
        public string phaseName;
        public Vector3[] directions = Array.Empty<Vector3>();
        public int repeatCount = 1;
    }
}
