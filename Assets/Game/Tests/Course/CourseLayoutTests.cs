using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class CourseLayoutTests
    {
        private static readonly StationKind[] DefaultOrder =
        {
            StationKind.Bumps, StationKind.GateTunnel, StationKind.CliffLift, StationKind.Chasm, StationKind.CrateStep,
            StationKind.WeightGate, StationKind.Catapult, StationKind.RiverCrossing, StationKind.Finish,
        };

        [Test]
        public void TheDefaultCourseHasNineStationsInOrder() =>
            Assert.That(CourseLayout.Compute(CourseSpec.Default()).Stations.Select(s => s.Kind), Is.EqualTo(DefaultOrder));

        [Test]
        public void EveryStationHasOneTruckAndOneBuggyCheckpointInItself()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            foreach (var station in layout.Stations)
            {
                Assert.That(layout.Markers.Count(m => m.Kind == MarkerKind.CheckpointTruck && m.Station == station.Index), Is.EqualTo(1));
                Assert.That(layout.Markers.Count(m => m.Kind == MarkerKind.CheckpointBuggy && m.Station == station.Index), Is.EqualTo(1));
            }
        }

        [Test]
        public void TheCheckpointsFollowTheRoadInOrder()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            var progress = layout.Markers.Where(m => m.Kind == MarkerKind.CheckpointTruck)
                .Select(m => Enumerable.Range(0, layout.Path.Count).OrderBy(i => (layout.Path[i].Position - m.Position).sqrMagnitude).First())
                .ToArray();
            Assert.That(progress, Is.Ordered.Ascending);
            Assert.That(progress.Distinct().Count(), Is.EqualTo(progress.Length));
        }

        [Test]
        public void LengtheningAStationMovesEverythingAfterItAsOne()
        {
            var spec = CourseSpec.Default();
            var before = CourseLayout.Compute(spec);
            var chasm = CourseTestHelper.Station<ChasmSettings>(spec);
            CourseTestHelper.Set(chasm, "_length", chasm.Length + 10f);
            var after = CourseLayout.Compute(spec);

            var shift = after.Stations[4].Entry - before.Stations[4].Entry;
            Assert.That(shift.magnitude, Is.EqualTo(10f).Within(0.01f));
            Assert.That((after.Stations[8].Entry - before.Stations[8].Entry - shift).magnitude, Is.LessThan(0.01f));
            Assert.That(after.Stations[3].Entry, Is.EqualTo(before.Stations[3].Entry));
        }

        [Test]
        public void AConnectorTurnsTheNextStation()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            Assert.That(layout.Stations[1].Yaw, Is.EqualTo(30f).Within(0.01f));
            Assert.That(layout.Stations[2].Yaw, Is.EqualTo(-10f).Within(0.01f));
        }

        [Test]
        public void AConnectorClimbsToTheNextStation()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            Assert.That(layout.Stations[1].Entry.y, Is.EqualTo(2f).Within(0.01f));
            Assert.That(layout.Stations[2].Entry.y, Is.EqualTo(2f).Within(0.01f));
        }

        [Test]
        public void EveryPlateLeverAndCheckpointStandsOnAFloor()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            var onFloor = layout.Markers.Where(m =>
                m.Kind == MarkerKind.PlateTruck || m.Kind == MarkerKind.PlateBuggy || m.Kind == MarkerKind.Lever ||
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
        public void TheMineWallLeavesTheGateAndTheTunnelOpen()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            var wall = 14f + 1f;
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, 1, 0f, 3f, wall)), Is.False, "gate");
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, 1, 9f, 1f, wall)), Is.False, "tunnel");
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, 1, 0f, 8f, wall)), Is.True, "above the gate");
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, 1, 9f, 3.5f, wall)), Is.True, "above the tunnel");
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, 1, -8f, 1f, wall)), Is.True, "beside the gate");
        }

        [Test]
        public void TheChasmHasNoFloorBetweenItsEdges()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 3, 0f, 20f, 29f)), Is.Not.Null, "before");
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 3, 0f, 20f, 34f)), Is.Null, "over the chasm");
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 3, 0f, 20f, 39f)), Is.Not.Null, "after");
            Assert.That(layout.Cuts.Count(c => c.Station == 3), Is.EqualTo(1));
        }

        [Test]
        public void TheCliffRaisesTheFloorBehindIt()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 2, 0f, 20f, 10f)), Is.EqualTo(layout.Stations[2].Entry.y).Within(0.01f));
            Assert.That(CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, 2, 0f, 20f, 40f)), Is.EqualTo(layout.Stations[2].Entry.y + 5f).Within(0.01f));
            Assert.That(layout.Stations[3].Entry.y - layout.Stations[2].Entry.y, Is.EqualTo(8f).Within(0.01f));
        }

        [Test]
        public void TheBoundsRunAlongBothRoadEdges()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            var bounds = layout.Pieces.Where(p => p.Kind == PieceKind.Bound).ToArray();
            Assert.That(bounds.Length, Is.GreaterThan(layout.Path.Count / 4));
            foreach (var bound in bounds)
            {
                var nearest = layout.Path.Min(s => Vector2.Distance(new Vector2(s.Position.x, s.Position.z), new Vector2(bound.Center.x, bound.Center.z)));
                Assert.That(nearest, Is.InRange(CourseTestHelper.HalfWidth + 0.5f, CourseTestHelper.HalfWidth + 3f));
                Assert.That(bound.IsVisible, Is.False);
            }
        }

        [Test]
        public void TheSameSpecGivesTheSameLayout() =>
            Assert.That(CourseLayout.Compute(CourseSpec.Default()).Hash, Is.EqualTo(CourseLayout.Compute(CourseSpec.Default()).Hash));

        [Test]
        public void ChangingASettingChangesTheHash()
        {
            var spec = CourseSpec.Default();
            var before = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_tunnelHeight", 2.8f);
            Assert.That(CourseLayout.Compute(spec).Hash, Is.Not.EqualTo(before));
        }

        [Test]
        public void ChangingTheSeedChangesTheHash()
        {
            var spec = CourseSpec.Default();
            var before = CourseLayout.Compute(spec).Hash;
            CourseTestHelper.Set(spec, "_seed", 8);
            Assert.That(CourseLayout.Compute(spec).Hash, Is.Not.EqualTo(before));
        }

        [Test]
        public void EveryCutWithWaterHasAWaterPieceWithoutACollider()
        {
            var layout = CourseLayout.Compute(CourseSpec.Default());
            var water = layout.Pieces.Where(p => p.Kind == PieceKind.Water).ToArray();
            Assert.That(water.Length, Is.EqualTo(layout.Cuts.Count(c => c.WaterDepth > 0f)));
            foreach (var piece in water) Assert.That(piece.HasCollider, Is.False);
        }
    }
}
