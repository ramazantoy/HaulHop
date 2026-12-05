using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The ground the course curls around: the road's middle line closed by a straight chord between its two ends, the mouth.
    /// The chord lies a little beyond the ends, so the first and last stretch keep their own sides. Pure computation.
    /// </summary>
    public sealed class CourseBasin
    {
        /// <summary>How far beyond the road's ends the mouth lies (m).</summary>
        internal const float MouthSetback = 30f;

        private readonly Vector2[] _outline;
        private readonly float _startFloor;
        private readonly float _endFloor;

        internal CourseBasin(IReadOnlyList<PathSample> path, float floor, float water, float relief, float rim)
        {
            Floor = floor;
            Water = water;
            Relief = relief;
            Rim = rim;

            var first = path[0];
            var last = path[path.Count - 1];
            _startFloor = first.Position.y;
            _endFloor = last.Position.y;
            _outline = new Vector2[path.Count + 2];
            _outline[0] = Beyond(first, -MouthSetback);
            for (var i = 0; i < path.Count; i++) _outline[i + 1] = new Vector2(path[i].Position.x, path[i].Position.z);
            _outline[path.Count + 1] = Beyond(last, MouthSetback);

            var min = _outline[0];
            var max = _outline[0];
            foreach (var point in _outline)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
            Bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>World height of the basin's floor, before its relief.</summary>
        public float Floor { get; }

        /// <summary>World height of the water.</summary>
        public float Water { get; }

        /// <summary>How far the floor rises and falls around <see cref="Floor"/> (m).</summary>
        public float Relief { get; }

        /// <summary>Height of the rock ridge between a walled stretch of road and the basin, above the road (m).</summary>
        public float Rim { get; }

        /// <summary>The rectangle around the basin (x, z).</summary>
        public Rect Bounds { get; }

        /// <summary>The mouth's end beyond the road's start (x, z).</summary>
        public Vector2 MouthStart => _outline[0];

        /// <summary>The mouth's end beyond the road's end (x, z).</summary>
        public Vector2 MouthEnd => _outline[_outline.Length - 1];

        public bool Contains(float x, float z)
        {
            var inside = false;
            for (int i = 0, j = _outline.Length - 1; i < _outline.Length; j = i++)
            {
                var a = _outline[i];
                var b = _outline[j];
                if (a.y > z == b.y > z) continue;
                if (x < a.x + (z - a.y) / (b.y - a.y) * (b.x - a.x)) inside = !inside;
            }
            return inside;
        }

        /// <summary>Distance from a point to the mouth, and the road height the mouth takes over at its nearest point.</summary>
        internal float MouthDistance(float x, float z, out float floor)
        {
            var along = MouthEnd - MouthStart;
            var offset = new Vector2(x, z) - MouthStart;
            var length = along.sqrMagnitude;
            var t = length < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(offset, along) / length);
            floor = Mathf.Lerp(_startFloor, _endFloor, t);
            return (offset - along * t).magnitude;
        }

        private static Vector2 Beyond(PathSample end, float distance)
        {
            var point = end.Position + Quaternion.Euler(0f, end.Yaw, 0f) * Vector3.forward * distance;
            return new Vector2(point.x, point.z);
        }
    }
}
