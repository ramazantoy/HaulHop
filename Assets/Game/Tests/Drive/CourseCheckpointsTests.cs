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
        private const MarkerKind Truck = MarkerKind.CheckpointTruck;
        private const MarkerKind Buggy = MarkerKind.CheckpointBuggy;

        private static CourseLayout Layout() => CourseLayout.Compute(CourseSpec.Horseshoe());

        private static CourseCheckpoints Checkpoints(CourseLayout layout) => new CourseCheckpoints(layout, FallDepth, Lift);

        /// <summary>The index the truck reaches at a point of a station's frame, coming from this station's entry.</summary>
        private static int FromEntry(MarkerKind vehicle, int station, float x, float y, float z)
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var entry = checkpoints.Entry(vehicle, station);
            return checkpoints.Reached(vehicle, entry, CourseTestHelper.World(layout, station, x, y, z)) - entry;
        }

        [Test]
        public void AVehicleIsPutDownAboveItsOwnCheckpointFacingAlongTheStation()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var marker = layout.Markers.Single(m => m.Kind == MarkerKind.CheckpointBuggy && m.Station == 3);
            var pose = checkpoints.Spawn(Buggy, checkpoints.Entry(Buggy, 3));
            Assert.That(Vector3.Distance(pose.position, marker.Position + Vector3.up * Lift), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(pose.rotation, Quaternion.Euler(0f, layout.Stations[3].Yaw, 0f)), Is.LessThan(0.01f));
        }

        [Test]
        public void TheFirstCheckpointIsTheStart()
        {
            var checkpoints = Checkpoints(Layout());
            Assert.That(checkpoints.Entry(Truck, 0), Is.EqualTo(0));
            Assert.That(checkpoints.Entry(Buggy, 0), Is.EqualTo(0));
        }

        [Test]
        public void DrivingIntoAStationReachesItsEntry()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var inside = CourseTestHelper.World(layout, 2, 0f, 1f, 8f);
            Assert.That(checkpoints.Reached(Truck, 0, inside), Is.EqualTo(checkpoints.Entry(Truck, 2)));
        }

        [Test]
        public void DrivingBackDoesNotLoseACheckpoint()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var reached = checkpoints.Entry(Truck, 3);
            var inside = CourseTestHelper.World(layout, 1, 0f, 1f, 30f);
            Assert.That(checkpoints.Reached(Truck, reached, inside), Is.EqualTo(reached));
        }

        [Test]
        public void ThePassagesReachNothing()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var passage = layout.Path.SkipWhile(s => s.Station != 3).SkipWhile(s => s.Station == 3).Skip(3).First();
            var reached = checkpoints.Entry(Truck, 3);
            Assert.That(checkpoints.Reached(Truck, reached, passage.Position + Vector3.up), Is.EqualTo(reached));
        }

        [Test]
        public void FallingBesideAStationDoesNotReachIt()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var below = CourseTestHelper.World(layout, 2, 20f, -10f, 8f);
            var reached = checkpoints.Entry(Truck, 1);
            Assert.That(checkpoints.Reached(Truck, reached, below), Is.EqualTo(reached));
        }

        [Test]
        public void FlyingFarBesideAStationDoesNotReachIt()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var beside = CourseTestHelper.World(layout, 2, 40f, 1f, 25f);
            var reached = checkpoints.Entry(Truck, 1);
            Assert.That(checkpoints.Reached(Truck, reached, beside), Is.EqualTo(reached));
        }

        [Test]
        public void PassingACheckpointPartwayThroughAStationReachesIt()
        {
            Assert.That(FromEntry(Truck, 2, 0f, 1f, 18f), Is.EqualTo(0), "short of the one behind the gate");
            Assert.That(FromEntry(Truck, 2, 0f, 1f, 22f), Is.EqualTo(1), "past the gate");
            Assert.That(FromEntry(Truck, 2, 0f, 6f, 54f), Is.EqualTo(2), "on top of the cliff");
        }

        [Test]
        public void TheBuggyBelowTheLedgePassesItsCheckpointBy()
        {
            Assert.That(FromEntry(Buggy, 2, -15f, 1f, 30f), Is.EqualTo(0), "on the road under it");
            Assert.That(FromEntry(Buggy, 2, -23f, 6f, 30f), Is.EqualTo(1), "up on the ledge");
        }

        [Test]
        public void BesideTheRoadACheckpointPartwayIsNotPassed() => Assert.That(FromEntry(Truck, 2, 35f, 1f, 22f), Is.EqualTo(0));

        [Test]
        public void ACheckpointPartwayPutsTheVehicleBackThere()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            var behindTheGate = checkpoints.Entry(Truck, 2) + 1;
            var marker = layout.Markers.First(m => m.Kind == MarkerKind.MidpointTruck && m.Station == 2);
            Assert.That(Vector3.Distance(checkpoints.Spawn(Truck, behindTheGate).position, marker.Position + Vector3.up * Lift), Is.LessThan(0.001f));
        }

        [Test]
        public void AVehicleHasFallenOnceItIsWellBelowTheRoadBesideIt()
        {
            var layout = Layout();
            var checkpoints = Checkpoints(layout);
            Assert.That(checkpoints.Fallen(CourseTestHelper.World(layout, 1, 15f, -FallDepth + 0.5f, 30f)), Is.False);
            Assert.That(checkpoints.Fallen(CourseTestHelper.World(layout, 1, 15f, -FallDepth - 0.5f, 30f)), Is.True);
        }

        [Test]
        public void TheRampCountsAsRoadHeight()
        {
            var layout = CourseLayout.Compute(CourseTestHelper.WithRampedSquare(4));
            var halfway = CourseTestHelper.World(layout, 4, 0f, 2.4f - FallDepth + 0.8f, 29f);
            Assert.That(Checkpoints(layout).Fallen(halfway), Is.False);
            Assert.That(Checkpoints(layout).Fallen(halfway + Vector3.down * 1.6f), Is.True);
        }
    }
}
