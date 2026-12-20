using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class SeesawShapeTests
    {
        private const int Station = 4;

        private static CourseSpec Spec(bool solved = true, bool working = false)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), "_working", working);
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
            Assert.That(Ramp(solved, -16f, 2.4f, 26f), Is.True, "the buggy's, halfway");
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
        public void TheLeverAndTheLandingLieOnTop()
        {
            var layout = CourseLayout.Compute(Spec());
            var floor = layout.Stations[Station].Entry.y;
            var lever = layout.Markers.Single(m => m.Kind == MarkerKind.Lever && m.Station == Station);
            Assert.That(lever.Position.y - floor, Is.EqualTo(5f).Within(0.01f));
            var target = layout.Markers.Single(m => m.Kind == MarkerKind.LaunchTarget && m.Station == Station);
            Assert.That(target.Position.y - floor, Is.GreaterThan(5f));
            Assert.That(layout.Markers.Any(m => m.Kind == MarkerKind.PlateTruck && m.Station == Station), Is.False, "no crate plate");
        }

        [Test]
        public void WorkingTheSeesawTheLeverAndTheElevatorShareALinkAndNoRampStandsIn()
        {
            var layout = CourseLayout.Compute(Spec(working: true));
            Assert.That(layout.Pieces.Any(p => p.Station == Station && p.Kind == PieceKind.Slope), Is.False);
            int Link(MarkerKind kind) => layout.Markers.Single(m => m.Kind == kind && m.Station == Station).Link;
            Assert.That(Link(MarkerKind.Lever), Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(Link(MarkerKind.Elevator), Is.EqualTo(Link(MarkerKind.Lever)));
            Assert.That(Link(MarkerKind.Seesaw), Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(Link(MarkerKind.Crate), Is.Not.EqualTo(CourseMarkerData.NoLink));
        }

        [Test]
        public void NotWorkingTheSeesawNeedsNoMechanism()
        {
            var layout = CourseLayout.Compute(Spec());
            foreach (var kind in new[] { MarkerKind.Lever, MarkerKind.Elevator, MarkerKind.Seesaw, MarkerKind.Crate })
            {
                Assert.That(layout.Markers.Single(m => m.Kind == kind && m.Station == Station).Link, Is.EqualTo(CourseMarkerData.NoLink), kind.ToString());
            }
        }

        [Test]
        public void TheSeesawsMarkerHoldsItsLean()
        {
            var layout = CourseLayout.Compute(Spec(working: true));
            var board = layout.Markers.Single(m => m.Kind == MarkerKind.Seesaw && m.Station == Station);
            Assert.That(board.Radius, Is.EqualTo(15f));
            Assert.That(board.Size.z, Is.EqualTo(10f));
        }

        [Test]
        public void AWorkingSeesawsCrateStandsClearOfTheBoard()
        {
            var spec = Spec(working: true);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station), Is.Empty);
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), "_crateX", -16f);
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), "_crateZ", 20f);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind),
                Has.Member(CourseIssueKind.OpeningsOverlap));
        }

        [Test]
        public void AWorkingSeesawsHighEndMustBeWithinTheCranesReach()
        {
            var spec = Spec(working: true);
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), "_restAngle", 24f);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind),
                Has.Member(CourseIssueKind.LedgeOutOfCraneReach));
        }

        [TestCase("_elevatorLength", 5f, CourseIssueKind.ElevatorTooSmall)]
        [TestCase("_truckX", 28f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_buggyX", -29f, CourseIssueKind.ObjectOutsideRoad)]
        [TestCase("_leverRadius", 1f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_leverX", -29f, CourseIssueKind.PlateOutsideRoad)]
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
