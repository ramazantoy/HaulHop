using HaulHop.Course;
using UnityEngine;

namespace HaulHop.Drive
{
    /// <summary>
    /// How far each vehicle has come along the course: the furthest checkpoint it has reached, and from those how many stations
    /// both have left behind. Pure bookkeeping over <see cref="CourseCheckpoints"/>; a later save of the course writes these numbers.
    /// </summary>
    public sealed class CourseProgress
    {
        private readonly CourseCheckpoints _checkpoints;
        private readonly int _stations;
        private int _truck;
        private int _buggy;

        public CourseProgress(CourseCheckpoints checkpoints, int stations)
        {
            _checkpoints = checkpoints;
            _stations = stations;
        }

        /// <summary>The index of the furthest checkpoint this vehicle (named by its entry marker kind) has reached.</summary>
        public int Reached(MarkerKind vehicle) => vehicle == MarkerKind.CheckpointTruck ? _truck : _buggy;

        /// <summary>
        /// The stations both vehicles have left behind: those whose next station's entry both have passed. The last station has no
        /// next one, so it is never counted here.
        /// </summary>
        public int StationsCleared
        {
            get
            {
                var cleared = 0;
                for (var station = 0; station + 1 < _stations; station++)
                {
                    var next = station + 1;
                    if (_truck < _checkpoints.Entry(MarkerKind.CheckpointTruck, next)) break;
                    if (_buggy < _checkpoints.Entry(MarkerKind.CheckpointBuggy, next)) break;
                    cleared = next;
                }
                return cleared;
            }
        }

        /// <summary>Takes the vehicle's place in: it may have reached a further checkpoint. Never goes back.</summary>
        public void Track(MarkerKind vehicle, Vector3 position)
        {
            var reached = _checkpoints.Reached(vehicle, Reached(vehicle), position);
            if (vehicle == MarkerKind.CheckpointTruck) _truck = reached;
            else _buggy = reached;
        }

        /// <summary>
        /// Puts both vehicles at the entry of <paramref name="station"/>, for a run resumed from a save. Only moves forward, like
        /// <see cref="Track"/>; a station outside the course is clamped to it.
        /// </summary>
        public void Restore(int station)
        {
            station = Mathf.Clamp(station, 0, _stations - 1);
            _truck = Mathf.Max(_truck, _checkpoints.Entry(MarkerKind.CheckpointTruck, station));
            _buggy = Mathf.Max(_buggy, _checkpoints.Entry(MarkerKind.CheckpointBuggy, station));
        }

        /// <summary>True once the vehicle is far below the road: it goes back to <see cref="Spawn"/>.</summary>
        public bool Fallen(Vector3 position) => _checkpoints.Fallen(position);

        /// <summary>Where the vehicle goes back to: its furthest checkpoint.</summary>
        public Pose Spawn(MarkerKind vehicle) => _checkpoints.Spawn(vehicle, Reached(vehicle));
    }
}
