using UnityEngine;

namespace HaulHop.Drive
{
    /// <summary>How vehicles are put back on the course.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Course Drive Config", fileName = "CourseDrive")]
    public sealed class CourseDriveConfig : ScriptableObject
    {
        [SerializeField, Min(1f), Tooltip("A vehicle this far below the road beside it has fallen off (m).")]
        private float _fallDepth = 6f;

        [SerializeField, Min(0f), Tooltip("Height above a checkpoint's floor at which a vehicle is put down (m).")]
        private float _spawnLift = 1.2f;

        public float FallDepth => _fallDepth;
        public float SpawnLift => _spawnLift;
    }
}
