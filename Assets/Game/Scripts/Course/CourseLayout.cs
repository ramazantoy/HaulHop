using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// What a <see cref="CourseSpec"/> turns into: every box of geometry, marker, cut and sample of the road, in world space.
    /// Pure computation: the same spec always gives the same layout, which is what the builder and the stale check rely on.
    /// </summary>
    public sealed class CourseLayout
    {
        /// <summary>Distance between two samples of the road's middle line (m).</summary>
        internal const float PathStep = 4f;

        private const int BoundSpan = 4;
        private const float BoundOffset = 1.5f;
        private const float BoundThickness = 1f;
        private const float BoundHeight = 40f;
        private const float BoundLift = 10f;
        private const float MinBoundLength = 0.5f;

        private readonly List<CoursePiece> _pieces = new List<CoursePiece>();
        private readonly List<CourseMarkerData> _markers = new List<CourseMarkerData>();
        private readonly List<CourseCut> _cuts = new List<CourseCut>();
        private readonly List<PathSample> _path = new List<PathSample>();
        private readonly List<StationFrame> _stations = new List<StationFrame>();

        private CourseLayout(CourseSpec spec)
        {
            RoadHalfWidth = spec.RoadHalfWidth;
            WallHeightMin = spec.WallHeightMin;
            WallHeightMax = spec.WallHeightMax;
            Seed = spec.Seed;
        }

        public IReadOnlyList<CoursePiece> Pieces => _pieces;
        public IReadOnlyList<CourseMarkerData> Markers => _markers;
        public IReadOnlyList<CourseCut> Cuts => _cuts;
        public IReadOnlyList<PathSample> Path => _path;
        public IReadOnlyList<StationFrame> Stations => _stations;
        public float RoadHalfWidth { get; }
        public float WallHeightMin { get; }
        public float WallHeightMax { get; }
        public int Seed { get; }

        /// <summary>Changes whenever anything the builder would build changes.</summary>
        public int Hash { get; private set; }

        public static CourseLayout Compute(CourseSpec spec)
        {
            var layout = new CourseLayout(spec);
            var position = Vector3.zero;
            var yaw = 0f;
            for (var i = 0; i < spec.Stations.Count; i++)
            {
                var settings = spec.Stations[i];
                if (i > 0) AddConnector(layout._path, ref position, ref yaw, settings.Connector);

                var builder = new StationBuilder(i, position, yaw, spec.RoadHalfWidth);
                StationShapes.Build(settings, builder);
                builder.AddPath(layout._path, settings.Length, PathStep);
                layout._stations.Add(new StationFrame(i, settings.Kind, settings.NameKey, position, yaw, settings.Length));
                layout._pieces.AddRange(builder.Pieces);
                layout._markers.AddRange(builder.Markers);
                layout._cuts.AddRange(builder.Cuts);
                (position, yaw) = builder.FrameAt(settings.Length);
            }
            layout.AddBounds();
            layout.Hash = layout.ComputeHash();
            return layout;
        }

        private static void AddConnector(List<PathSample> path, ref Vector3 position, ref float yaw, ConnectorSettings connector)
        {
            var count = Mathf.Max(1, Mathf.CeilToInt(connector.Length / PathStep));
            var step = connector.Length / count;
            var startYaw = yaw;
            var startY = position.y;
            for (var k = 1; k <= count; k++)
            {
                var t = Mathf.SmoothStep(0f, 1f, (float)k / count);
                var heading = startYaw + connector.TurnDegrees * t;
                position += Quaternion.Euler(0f, heading, 0f) * Vector3.forward * step;
                position.y = startY + connector.Climb * t;
                if (k < count) path.Add(new PathSample(position, heading, -1, 0f));
            }
            yaw = startYaw + connector.TurnDegrees;
        }

        /// <summary>Invisible walls along both road edges, a few samples long each.</summary>
        private void AddBounds()
        {
            for (var i = 0; i < _path.Count - 1; i += BoundSpan)
            {
                var from = _path[i].Position;
                var to = _path[Mathf.Min(i + BoundSpan, _path.Count - 1)].Position;
                var along = new Vector3(to.x - from.x, 0f, to.z - from.z);
                if (along.magnitude < MinBoundLength) continue;

                var rotation = Quaternion.LookRotation(along.normalized);
                var middle = (from + to) * 0.5f + Vector3.up * BoundLift;
                var size = new Vector3(BoundThickness, BoundHeight, along.magnitude + BoundThickness);
                foreach (var side in new[] { -1f, 1f })
                {
                    var center = middle + rotation * Vector3.right * (side * (RoadHalfWidth + BoundOffset));
                    _pieces.Add(new CoursePiece(PieceKind.Bound, CourseSurface.RockDark, center, size, rotation, -1));
                }
            }
        }

        private int ComputeHash()
        {
            unchecked
            {
                var h = (int)2166136261;
                h = Mix(h, RoadHalfWidth);
                h = Mix(h, WallHeightMin);
                h = Mix(h, WallHeightMax);
                h = (h ^ Seed) * 16777619;
                foreach (var piece in _pieces)
                {
                    h = (h ^ (int)piece.Kind) * 16777619;
                    h = (h ^ (int)piece.Surface) * 16777619;
                    h = Mix(h, piece.Center);
                    h = Mix(h, piece.Size);
                    h = Mix(h, piece.Rotation.eulerAngles);
                }
                foreach (var marker in _markers)
                {
                    h = (h ^ (int)marker.Kind) * 16777619;
                    h = Mix(h, marker.Position);
                    h = Mix(h, marker.Radius);
                    h = Mix(h, marker.Size);
                }
                foreach (var cut in _cuts)
                {
                    h = Mix(h, cut.Center);
                    h = Mix(h, cut.HalfWidth);
                    h = Mix(h, cut.HalfLength);
                    h = Mix(h, cut.Depth);
                    h = Mix(h, cut.WaterDepth);
                }
                foreach (var sample in _path)
                {
                    h = Mix(h, sample.Position);
                    h = Mix(h, sample.Carve);
                }
                return h;
            }
        }

        private static int Mix(int hash, float value) => unchecked((hash ^ Mathf.RoundToInt(value * 100f)) * 16777619);

        private static int Mix(int hash, Vector3 value) => Mix(Mix(Mix(hash, value.x), value.y), value.z);
    }
}
