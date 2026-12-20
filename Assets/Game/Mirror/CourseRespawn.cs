using HaulHop.Course;
using HaulHop.Drive;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>The course: a vehicle that falls off, or is put back, goes to the furthest checkpoint it has reached.</summary>
    internal sealed class CourseRespawn : IRespawn
    {
        private readonly CourseProgress _progress;

        public CourseRespawn(CourseRoot course, CourseDriveConfig config)
        {
            var layout = CourseLayout.Compute(course.Config.Spec);
            _progress = new CourseProgress(new CourseCheckpoints(layout, config.FallDepth, config.SpawnLift), layout.Stations.Count);
        }

        /// <summary>The stations both vehicles have left behind.</summary>
        public int StationsCleared => _progress.StationsCleared;

        public void Resume(int station) => _progress.Restore(station);

        public void Watch(Seat seat, Vector3 position) => _progress.Track(Kind(seat), position);

        public bool Fallen(Seat seat, Vector3 position) => _progress.Fallen(position);

        public Pose? PutBackAt(Seat seat) => _progress.Spawn(Kind(seat));

        private static MarkerKind Kind(Seat seat) => seat == Seat.Buggy ? MarkerKind.CheckpointBuggy : MarkerKind.CheckpointTruck;
    }
}
