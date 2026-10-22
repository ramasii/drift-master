using System;
using UnityEngine;

namespace DriftMaster.Track
{
    public enum TrackPatternMode
    {
        Loop,
        RandomFromPattern,
        RandomizeSpawn
    }

    [CreateAssetMenu(menuName = "Track/Pattern Set", fileName = "TrackPatternSet")]
    public class TrackPatternSet : ScriptableObject
    {
        public TrackPatternPhase[] phases = Array.Empty<TrackPatternPhase>();
        public TrackPatternMode mode = TrackPatternMode.Loop;
    }
}
