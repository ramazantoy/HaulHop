using AF.Core;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The course in the scene. Its children are built from the config (Rebuild in the inspector) and thrown away when it is
    /// rebuilt: put nothing of your own under it. It stays at the origin: the layout is in world space.
    /// </summary>
    public sealed class CourseRoot : MonoBehaviour
    {
        [SerializeField, Required, Tooltip("What to build.")]
        private CourseConfig _config;

        [SerializeField, Required, Tooltip("What to build it with.")]
        private CoursePalette _palette;

        [SerializeField, Required, Tooltip("What to dress it with.")]
        private DecorSet _decor;

        [SerializeField, Required, Tooltip("The vehicles the course is checked against.")]
        private VehicleSizes _vehicles;

        [SerializeField, Required, Tooltip("The terrain data the builder fills.")]
        private TerrainData _terrainData;

        [SerializeField, HideInInspector]
        private int _builtHash;

        [SerializeField, HideInInspector]
        private bool _built;

        public CourseConfig Config => _config;
        public CoursePalette Palette => _palette;
        public VehicleSizes Vehicles => _vehicles;
        public DecorSet Decor => _decor;
        public TerrainData TerrainData => _terrainData;

        /// <summary>True once the children have been built from a config.</summary>
        public bool IsBuilt => _built;

        /// <summary>The layout hash the children were built from.</summary>
        public int BuiltHash => _builtHash;

        /// <summary>True if the config has changed since the children were built.</summary>
        public bool IsStale => !_built || _builtHash != CourseLayout.Compute(_config.Spec).Hash;

        internal void MarkBuilt(int hash)
        {
            _builtHash = hash;
            _built = true;
        }
    }
}
