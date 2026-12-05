using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The course and how finely its terrain is built. Edit it, then press Rebuild on the Course object.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Course Config", fileName = "CourseConfig")]
    public sealed class CourseConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Road, canyon walls and stations.")]
        private CourseSpec _spec = CourseSpec.Horseshoe();

        [SerializeField, Tooltip("Terrain heightmap size; a power of two plus one. Larger is smoother and slower to build.")]
        private int _heightmapResolution = 513;

        [SerializeField, Tooltip("Terrain paint map size; a power of two.")]
        private int _alphamapResolution = 512;

        [SerializeField, Range(1f, 20f), Tooltip("Terrain Pixel Error: how coarse the terrain may be drawn at a distance.")]
        private float _pixelError = 6f;

        public CourseSpec Spec => _spec;
        public int HeightmapResolution => _heightmapResolution;
        public int AlphamapResolution => _alphamapResolution;
        public float PixelError => _pixelError;
    }
}
