using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class SeesawShapeTests
    {
        private const int Station = 4;

        private static CourseSpec Spec(bool solved = true)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            return spec;
        }

        private static float? Top(CourseLayout layout, float x, float z)
        {
            var top = CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, Station, x, 8f, z));
            return top - layout.Stations[Station].Entry.y;
        }

        private static bool Ramp(CourseLayout layout, float x, float y, float z)
        {
            var point = CourseTestHelper.World(layout, Station, x, y, z);
            return layout.Pieces.Any(p => p.Station == Station && p.Kind == PieceKind.Slope && CourseTestHelper.Contains(p, point));
        }

        [Test]
        public void TheRoadStepsUpAFaceNeitherVehicleDrivesUp()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, 0f, 35.9f), Is.EqualTo(0f).Within(0.01f));
            Assert.That(Top(layout, 0f, 36.1f), Is.EqualTo(5f).Within(0.01f));
            var rise = layout.Rises.Single(r => r.Station == Station);
            Assert.That(rise.Delta, Is.EqualTo(5f));
            Assert.That(rise.Climbers, Is.EqualTo(Climbers.None));
            var last = layout.Path.Last(s => s.Station == Station);
            Assert.That(last.Position.y - layout.Stations[Station].Entry.y, Is.EqualTo(5f).Within(0.01f));
        }

        [Test]
        public void SolvedARampLeadsUpOnEitherSide()
        {
            var solved = CourseLayout.Compute(Spec());
            Assert.That(Ramp(solved, -18f, 2.4f, 26f), Is.True, "the buggy's, halfway");
            Assert.That(Ramp(solved, 12f, 2.4f, 19f), Is.True, "the truck's, halfway");
            Assert.That(Ramp(solved, 12f, 0f, 2.2f), Is.True, "the truck's foot");
            Assert.That(CourseLayout.Compute(Spec(false)).Pieces.Any(p => p.Station == Station && p.Kind == PieceKind.Slope), Is.False);
        }

        [Test]
        public void TheTrucksRampLeavesTheEntryCheckpointsOnTheFloor()
        {
            var layout = CourseLayout.Compute(Spec());
            foreach (var kind in new[] { MarkerKind.CheckpointTruck, MarkerKind.CheckpointBuggy })
            {
                var marker = layout.Markers.Single(m => m.Kind == kind && m.Station == Station);
                var above = marker.Position + UnityEngine.Vector3.up * 0.2f;
                Assert.That(layout.Pieces.Any(p => p.Kind == PieceKind.Slope && CourseTestHelper.Contains(p, above)), Is.False, kind.ToString());
            }
        }

        [Test]
        public void TheLeverTheCratePlateAndTheLandingLieOnTop()
        {
            var layout = CourseLayout.Compute(Spec());
            var floor = layout.Stations[Station].Entry.y;
            foreach (var kind in new[] { MarkerKind.Lever, MarkerKind.PlateTruck })
            {
                var marker = layout.Markers.Single(m => m.Kind == kind && m.Station == Station);
                Assert.That(marker.Position.y - floor, Is.EqualTo(5f).Within(0.01f), kind.ToString());
            }
            var target = layout.Markers.Single(m => m.Kind == MarkerKind.LaunchTarget && m.Station == Station);
            Assert.That(target.Position.y - floor, Is.GreaterThan(5f));
        }

        [TestCase("_elevatorLength", 5f, CourseIssueKind.ElevatorTooSmall)]
        [TestCase("_truckX", 28f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_buggyX", -29f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_leverRadius", 1f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_leverX", -29f, CourseIssueKind.PlateOutsideRoad)]
        [TestCase("_plateRadius", 2f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_targetZ", 30f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_truckRampZ", 6f, CourseIssueKind.RampTooSteep)]
        [TestCase("_buggyRampZ", 20f, CourseIssueKind.RampTooSteep)]
        public void AWrongNumberIsFlagged(string field, float value, CourseIssueKind expected)
        {
            var spec = Spec();
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), field, value);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind), Has.Member(expected));
        }
    }
}
