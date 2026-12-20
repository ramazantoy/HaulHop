using HaulHop.Course;
using HaulHop.Drive;
using HaulHop.Tests.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Drive
{
    public sealed class CourseProgressTests
    {
        private const MarkerKind Truck = MarkerKind.CheckpointTruck;
        private const MarkerKind Buggy = MarkerKind.CheckpointBuggy;

        private static CourseLayout _layout;
        private static CourseCheckpoints _checkpoints;
        private static CourseProgress _progress;

        [SetUp]
        public void Setup()
        {
            _layout = CourseLayout.Compute(CourseSpec.Horseshoe());
            _checkpoints = new CourseCheckpoints(_layout, 6f, 1.2f);
            _progress = new CourseProgress(_checkpoints, _layout.Stations.Count);
        }

        /// <summary>A point of a station as far along as its entry checkpoint, on the floor.</summary>
        private static Vector3 AtEntry(MarkerKind vehicle, int station) =>
            _checkpoints.Spawn(vehicle, _checkpoints.Entry(vehicle, station)).position;

        [Test]
        public void ItStartsAtTheStartWithNothingCleared()
        {
            Assert.That(_progress.Reached(Truck), Is.Zero);
            Assert.That(_progress.Reached(Buggy), Is.Zero);
            Assert.That(_progress.StationsCleared, Is.Zero);
        }

        [Test]
        public void ADrivingVehicleReachesTheNextEntry()
        {
            _progress.Track(Truck, AtEntry(Truck, 1));
            Assert.That(_progress.Reached(Truck), Is.EqualTo(_checkpoints.Entry(Truck, 1)));
            Assert.That(_progress.Reached(Buggy), Is.Zero, "the other vehicle is its own");
        }

        [Test]
        public void ItNeverGoesBack()
        {
            _progress.Track(Buggy, AtEntry(Buggy, 2));
            var reached = _progress.Reached(Buggy);
            _progress.Track(Buggy, AtEntry(Buggy, 1));
            Assert.That(_progress.Reached(Buggy), Is.EqualTo(reached));
        }

        [Test]
        public void AStationIsClearedOnlyWhenBothHaveLeftIt()
        {
            _progress.Track(Truck, AtEntry(Truck, 1));
            Assert.That(_progress.StationsCleared, Is.Zero, "the buggy has not come");

            _progress.Track(Buggy, AtEntry(Buggy, 1));
            Assert.That(_progress.StationsCleared, Is.EqualTo(1));
        }

        [Test]
        public void TheSlowerOneSetsTheCount()
        {
            _progress.Track(Truck, AtEntry(Truck, 3));
            _progress.Track(Buggy, AtEntry(Buggy, 2));
            Assert.That(_progress.StationsCleared, Is.EqualTo(2));
        }

        [Test]
        public void TheLastStationIsNeverCleared()
        {
            var last = _layout.Stations.Count - 1;
            _progress.Track(Truck, AtEntry(Truck, last));
            _progress.Track(Buggy, AtEntry(Buggy, last));
            Assert.That(_progress.StationsCleared, Is.EqualTo(last));
        }

        [Test]
        public void RestoringAStationPutsBothAtItsEntry()
        {
            _progress.Restore(3);
            Assert.That(_progress.Reached(Truck), Is.EqualTo(_checkpoints.Entry(Truck, 3)));
            Assert.That(_progress.Reached(Buggy), Is.EqualTo(_checkpoints.Entry(Buggy, 3)));
            Assert.That(_progress.StationsCleared, Is.EqualTo(3));
            var pose = _progress.Spawn(Buggy);
            Assert.That(Vector3.Distance(pose.position, AtEntry(Buggy, 3)), Is.LessThan(0.001f));
        }

        [Test]
        public void ARestoredRunNeverGoesBack()
        {
            _progress.Restore(3);
            _progress.Track(Truck, AtEntry(Truck, 1));
            Assert.That(_progress.Reached(Truck), Is.EqualTo(_checkpoints.Entry(Truck, 3)));
            _progress.Restore(1);
            Assert.That(_progress.StationsCleared, Is.EqualTo(3), "an earlier station does not pull it back");
        }

        [Test]
        public void ARestoredStationOutsideTheCourseIsClamped()
        {
            _progress.Restore(99);
            Assert.That(_progress.Reached(Truck), Is.EqualTo(_checkpoints.Entry(Truck, _layout.Stations.Count - 1)));
            _progress.Restore(-4);
            Assert.That(_progress.StationsCleared, Is.EqualTo(_layout.Stations.Count - 1));
        }

        [Test]
        public void AFallenVehicleGoesBackToItsFurthestCheckpoint()
        {
            var entry = AtEntry(Buggy, 2);
            _progress.Track(Buggy, entry);
            var pose = _progress.Spawn(Buggy);
            Assert.That(Vector3.Distance(pose.position, entry), Is.LessThan(0.001f));
            Assert.That(_progress.Fallen(entry + Vector3.down * 30f), Is.True);
            Assert.That(_progress.Fallen(entry), Is.False);
        }
    }
}
