using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class MineShapeTests
    {
        private const int Station = 5;
        private const float LedgeMiddle = -23.5f;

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

        private static bool Inside(CourseLayout layout, PieceKind kind, float x, float y, float z)
        {
            var point = CourseTestHelper.World(layout, Station, x, y, z);
            return layout.Pieces.Any(p => p.Station == Station && p.Kind == kind && CourseTestHelper.Contains(p, point));
        }

        [Test]
        public void TheLedgeHasTwoGapsAndLeadsOntoTheCliff()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, LedgeMiddle, 30f), Is.EqualTo(5f).Within(0.01f), "before the jump");
            Assert.That(Top(layout, LedgeMiddle, 49f), Is.EqualTo(0f).Within(0.01f), "the jumped gap");
            Assert.That(Top(layout, LedgeMiddle, 64f), Is.EqualTo(5f).Within(0.01f), "the plate's stretch");
            Assert.That(Top(layout, LedgeMiddle, 78f), Is.EqualTo(0f).Within(0.01f), "the plank gap");
            Assert.That(Top(layout, LedgeMiddle, 86f), Is.EqualTo(5f).Within(0.01f), "on top");
            Assert.That(Top(layout, 0f, 81.9f), Is.EqualTo(0f).Within(0.01f), "the road under the cliff");
            Assert.That(Top(layout, 0f, 82.1f), Is.EqualTo(5f).Within(0.01f), "the cliff");
        }

        [Test]
        public void SolvedTheGateIsOpenAndTheRampsAndThePlankAreInPlace()
        {
            var layout = CourseLayout.Compute(Spec());
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 3f, 14f), Is.False, "the gate");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 2.4f, 12f), Is.True, "the buggy's ramp");
            Assert.That(Inside(layout, PieceKind.Slope, 0f, 2.4f, 48.5f), Is.True, "the truck's ramp");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 4.9f, 78f), Is.True, "the plank");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 4.9f, 49f), Is.False, "the jump stays a jump");
        }

        [Test]
        public void UnsolvedTheGateIsShutAndOnlyTheLipRemains()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 3f, 14f), Is.True);
            Assert.That(layout.Pieces.Count(p => p.Station == Station && p.Kind == PieceKind.Slope), Is.EqualTo(1));
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 5.9f, 43.8f), Is.True, "the lip, high at the gap");
        }

        [Test]
        public void TheCourseEndsOnTwoPlatesBeforeAWall()
        {
            var layout = CourseLayout.Compute(Spec());
            var floor = layout.Stations[Station].Entry.y;
            var finish = layout.Markers.Where(m => m.Station == Station && (m.Kind == MarkerKind.FinishTruck || m.Kind == MarkerKind.FinishBuggy))
                .Where(m => UnityEngine.Vector3.Distance(m.Position, CourseTestHelper.World(layout, Station, 0f, 5f, 92f)) < 17f).ToArray();
            Assert.That(finish.Select(m => m.Kind), Is.EquivalentTo(new[] { MarkerKind.FinishTruck, MarkerKind.FinishBuggy }));
            Assert.That(finish.All(m => UnityEngine.Mathf.Abs(m.Position.y - floor - 5f) < 0.01f), Is.True);
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 12f, 99f), Is.True);
        }

        [Test]
        public void BothVehiclesHaveCheckpointsAlongTheWay()
        {
            var markers = CourseLayout.Compute(Spec()).Markers;
            Assert.That(markers.Count(m => m.Station == Station && m.Kind == MarkerKind.MidpointTruck), Is.EqualTo(2));
            Assert.That(markers.Count(m => m.Station == Station && m.Kind == MarkerKind.MidpointBuggy), Is.EqualTo(3));
        }

        [TestCase("_ledgeWidth", 6f, CourseIssueKind.LedgeTooNarrow)]
        [TestCase("_ledgeWidth", 25f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_gateWidth", 4f, CourseIssueKind.GateTooSmallForTruck)]
        [TestCase("_elevatorLength", 5f, CourseIssueKind.ElevatorTooSmall)]
        [TestCase("_jumpGap", 19f, CourseIssueKind.GapTooWide)]
        [TestCase("_plankZ", 72.5f, CourseIssueKind.GapTooWide)]
        [TestCase("_plankZ", 72f, CourseIssueKind.LandingTooShort)]
        [TestCase("_lipAngle", 28f, CourseIssueKind.RampTooSteep)]
        [TestCase("_gateZ", 40f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_lipLength", 24f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_finishZ", 84f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_gateZ", 20f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_buggyRampZ", 6f, CourseIssueKind.RampTooSteep)]
        [TestCase("_cliffHeight", 9f, CourseIssueKind.RampTooSteep)]
        [TestCase("_plateRadius", 1f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_truckPlateRadius", 2f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_buggyPlateX", -3f, CourseIssueKind.PlatesOverlap)]
        public void AWrongNumberIsFlagged(string field, float value, CourseIssueKind expected)
        {
            var spec = Spec();
            CourseTestHelper.Set(CourseTestHelper.Station<MineSettings>(spec), field, value);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind), Has.Member(expected));
        }
    }
}
