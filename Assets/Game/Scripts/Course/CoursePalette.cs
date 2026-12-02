using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The flat-colour materials and terrain layers the course is drawn with.</summary>
    [CreateAssetMenu(menuName = "HaulHop/Course Palette", fileName = "CoursePalette")]
    public sealed class CoursePalette : ScriptableObject
    {
        [Header("Surfaces")]
        [SerializeField] private Material _sand;
        [SerializeField] private Material _rockLight;
        [SerializeField] private Material _rockMid;
        [SerializeField] private Material _rockDark;
        [SerializeField] private Material _wood;
        [SerializeField] private Material _metal;
        [SerializeField] private Material _hazard;
        [SerializeField] private Material _water;

        [Header("Markers")]
        [SerializeField] private Material _checkpoint;
        [SerializeField] private Material _plateTruck;
        [SerializeField] private Material _plateBuggy;

        [Header("Terrain")]
        [SerializeField, Tooltip("In order: sand, light rock, mid rock, dark rock.")]
        private TerrainLayer[] _terrainLayers = new TerrainLayer[4];

        public Material Checkpoint => _checkpoint;
        public Material PlateTruck => _plateTruck;
        public Material PlateBuggy => _plateBuggy;
        public TerrainLayer[] TerrainLayers => _terrainLayers;

        public Material Surface(CourseSurface surface)
        {
            switch (surface)
            {
                case CourseSurface.Sand: return _sand;
                case CourseSurface.RockLight: return _rockLight;
                case CourseSurface.RockMid: return _rockMid;
                case CourseSurface.RockDark: return _rockDark;
                case CourseSurface.Wood: return _wood;
                case CourseSurface.Metal: return _metal;
                case CourseSurface.Hazard: return _hazard;
                case CourseSurface.Water: return _water;
                default: return _sand;
            }
        }
    }
}
