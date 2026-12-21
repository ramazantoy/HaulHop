using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The materials and terrain layers the course is drawn with.</summary>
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

        [Header("Mechanisms")]
        [SerializeField, Tooltip("The gate's leaf; stretched to the gate's size. Empty draws a plain box.")]
        private Mesh _gateMesh;

        [SerializeField] private Material _gateMaterial;

        [SerializeField, Tooltip("A plate's disk; stretched to the plate's size and laid flat. Empty draws a plain disk.")]
        private Mesh _plateMesh;

        [SerializeField] private Material _plateMaterial;

        [SerializeField, Tooltip("An elevator's platform; stretched to the platform's size. Empty draws a plain slab.")]
        private Mesh _elevatorMesh;

        [SerializeField] private Material _elevatorMaterial;

        [SerializeField, Tooltip("A lever's base with its post; made as wide as the lever's disk. Empty draws a plain disk and post.")]
        private Mesh _leverMesh;

        [SerializeField] private Material _leverMaterial;

        [SerializeField, Tooltip("A seesaw's board; its long axis is the model's X, stretched to the board's size. Empty draws a plain box.")]
        private Mesh _seesawBoardMesh;

        [SerializeField] private Material _seesawBoardMaterial;

        [SerializeField, Tooltip("A seesaw's post; as high as the board's pivot and stretched to the post's width. Empty draws a plain cylinder.")]
        private Mesh _seesawPostMesh;

        [SerializeField] private Material _seesawPostMaterial;

        [SerializeField, Tooltip("One side of a plank seat's frame; its long axis is the model's X, stretched to the side's length. Pale, as it is tinted. Empty draws plain boxes.")]
        private Mesh _seatRailMesh;

        [SerializeField] private Material _seatRailMaterial;

        [SerializeField, Tooltip("A checkpoint's flag pole with its base; as tall as the pole. Empty draws a plain cylinder.")]
        private Mesh _flagMesh;

        [SerializeField] private Material _flagMaterial;

        [Header("Terrain")]
        [SerializeField, Tooltip("In order: sand, light rock, mid rock, dark rock, road.")]
        private TerrainLayer[] _terrainLayers = new TerrainLayer[5];

        [SerializeField, Tooltip("Draws the terrain; the builder copies it and gives the copy the terrain's control maps.")]
        private Material _terrain;

        public Material Terrain => _terrain;
        public Material Checkpoint => _checkpoint;
        public Material PlateTruck => _plateTruck;
        public Material PlateBuggy => _plateBuggy;
        public Mesh GateMesh => _gateMesh;
        public Material GateMaterial => _gateMaterial;
        public Mesh PlateMesh => _plateMesh;
        public Mesh ElevatorMesh => _elevatorMesh;
        public Material ElevatorMaterial => _elevatorMaterial;
        public Mesh LeverMesh => _leverMesh;
        public Material LeverMaterial => _leverMaterial;
        public Mesh SeesawBoardMesh => _seesawBoardMesh;
        public Material SeesawBoardMaterial => _seesawBoardMaterial;
        public Mesh SeesawPostMesh => _seesawPostMesh;
        public Material SeesawPostMaterial => _seesawPostMaterial;
        public Mesh SeatRailMesh => _seatRailMesh;
        public Material SeatRailMaterial => _seatRailMaterial;
        public Mesh FlagMesh => _flagMesh;
        public Material FlagMaterial => _flagMaterial;
        public Material PlateMaterial => _plateMaterial;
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
