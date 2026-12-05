using System.Collections.Generic;
using HaulHop.Course;
using UnityEngine;

namespace HaulHop.Drive
{
    /// <summary>
    /// Where on the course a vehicle goes back to: the furthest checkpoint it has reached on the road, and whether it has
    /// fallen off. Each vehicle kind has its own checkpoints in order along the course: one at the entry of every station and
    /// some partway through. Pure computation from a <see cref="CourseLayout"/>.
    /// </summary>
    public sealed class CourseCheckpoints
    {
        /// <summary>A vehicle this far under a checkpoint partway through a station is on another level and passes it by (m).</summary>
        private const float LevelSlack = 1.5f;

        private readonly CourseLayout _layout;
        private readonly float _fallDepth;
        private readonly float _spawnLift;
        private readonly Checkpoint[] _truck;
        private readonly Checkpoint[] _buggy;

        public CourseCheckpoints(CourseLayout layout, float fallDepth, float spawnLift)
        {
            _layout = layout;
            _fallDepth = fallDepth;
            _spawnLift = spawnLift;
            _truck = Gather(layout, MarkerKind.CheckpointTruck, MarkerKind.MidpointTruck);
            _buggy = Gather(layout, MarkerKind.CheckpointBuggy, MarkerKind.MidpointBuggy);
        }

        /// <summary>The index of a station's entry checkpoint among those of this vehicle (named by its entry marker kind).</summary>
        public int Entry(MarkerKind vehicle, int station)
        {
            var list = For(vehicle);
            for (var i = 0; i < list.Length; i++)
            {
                if (list[i].Station == station && !list[i].Midway) return i;
            }
            throw new System.ArgumentException($"Station {station} has no {vehicle} marker.", nameof(station));
        }

        /// <summary>Where a vehicle is put down at one of its checkpoints, facing along the station; 0 is the start.</summary>
        public Pose Spawn(MarkerKind vehicle, int index)
        {
            var marker = For(vehicle)[index].Marker;
            return new Pose(marker.Position + Vector3.up * _spawnLift, Quaternion.Euler(0f, marker.Yaw, 0f));
        }

        /// <summary>The furthest checkpoint reached, given the one reached before and where the vehicle is now. Never goes back.</summary>
        public int Reached(MarkerKind vehicle, int reached, Vector3 position)
        {
            var list = For(vehicle);
            Nearest(position, out var sample, out var distance, out var floor);
            var onRoad = distance <= sample.Reach;
            for (var i = list.Length - 1; i > reached; i--)
            {
                var checkpoint = list[i];
                if (checkpoint.Midway)
                {
                    if (Passed(checkpoint, position)) return i;
                }
                else if (sample.Station == checkpoint.Station && onRoad && floor - position.y <= _fallDepth)
                {
                    return i;
                }
            }
            return reached;
        }

        /// <summary>True once the vehicle is well below the road beside it.</summary>
        public bool Fallen(Vector3 position)
        {
            Nearest(position, out _, out _, out var floor);
            return floor - position.y > _fallDepth;
        }

        /// <summary>Inside the station, as far along it as the checkpoint or further, and on its level or above.</summary>
        private bool Passed(Checkpoint checkpoint, Vector3 position)
        {
            var frame = _layout.Stations[checkpoint.Station];
            var inverse = Quaternion.Inverse(Quaternion.Euler(0f, frame.Yaw, 0f));
            var local = inverse * (position - frame.Entry);
            var mark = inverse * (checkpoint.Marker.Position - frame.Entry);
            return local.z >= mark.z && local.z <= frame.Length && Mathf.Abs(local.x) <= checkpoint.HalfWidth
                   && local.y >= mark.y - LevelSlack;
        }

        private Checkpoint[] For(MarkerKind vehicle) => vehicle == MarkerKind.CheckpointTruck ? _truck : _buggy;

        private static Checkpoint[] Gather(CourseLayout layout, MarkerKind entry, MarkerKind midway)
        {
            var found = new List<Checkpoint>();
            foreach (var marker in layout.Markers)
            {
                if (marker.Kind != entry && marker.Kind != midway) continue;
                var frame = layout.Stations[marker.Station];
                var along = Vector3.Dot(marker.Position - frame.Entry, Quaternion.Euler(0f, frame.Yaw, 0f) * Vector3.forward);
                found.Add(new Checkpoint(marker, marker.Kind == midway, along, HalfWidth(layout, marker.Station)));
            }
            found.Sort((a, b) => a.Station != b.Station ? a.Station.CompareTo(b.Station) : a.Along.CompareTo(b.Along));
            return found.ToArray();
        }

        private static float HalfWidth(CourseLayout layout, int station)
        {
            foreach (var sample in layout.Path)
            {
                if (sample.Station == station) return sample.HalfWidth;
            }
            return 0f;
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

        private readonly struct Checkpoint
        {
            internal Checkpoint(CourseMarkerData marker, bool midway, float along, float halfWidth)
            {
                Marker = marker;
                Midway = midway;
                Along = along;
                HalfWidth = halfWidth;
            }

            internal CourseMarkerData Marker { get; }
            internal bool Midway { get; }
            internal float Along { get; }
            internal float HalfWidth { get; }
            internal int Station => Marker.Station;
        }
    }
}
