using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CourseLayoutTests
    {
        private const int Gate = 1;
        private const int Ravine = 3;

        private static CourseLayout Layout() => CourseLayout.Compute(CourseSpec.Horseshoe());

        [Test]
        public void EveryStationHasOneTruckAndOneBuggyCheckpointInItself()
        {
            var layout = Layout();
            foreach (var station in layout.Stations)
            {
                Assert.That(layout.Markers.Count(m => m.Kind == MarkerKind.CheckpointTruck && m.Station == station.Index), Is.EqualTo(1));
                Assert.That(layout.Markers.Count(m => m.Kind == MarkerKind.CheckpointBuggy && m.Station == station.Index), Is.EqualTo(1));
            }
        }

        [Test]
        public void TheCheckpointsFollowTheRoadInOrder()
        {
            var layout = Layout();
            var progress = layout.Markers.Where(m => m.Kind == MarkerKind.CheckpointTruck)
                .Select(m => Enumerable.Range(0, layout.Path.Count).OrderBy(i => (layout.Path[i].Position - m.Position).sqrMagnitude).First())
                .ToArray();
            Assert.That(progress, Is.Ordered.Ascending);
            Assert.That(progress.Distinct().Count(), Is.EqualTo(progress.Length));
        }

        [Test]
        public void LengtheningAStationMovesEverythingAfterItAsOne()
        {
            var spec = CourseSpec.Horseshoe();
            var before = CourseLayout.Compute(spec);
            var ravine = CourseTestHelper.Station<RavineSettings>(spec);
            CourseTestHelper.Set(ravine, "_length", ravine.Length + 10f);
            var after = CourseLayout.Compute(spec);

            var shift = after.Stations[4].Entry - before.Stations[4].Entry;
            Assert.That(shift.magnitude, Is.EqualTo(10f).Within(0.01f));
            Assert.That((after.Stations[5].Entry - before.Stations[5].Entry - shift).magnitude, Is.LessThan(0.01f));
            Assert.That(after.Stations[Ravine].Entry, Is.EqualTo(before.Stations[Ravine].Entry));
        }

        [Test]
        public void AConnectorTurnsTheNextStation()
        {
            var layout = Layout();
            Assert.That(layout.Stations[1].Yaw, Is.EqualTo(-15f).Within(0.01f));
            Assert.That(layout.Stations[2].Yaw, Is.EqualTo(30f).Within(0.01f));
        }

        [Test]
        public void AConnectorClimbsToTheNextStation()
        {
            var layout = Layout();
            Assert.That(layout.Stations[1].Entry.y, Is.EqualTo(3f).Within(0.01f));
            Assert.That(layout.Stations[2].Entry.y, Is.EqualTo(13f).Within(0.01f));
        }

        [Test]
        public void EveryPlateLeverAndCheckpointStandsOnAFloor()
        {
            var layout = Layout();
            var onFloor = layout.Markers.Where(m =>
                m.Kind == MarkerKind.PlateTruck || m.Kind == MarkerKind.PlateBuggy || m.Kind == MarkerKind.FinishTruck || m.Kind == MarkerKind.FinishBuggy || m.Kind == MarkerKind.Lever ||
                m.Kind == MarkerKind.CheckpointTruck || m.Kind == MarkerKind.CheckpointBuggy);
            foreach (var marker in onFloor)
            {
                var top = CourseTestHelper.FloorTop(layout, marker.Position);
                Assert.That(top, Is.Not.Null, $"{marker.Kind} in station {marker.Station} has no floor");
                Assert.That(marker.Position.y, Is.EqualTo(top.Value).Within(0.05f), $"{marker.Kind} in station {marker.Station}");
            }
        }

        [Test]
        public void ASlopesTopRunsFromItsStartToItsEnd()
        {
            var builder = new StationBuilder(0, Vector3.zero, 0f, 13f);
            builder.Slope(2f, 0f, 6f, 1f, -3f, 3f, 0.5f, CourseSurface.Wood);
            var slope = builder.Pieces[0];
            var half = slope.Size.z * 0.5f;
            Assert.That((slope.ToWorld(new Vector3(0f, slope.Size.y * 0.5f, -half)) - new Vector3(0f, 0f, 2f)).magnitude, Is.LessThan(0.001f));
            Assert.That((slope.ToWorld(new Vector3(0f, slope.Size.y * 0.5f, half)) - new Vector3(0f, 1f, 6f)).magnitude, Is.LessThan(0.001f));
        }

        [Test]
        public void TheGateWallLeavesTheGateAndTheTunnelOpen()
        {
            var layout = Layout();
            const float wall = 14f + 3f;
            bool Solid(float x, float y) => CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Gate, x, y, wall));
            Assert.That(Solid(0f, 3f), Is.False, "gate");
            Assert.That(Solid(9f, 1f), Is.False, "tunnel");
            Assert.That(Solid(0f, 8f), Is.True, "above the gate");
            Assert.That(Solid(9f, 3.5f), Is.True, "above the tunnel");
            Assert.That(Solid(-8f, 1f), Is.True, "beside the gate");
        }

        [Test]
        public void TheInvisibleWallsStandJustOffTheRoadWhateverItsWidth()
        {
            var layout = Layout();
            var path = layout.Path;
            var bounds = layout.Pieces.Where(p => p.Kind == PieceKind.Bound).ToArray();
            Assert.That(bounds.Length, Is.GreaterThan(path.Count / 4));
            foreach (var bound in bounds)
            {
                var center = new Vector2(bound.Center.x, bound.Center.z);
                float Apart(int i) => Vector2.Distance(new Vector2(path[i].Position.x, path[i].Position.z), center);
                var nearest = Enumerable.Range(0, path.Count).OrderBy(Apart).First();
                var around = Enumerable.Range(nearest - 4, 9).Where(i => i >= 0 && i < path.Count).Select(i => path[i].HalfWidth).ToArray();
                Assert.That(Apart(nearest), Is.InRange(around.Min() + 0.5f, around.Max() + 3f), $"beside sample {nearest}");
                Assert.That(bound.IsVisible, Is.False);
            }
        }

        [Test]
        public void TheSameSpecGivesTheSameLayout() => Assert.That(Layout().Hash, Is.EqualTo(Layout().Hash));

        [Test]
        public void ChangingASettingChangesTheHash()
        {
            var spec = CourseSpec.Horseshoe();
            var before = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_tunnelHeight", 2.8f);
            Assert.That(CourseLayout.Compute(spec).Hash, Is.Not.EqualTo(before));
        }

        [Test]
        public void ChangingTheSeedChangesTheHash()
        {
            var spec = CourseSpec.Horseshoe();
            var before = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(spec, "_seed", 8);
            Assert.That(CourseLayout.Compute(spec).Hash, Is.Not.EqualTo(before));
        }
    }
}
