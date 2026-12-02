using System;
using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// Everything that defines the course: the road, the canyon walls and the stations in order. Add, remove or reorder
    /// stations here; the layout follows.
    /// </summary>
    [Serializable]
    public sealed class CourseSpec
    {
        [SerializeField, Range(8f, 24f), Tooltip("Half the width of the road (m).")]
        private float _roadHalfWidth = 13f;

        [SerializeField, Min(2f), Tooltip("Lowest the canyon wall rises above the road (m).")]
        private float _wallHeightMin = 14f;

        [SerializeField, Min(2f), Tooltip("Highest the canyon wall rises above the road (m).")]
        private float _wallHeightMax = 30f;

        [SerializeField, Tooltip("Seed of the canyon's noise.")]
        private int _seed = 7;

        [SerializeReference]
        private List<StationSettings> _stations = new List<StationSettings>();

        public float RoadHalfWidth => _roadHalfWidth;
        public float WallHeightMin => _wallHeightMin;
        public float WallHeightMax => _wallHeightMax;
        public int Seed => _seed;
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

        private static T Station<T>(string nameKey, float length, ConnectorSettings connector) where T : StationSettings, new()
        {
            var station = new T();
            station.Configure(nameKey, length, connector);
            return station;
        }
    }
}
