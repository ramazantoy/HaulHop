using System.Linq;
using HaulHop.Course;
using HaulHop.Drive;
using HaulHop.Tests.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Drive
{
    public sealed class CourseCheckpointsTests
    {
        private const float FallDepth = 6f;
        private const float Lift = 1.2f;

        private static CourseLayout Layout() => CourseLayout.Compute(CourseSpec.Horseshoe());

        private static CourseCheckpoints Checkpoints(CourseLayout layout) => new CourseCheckpoints(layout, FallDepth, Lift);

        [Test]
        public void AVehicleIsPutDownAboveItsOwnCheckpointFacingAlongTheStation()
        {
            var layout = Layout();
            var marker = layout.Markers.Single(m => m.Kind == MarkerKind.CheckpointBuggy && m.Station == 3);
            var pose = Checkpoints(layout).Spawn(MarkerKind.CheckpointBuggy, 3);
            Assert.That(Vector3.Distance(pose.position, marker.Position + Vector3.up * Lift), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(pose.rotation, Quaternion.Euler(0f, layout.Stations[3].Yaw, 0f)), Is.LessThan(0.01f));
        }

        [Test]
        public void DrivingIntoAStationReachesIt()
        {
            var layout = Layout();
            var inside = CourseTestHelper.World(layout, 2, 0f, 1f, 8f);
            Assert.That(Checkpoints(layout).Reached(0, inside), Is.EqualTo(2));
        }

        [Test]
        public void DrivingBackDoesNotLoseAStation()
        {
            var layout = Layout();
            var inside = CourseTestHelper.World(layout, 1, 0f, 1f, 20f);
            Assert.That(Checkpoints(layout).Reached(3, inside), Is.EqualTo(3));
        }

        [Test]
        public void ThePassagesReachNothing()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var passage = layout.Path.SkipWhile(s => s.Station != 1).SkipWhile(s => s.Station == 1).First();
            Assert.That(checkpoints.Reached(1, passage.Position + Vector3.up), Is.EqualTo(1));
        }

        [Test]
        public void FallingBesideAStationDoesNotReachIt()
        {
            var layout = Layout();
            var below = CourseTestHelper.World(layout, 2, 20f, -10f, 8f);
            Assert.That(Checkpoints(layout).Reached(1, below), Is.EqualTo(1));
        }

        [Test]
        public void FlyingFarBesideAStationDoesNotReachIt()
        {
            var layout = Layout();
            var beside = CourseTestHelper.World(layout, 2, 40f, 1f, 25f);
            Assert.That(Checkpoints(layout).Reached(1, beside), Is.EqualTo(1));
        }

        [Test]
        public void AVehicleHasFallenOnceItIsWellBelowTheRoadBesideIt()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            Assert.That(checkpoints.Fallen(CourseTestHelper.World(layout, 1, 15f, -FallDepth + 0.5f, 20f)), Is.False);
            Assert.That(checkpoints.Fallen(CourseTestHelper.World(layout, 1, 15f, -FallDepth - 0.5f, 20f)), Is.True);
        }

        [Test]
        public void TheRampCountsAsRoadHeight()
        {
            var layout = Layout();
            var halfway = CourseTestHelper.World(layout, 2, 0f, 2.4f - FallDepth + 0.8f, 29f);
            Assert.That(Checkpoints(layout).Fallen(halfway), Is.False);
            Assert.That(Checkpoints(layout).Fallen(halfway + Vector3.down * 1.6f), Is.True);
        }
    }
}
