using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Everything that defines the course: the canyon, the ledges and the stations in order, each with its road. Add, remove or reorder
    /// stations here; the layout follows.
    /// </summary>
    [Serializable]
    public sealed class CourseSpec
    {
        [SerializeField, Min(1f), Tooltip("Distance over which a connector's road takes the width and edges of the station beside it (m).")]
        private float _widthBlend = 20f;

        [SerializeField, Range(0.1f, 15f), Tooltip("Height of every ledge above the road beside it (m).")]
        private float _ledgeHeight = 5f;

        [SerializeField, Tooltip("World height of the basin floor below the open edges (m).")]
        private float _basinFloor = -15f;

        [SerializeField, Tooltip("The course curls around a basin: its two ends are joined across, and everything open drops into it.")]
        private bool _hasBasin;

        [SerializeField, Tooltip("World height of the water in the basin.")]
        private float _basinWater = -12f;

        [SerializeField, Range(0f, 10f), Tooltip("How far the basin floor rises and falls: its high spots stand out of the water (m).")]
        private float _basinRelief = 3f;

        [SerializeField, Range(2f, 30f), Tooltip("Height of the rock ridge between a walled stretch of road and the basin, above the road (m).")]
        private float _basinRim = 12f;

        [SerializeField, Min(2f), Tooltip("Lowest the canyon wall rises above the road (m).")]
        private float _wallHeightMin = 14f;

        [SerializeField, Min(2f), Tooltip("Highest the canyon wall rises above the road (m).")]
        private float _wallHeightMax = 30f;

        [SerializeField, Tooltip("Seed of the canyon's noise.")]
        private int _seed = 7;

        [SerializeField, Tooltip("Build the puzzles as solved (doors gone, ramps where mechanisms will be), so the course can be driven " +
                                 "through while there are no mechanisms. Off shows them as the players will find them.")]
        private bool _solved = true;

        [SerializeReference]
        private List<StationSettings> _stations = new List<StationSettings>();

        public float WidthBlend => _widthBlend;
        public float LedgeHeight => _ledgeHeight;
        public float BasinFloor => _basinFloor;
        public bool HasBasin => _hasBasin;
        public float BasinWater => _basinWater;
        public float BasinRelief => _basinRelief;
        public float BasinRim => _basinRim;
        public float WallHeightMin => _wallHeightMin;
        public float WallHeightMax => _wallHeightMax;
        public int Seed => _seed;
        public bool Solved => _solved;
        public IReadOnlyList<StationSettings> Stations => _stations;

        /// <summary>The nine stations of the first course: the six of the design plus three new mixes of the same mechanics.</summary>
        public static CourseSpec Default() => new CourseSpec
        {
            _stations = new List<StationSettings>
            {
                Station<BumpsSettings>("warmup", 58f, new ConnectorSettings(50f, 0f, 0f)),
                Station<GateTunnelSettings>("mineGate", 36f, new ConnectorSettings(50f, 30f, 2f)),
                Station<CliffLiftSettings>("highRock", 52f, new ConnectorSettings(60f, -40f, 0f)),
                Station<ChasmSettings>("chasm", 54f, new ConnectorSettings(70f, 20f, 3f)),
                Station<CrateStepSettings>("crateStep", 40f, new ConnectorSettings(50f, -50f, -1f)),
                Station<WeightGateSettings>("weightGate", 40f, new ConnectorSettings(60f, 40f, 2f)),
                Station<CatapultSettings>("catapult", 74f, new ConnectorSettings(70f, -30f, 4f)),
                Station<RiverCrossingSettings>("river", 56f, new ConnectorSettings(60f, 45f, -3f)),
                Station<FinishSettings>("summit", 40f, new ConnectorSettings(80f, -35f, 6f)),
            },
        };

        private const float PassageWidth = 16f;

        /// <summary>
        /// The course being built: a horseshoe around a basin, climbing from the river to the mine, with five squares joined by
        /// narrow passages. The inner side of each square looks down into the basin; the last three are still empty.
        /// </summary>
        public static CourseSpec Horseshoe() => new CourseSpec
        {
            _hasBasin = true,
            _stations = new List<StationSettings>
            {
                Square("start", 25f, 30f, 0f, new ConnectorSettings(0f, 0f, 0f)),
                Open<GateTunnelSettings>("riverGate", 45f, 45f, Passage(70f, -15f, 3f)),
                Open<HighLedgeSettings>("highLedge", 60f, 55f, Passage(130f, 45f, 10f)),
                Square("chasm", 55f, 50f, 0f, Passage(90f, 60f, -5f)),
                Square("catapult", 60f, 60f, 5f, Passage(160f, 60f, 12f)),
                Square("mine", 60f, 55f, 5f, Passage(150f, 60f, 10f)),
                Summit("finish", 25f, 30f, Passage(10f, 0f, 0f)),
            },
        };

        private static ConnectorSettings Passage(float length, float turn, float climb) =>
            new ConnectorSettings(length, turn, climb, new RoadProfile(PassageWidth));

        private static StationSettings Square(string nameKey, float length, float width, float rise, ConnectorSettings connector)
        {
            var station = new SquareSettings(rise);
            station.Configure(nameKey, length, connector, new RoadProfile(width, RoadSide.Right));
            return station;
        }

        /// <summary>A station of the horseshoe: its right side is open to the basin.</summary>
        private static T Open<T>(string nameKey, float length, float width, ConnectorSettings connector) where T : StationSettings, new()
        {
            var station = new T();
            station.Configure(nameKey, length, connector, new RoadProfile(width, RoadSide.Right));
            return station;
        }

        private static StationSettings Summit(string nameKey, float length, float width, ConnectorSettings connector)
        {
            var station = new FinishSettings(14f);
            station.Configure(nameKey, length, connector, new RoadProfile(width, RoadSide.Right));
            return station;
        }

        private static T Station<T>(string nameKey, float length, ConnectorSettings connector) where T : StationSettings, new()
        {
            var station = new T();
            station.Configure(nameKey, length, connector);
            return station;
        }
    }
}
