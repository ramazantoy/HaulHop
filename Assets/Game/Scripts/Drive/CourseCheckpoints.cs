using HaulHop.Course;
using UnityEngine;

namespace HaulHop.Drive
{
    /// <summary>
    /// Where on the course a vehicle goes back to: the checkpoint of the furthest station it has reached on the road, and
    /// whether it has fallen off. Pure computation from a <see cref="CourseLayout"/>.
    /// </summary>
    public sealed class CourseCheckpoints
    {
        private readonly CourseLayout _layout;
        private readonly float _fallDepth;
        private readonly float _spawnLift;

        public CourseCheckpoints(CourseLayout layout, float fallDepth, float spawnLift)
        {
            _layout = layout;
            _fallDepth = fallDepth;
            _spawnLift = spawnLift;
        }

        /// <summary>Where a vehicle is put down at a station: the checkpoint marker of this kind, facing along the station.</summary>
        public Pose Spawn(MarkerKind kind, int station)
        {
            foreach (var marker in _layout.Markers)
            {
                if (marker.Kind != kind || marker.Station != station) continue;
                return new Pose(marker.Position + Vector3.up * _spawnLift, Quaternion.Euler(0f, marker.Yaw, 0f));
            }
            throw new System.ArgumentException($"Station {station} has no {kind} marker.", nameof(station));
        }

        /// <summary>The furthest station reached, given the one reached before and where the vehicle is now. Never goes back.</summary>
        public int Reached(int reached, Vector3 position)
        {
            Nearest(position, out var sample, out var distance, out var floor);
            if (sample.Station <= reached) return reached;
            return distance <= sample.Reach && floor - position.y <= _fallDepth ? sample.Station : reached;
        }

        /// <summary>True once the vehicle is well below the road beside it.</summary>
        public bool Fallen(Vector3 position)
        {
            Nearest(position, out _, out _, out var floor);
            return floor - position.y > _fallDepth;
        }

        /// <summary>The nearest point of the road's middle line seen from above, with the sample it is closer to.</summary>
        private void Nearest(Vector3 position, out PathSample sample, out float distance, out float floor)
        {
            var path = _layout.Path;
            var best = float.MaxValue;
            sample = path[0];
            floor = sample.Position.y;
            for (var i = 0; i < path.Count - 1; i++)
            {
                var a = path[i].Position;
                var b = path[i + 1].Position;
                var along = new Vector2(b.x - a.x, b.z - a.z);
                var offset = new Vector2(position.x - a.x, position.z - a.z);
                var length = along.sqrMagnitude;
                var t = length < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(offset, along) / length);
                var squared = (offset - along * t).sqrMagnitude;
                if (squared >= best) continue;
                best = squared;
                sample = t < 0.5f ? path[i] : path[i + 1];
                floor = Mathf.Lerp(a.y, b.y, t);
            }
            distance = Mathf.Sqrt(best);
        }
    }
}
