using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class MineShapeTests
    {
        private const int Station = 5;
        private const float LedgeMiddle = -23.5f;

        private static CourseSpec Spec(bool solved = true, bool working = true)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            CourseTestHelper.Set(CourseTestHelper.Station<MineSettings>(spec), "_working", working);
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

        private static bool Wood(CourseLayout layout, float x, float y, float z)
        {
            var point = CourseTestHelper.World(layout, Station, x, y, z);
            return layout.Pieces.Any(p => p.Station == Station && p.Surface == CourseSurface.Wood && CourseTestHelper.Contains(p, point));
        }

        [Test]
        public void TheLedgeHasOneGapAndClimbsToTheCliff()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, LedgeMiddle, 30f), Is.EqualTo(3f).Within(0.01f), "before the jump: the crane's height");
            Assert.That(Top(layout, LedgeMiddle, 49f), Is.EqualTo(0f).Within(0.01f), "the jumped gap");
            Assert.That(Top(layout, LedgeMiddle, 64f), Is.EqualTo(3f).Within(0.01f), "the plate's stretch");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 3.9f, 76f), Is.True, "the climb");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 5.5f, 76f), Is.False, "the climb stops short of the cliff's height");
            Assert.That(Top(layout, LedgeMiddle, 86f), Is.EqualTo(5f).Within(0.01f), "on top");
            Assert.That(Top(layout, 0f, 81.9f), Is.EqualTo(0f).Within(0.01f), "the road under the cliff");
            Assert.That(Top(layout, 0f, 82.1f), Is.EqualTo(5f).Within(0.01f), "the cliff");
        }

        [Test]
        public void TheTrenchCutsTheRoadButTheLedgeStaysSolidOverIt()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, 0f, 33f), Is.EqualTo(0f).Within(0.01f), "before");
            Assert.That(Top(layout, 0f, 38f), Is.Null, "the trench");
            Assert.That(Top(layout, 8f, 38f), Is.Null, "where the planks go");
            Assert.That(Top(layout, 20f, 38f), Is.Null, "right across the road");
            Assert.That(Top(layout, 0f, 43f), Is.EqualTo(0f).Within(0.01f), "past it");
            Assert.That(Top(layout, LedgeMiddle, 38f), Is.EqualTo(3f).Within(0.01f), "the ledge over it");
            Assert.That(Inside(layout, PieceKind.Block, LedgeMiddle, -8f, 38f), Is.True, "rock down to the bottom of the cut");
            Assert.That(layout.Cuts.Count(c => c.Station == Station), Is.EqualTo(1));
        }

        [Test]
        public void WorkingTheGateAndTheElevatorAreMechanismsAndNothingStandsIn()
        {
            var layout = CourseLayout.Compute(Spec());
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 3f, 14f), Is.False, "the gate is a leaf at its marker, not a wall");
            Assert.That(Inside(layout, PieceKind.Slope, 0f, 2.4f, 48.5f), Is.False, "no ramp for the truck");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 2f, 12f), Is.False, "no ramp for the buggy");
            Assert.That(Wood(layout, 7f, -0.1f, 38f), Is.False, "no plank over the trench");

            var markers = layout.Markers.Where(m => m.Station == Station).ToList();
            var gate = markers.Single(m => m.Kind == MarkerKind.Gate);
            var plate = markers.Single(m => m.Kind == MarkerKind.PlateBuggy);
            var elevator = markers.Single(m => m.Kind == MarkerKind.Elevator);
            var lever = markers.Single(m => m.Kind == MarkerKind.Lever);
            Assert.That(gate.Link, Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(plate.Link, Is.EqualTo(gate.Link), "the plate opens the gate");
            Assert.That(elevator.Link, Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(lever.Link, Is.EqualTo(elevator.Link), "the lever works the elevator");
            Assert.That(elevator.Link, Is.Not.EqualTo(gate.Link));
            Assert.That(markers.Where(m => m.Kind == MarkerKind.FinishTruck || m.Kind == MarkerKind.FinishBuggy).All(m => m.Link == CourseMarkerData.NoLink), Is.True);
            Assert.That(CourseTestHelper.Validate(Spec()).Where(i => i.Station == Station), Is.Empty);
        }

        [Test]
        public void WorkingThePlanksWaitInAStackAndTheSeatsLieWhereTheStandInPlanksWere()
        {
            var layout = CourseLayout.Compute(Spec());
            var markers = layout.Markers.Where(m => m.Station == Station).ToList();
            var planks = markers.Where(m => m.Kind == MarkerKind.Plank).ToList();
            Assert.That(planks.Count, Is.EqualTo(2));
            Assert.That(planks[1].Position.y - planks[0].Position.y, Is.EqualTo(0.36f).Within(1e-4f), "bottom first");
            Assert.That(Vector3.Distance(planks[0].Position, CourseTestHelper.World(layout, Station, 19f, 0f, 26f)), Is.LessThan(0.01f));

            var seats = markers.Where(m => m.Kind == MarkerKind.PlankSeat).ToList();
            Assert.That(seats.Count, Is.EqualTo(2));
            Assert.That(seats.All(s => s.Link != CourseMarkerData.NoLink), Is.True);
            Assert.That(Vector3.Distance(seats[0].Position, CourseTestHelper.World(layout, Station, 6.85f, -0.34f, 38f)), Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(seats[1].Position, CourseTestHelper.World(layout, Station, 9.15f, -0.34f, 38f)), Is.LessThan(0.01f));
        }

        [Test]
        public void NotWorkingTheStationKeepsItsPlanksButHasNoSeatsAndNoLinks()
        {
            var layout = CourseLayout.Compute(Spec(working: false));
            var markers = layout.Markers.Where(m => m.Station == Station).ToList();
            Assert.That(markers.Count(m => m.Kind == MarkerKind.Plank), Is.EqualTo(2), "the scene's cargo does not change with the flag");
            Assert.That(markers.Count(m => m.Kind == MarkerKind.PlankSeat), Is.Zero);
            Assert.That(markers.Where(m => m.Kind != MarkerKind.Plank).All(m => m.Link == CourseMarkerData.NoLink), Is.True);
        }

        [Test]
        public void SolvedNotWorkingTheGateIsOpenAndTheRampsAndThePlanksAreInPlace()
        {
            var layout = CourseLayout.Compute(Spec(working: false));
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 3f, 14f), Is.False, "the gate");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 2f, 12f), Is.True, "the buggy's ramp");
            Assert.That(Inside(layout, PieceKind.Slope, 0f, 2.4f, 48.5f), Is.True, "the truck's ramp");
            Assert.That(Wood(layout, 7f, -0.1f, 38f), Is.True, "the first plank");
            Assert.That(Wood(layout, 9f, -0.1f, 38f), Is.True, "the second plank");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 2.9f, 49f), Is.False, "the jump stays a jump");
        }

        [Test]
        public void UnsolvedNotWorkingTheGateIsShutAndOnlyTheLipAndTheClimbRemain()
        {
            var layout = CourseLayout.Compute(Spec(false, false));
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 3f, 14f), Is.True);
            Assert.That(layout.Pieces.Count(p => p.Station == Station && p.Kind == PieceKind.Slope), Is.EqualTo(2), "the lip and the climb");
            Assert.That(Inside(layout, PieceKind.Slope, LedgeMiddle, 4.1f, 43.8f), Is.True, "the lip, high at the gap");
            Assert.That(Wood(layout, 7f, -0.1f, 38f), Is.False);
        }

        [Test]
        public void TheLedgeStartsWhereTheGateWallEndsSoThatTheTruckCannotDriveRoundIt()
        {
            var layout = CourseLayout.Compute(Spec());
            var wallEnd = layout.Markers.Single(m => m.Station == Station && m.Kind == MarkerKind.Gate).Size.z + 13f;
            Assert.That(wallEnd, Is.EqualTo(15f));
            Assert.That(Top(layout, LedgeMiddle, 15.2f), Is.EqualTo(3f).Within(0.01f), "the ledge's face stands where the wall ends");
            Assert.That(Inside(layout, PieceKind.Block, LedgeMiddle, 1f, 16f), Is.True);
        }

        [Test]
        public void TheCourseEndsOnTwoPlatesBeforeAWall()
        {
            var layout = CourseLayout.Compute(Spec());
            var floor = layout.Stations[Station].Entry.y;
            var finish = layout.Markers.Where(m => m.Station == Station && (m.Kind == MarkerKind.FinishTruck || m.Kind == MarkerKind.FinishBuggy))
                .Where(m => Vector3.Distance(m.Position, CourseTestHelper.World(layout, Station, 0f, 5f, 92f)) < 17f).ToArray();
            Assert.That(finish.Select(m => m.Kind), Is.EquivalentTo(new[] { MarkerKind.FinishTruck, MarkerKind.FinishBuggy }));
            Assert.That(finish.All(m => Mathf.Abs(m.Position.y - floor - 5f) < 0.01f), Is.True);
            Assert.That(Inside(layout, PieceKind.Wall, 0f, 12f, 99f), Is.True);
        }

        [Test]
        public void BothVehiclesHaveCheckpointsAlongTheWayAndTheBuggysOnTheLedgeStandOnIt()
        {
            var layout = CourseLayout.Compute(Spec());
            var markers = layout.Markers;
            Assert.That(markers.Count(m => m.Station == Station && m.Kind == MarkerKind.MidpointTruck), Is.EqualTo(2));
            var buggy = markers.Where(m => m.Station == Station && m.Kind == MarkerKind.MidpointBuggy).ToList();
            Assert.That(buggy.Count, Is.EqualTo(3));
            var entry = layout.Stations[Station].Entry.y;
            Assert.That(buggy[0].Position.y - entry, Is.EqualTo(3f).Within(0.01f));
            Assert.That(buggy[1].Position.y - entry, Is.EqualTo(3f).Within(0.01f));
        }

        [Test]
        public void PlanksOfDifferentSizesAcrossTheCourseAreFlagged()
        {
            var spec = Spec();
            CourseTestHelper.Set(CourseTestHelper.Station<MineSettings>(spec), "_plankSize", new Vector3(2.3f, 0.4f, 11f));
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.Member(CourseIssueKind.PlanksDiffer));
        }

        [Test]
        public void ATrenchThePlanksDoNotBridgeIsFlagged()
        {
            var spec = Spec();
            CourseTestHelper.Set(CourseTestHelper.Station<MineSettings>(spec), "_plankSize", new Vector3(2.3f, 0.36f, 8f));
            CourseTestHelper.Set(CourseTestHelper.Station<RavineSettings>(spec), "_plankSize", new Vector3(2.3f, 0.36f, 8f));
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind), Has.Member(CourseIssueKind.GapTooWide));
        }

        [TestCase("_ledgeWidth", 6f, CourseIssueKind.LedgeTooNarrow)]
        [TestCase("_ledgeWidth", 25f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_gateWidth", 4f, CourseIssueKind.GateTooSmallForTruck)]
        [TestCase("_elevatorLength", 5f, CourseIssueKind.ElevatorTooSmall)]
        [TestCase("_jumpGap", 19f, CourseIssueKind.GapTooWide)]
        [TestCase("_jumpZ", 54f, CourseIssueKind.LandingTooShort)]
        [TestCase("_trenchWidth", 10f, CourseIssueKind.GapTooWide)]
        [TestCase("_lipAngle", 28f, CourseIssueKind.RampTooSteep)]
        [TestCase("_gateZ", 40f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_gateZ", 20f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_lipLength", 30f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_finishZ", 84f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_stackZ", 33f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_stackZ", 18f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_trenchZ", 40f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_ledgeRampZ", 60f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_buggyRampZ", 6f, CourseIssueKind.RampTooSteep)]
        [TestCase("_cliffHeight", 9f, CourseIssueKind.RampTooSteep)]
        [TestCase("_ledgeHeight", 2f, CourseIssueKind.LedgeJumpable)]
        [TestCase("_ledgeHeight", 4f, CourseIssueKind.LedgeOutOfCraneReach)]
        [TestCase("_stackX", 27f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_seatX", 26f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_seatX", -18f, CourseIssueKind.OpeningsOverlap)]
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
