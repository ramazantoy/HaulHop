using System.Linq;
using HaulHop.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Course
{
    public sealed class HighLedgeShapeTests
    {
        private const int Station = 2;
        private const float HalfWidth = 27.5f;
        private const float LedgeMiddle = -23.5f;

        private static CourseSpec Spec(bool solved = true, bool working = true)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            CourseTestHelper.Set(Ledge(spec), "_working", working);
            return spec;
        }

        private static HighLedgeSettings Ledge(CourseSpec spec) => CourseTestHelper.Station<HighLedgeSettings>(spec);

        private static float? Top(CourseLayout layout, float x, float z, float from = 8f)
        {
            var top = CourseTestHelper.FloorTop(layout, CourseTestHelper.World(layout, Station, x, from, z));
            return top - layout.Stations[Station].Entry.y;
        }

        /// <summary>The height of a ramp's top surface at a point of the station, or null if no ramp lies there.</summary>
        private static float? Ramp(CourseLayout layout, float x, float z)
        {
            for (var y = 6f; y > -0.5f; y -= 0.02f)
            {
                var point = CourseTestHelper.World(layout, Station, x, y, z);
                if (layout.Pieces.Any(p => p.Station == Station && p.Kind == PieceKind.Slope && CourseTestHelper.Contains(p, point))) return y;
            }
            return null;
        }

        [Test]
        public void TheLedgeIsFlatWhereTheCraneSetsTheBuggyDownAndLevelWithTheCliffAbove()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Top(layout, LedgeMiddle, 30f), Is.EqualTo(3f).Within(0.01f), "the flat of the ledge");
            Assert.That(Top(layout, LedgeMiddle, 55f), Is.EqualTo(5f).Within(0.01f), "above the cliff");
            Assert.That(Top(layout, 0f, 30f), Is.EqualTo(0f).Within(0.01f), "the road beside the ledge");
        }

        [Test]
        public void TheLedgeClimbsToTheCliffInAGradeABuggyDrives()
        {
            var layout = CourseLayout.Compute(Spec(false));
            Assert.That(Ramp(layout, LedgeMiddle, 34.1f), Is.EqualTo(3f).Within(0.05f), "where it starts");
            Assert.That(Ramp(layout, LedgeMiddle, 41.5f), Is.EqualTo(4f).Within(0.05f), "half way");
            Assert.That(Ramp(layout, LedgeMiddle, 48.9f), Is.EqualTo(5f).Within(0.05f), "at the cliff");
        }

        [Test]
        public void TheLedgeReachesIntoTheCanyonWallSoNoSlotOpensBehindIt() =>
            Assert.That(Top(CourseLayout.Compute(Spec(false)), -HalfWidth - 2f, 30f), Is.EqualTo(3f).Within(0.01f));

        [Test]
        public void TheRoadStepsUpAtTheCliffAndTheNextPassageStartsUpThere()
        {
            var spec = Spec();
            var layout = CourseLayout.Compute(spec);
            var rise = layout.Rises.Single(r => r.Station == Station);
            Assert.That(rise.Delta, Is.EqualTo(5f));
            Assert.That(rise.Climbers, Is.EqualTo(Climbers.None));
            var last = layout.Path.Last(s => s.Station == Station);
            Assert.That(last.Position.y - layout.Stations[Station].Entry.y, Is.EqualTo(5f).Within(0.01f));
            var passage = layout.Path.SkipWhile(s => s.Station != Station).SkipWhile(s => s.Station == Station).First();
            Assert.That(passage.Position.y, Is.EqualTo(last.Position.y).Within(0.1f), "the passage leaves from up there");
        }

        [Test]
        public void NoTerrainTeethStandOutOfTheCliffFace()
        {
            var layout = CourseLayout.Compute(Spec());
            var field = new CanyonHeightField(layout);
            // The heightmap's triangles reach under two metres: ground that high so close behind the face shows in front of it.
            foreach (var x in new[] { -12f, 0f, 12f, 20f })
            {
                foreach (var z in new[] { 49.05f, 50f, 50.9f })
                {
                    var point = CourseTestHelper.World(layout, Station, x, 0f, z);
                    Assert.That(field.Height(point.x, point.z), Is.LessThan(point.y), $"x {x} z {z}");
                }
            }
        }

        [Test]
        public void TheGateWallStandsBesideTheLedgeAndLeavesItFree()
        {
            var layout = CourseLayout.Compute(Spec());
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, 15f, 3f, 14f)), Is.True);
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, -15f, 3f, 14f)), Is.True);
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, LedgeMiddle, 6f, 14f)), Is.False);
        }

        [Test]
        public void AWorkingGateIsALeafMadeAtItsMarkerSoTheWallHasAGapAndTheBuggyHasNoRamp()
        {
            foreach (var solved in new[] { true, false })
            {
                var layout = CourseLayout.Compute(Spec(solved));
                Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, 0f, 3f, 14f)), Is.False, $"solved {solved}");
                Assert.That(Ramp(layout, LedgeMiddle, 14f), Is.Null, $"the buggy's ramp, solved {solved}");
            }
        }

        [Test]
        public void ThePlateAndTheGateItWorksShareALink()
        {
            var layout = CourseLayout.Compute(Spec());
            var gate = layout.Markers.Single(m => m.Kind == MarkerKind.Gate && m.Station == Station);
            var plate = layout.Markers.Single(m => m.Kind == MarkerKind.PlateBuggy && m.Station == Station);
            Assert.That(gate.Link, Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(plate.Link, Is.EqualTo(gate.Link));
        }

        [Test]
        public void WorkingTheTruckHasNoRampBecauseTheElevatorCarriesIt()
        {
            var layout = CourseLayout.Compute(Spec());
            Assert.That(Ramp(layout, 0f, 15.1f), Is.Null);
            Assert.That(Ramp(layout, 0f, 48.9f), Is.Null);
        }

        [Test]
        public void TheLeverOnTopAndTheElevatorAtTheCliffsFootShareALinkOfTheirOwn()
        {
            var layout = CourseLayout.Compute(Spec());
            var lever = layout.Markers.Single(m => m.Kind == MarkerKind.Lever && m.Station == Station);
            var elevator = layout.Markers.Single(m => m.Kind == MarkerKind.Elevator && m.Station == Station);
            var plate = layout.Markers.Single(m => m.Kind == MarkerKind.PlateBuggy && m.Station == Station);
            Assert.That(elevator.Link, Is.Not.EqualTo(CourseMarkerData.NoLink));
            Assert.That(lever.Link, Is.EqualTo(elevator.Link));
            Assert.That(elevator.Link, Is.Not.EqualTo(plate.Link), "the plate works the gate, not the elevator");
            Assert.That(elevator.Size.y, Is.EqualTo(5f), "it lifts to the top of the cliff");
        }

        [Test]
        public void ANonWorkingGateHasNoLink()
        {
            var layout = CourseLayout.Compute(Spec(working: false));
            Assert.That(layout.Markers.Where(m => m.Station == Station).Select(m => m.Link), Is.All.EqualTo(CourseMarkerData.NoLink));
        }

        [Test]
        public void SolvedAndNotWorkingTheTruckHasARampWhereTheElevatorWillBe()
        {
            var layout = CourseLayout.Compute(Spec(working: false));
            Assert.That(Ramp(layout, 0f, 15.1f), Is.EqualTo(0f).Within(0.1f), "the truck's ramp at the gate");
            Assert.That(Ramp(layout, 0f, 48.9f), Is.EqualTo(5f).Within(0.1f), "the truck's ramp at the cliff");
        }

        [Test]
        public void WithoutTheCraneTheBuggyHasARampToTheLedge()
        {
            var layout = CourseLayout.Compute(Spec(working: false));
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, 0f, 3f, 14f)), Is.False, "the gate is open");
            Assert.That(Ramp(layout, LedgeMiddle, 4.1f), Is.EqualTo(0f).Within(0.1f), "the buggy's ramp at its foot");
            Assert.That(Ramp(layout, LedgeMiddle, 23.9f), Is.EqualTo(3f).Within(0.1f), "the buggy's ramp at the ledge");
        }

        [Test]
        public void UnsolvedAndNotWorkingTheGateIsShutAndOnlyTheLedgeClimbs()
        {
            var layout = CourseLayout.Compute(Spec(false, false));
            Assert.That(CourseTestHelper.Inside(layout, PieceKind.Wall, CourseTestHelper.World(layout, Station, 0f, 3f, 14f)), Is.True);
            Assert.That(layout.Pieces.Count(p => p.Station == Station && p.Kind == PieceKind.Slope), Is.EqualTo(1), "the climb of the ledge");
        }

        [Test]
        public void ThePlateLiesOnTheFlatOfTheLedgeAndTheLeverAtTheTop()
        {
            var layout = CourseLayout.Compute(Spec());
            var floor = layout.Stations[Station].Entry.y;
            foreach (var (kind, height) in new[] { (MarkerKind.PlateBuggy, 3f), (MarkerKind.Lever, 5f) })
            {
                var marker = layout.Markers.Single(m => m.Kind == kind && m.Station == Station);
                Assert.That(marker.Position.y - floor, Is.EqualTo(height).Within(0.01f), kind.ToString());
                var local = CourseTestHelper.World(layout, Station, LedgeMiddle, 0f, 0f);
                var forward = Quaternion.Euler(0f, layout.Stations[Station].Yaw, 0f) * Vector3.forward;
                var off = marker.Position - local;
                off -= forward * Vector3.Dot(off, forward);
                off.y = 0f;
                Assert.That(off.magnitude, Is.LessThan(0.01f), $"{kind} in the middle of the ledge");
            }
        }

        [TestCase("_ledgeWidth", 6f, CourseIssueKind.LedgeTooNarrow)]
        [TestCase("_plateRadius", 4.5f, CourseIssueKind.PlateOutsideRoad)]
        [TestCase("_plateRadius", 1f, CourseIssueKind.PlateTooSmall)]
        [TestCase("_plateZ", 48f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_gateZ", 20f, CourseIssueKind.RampTooSteep)]
        [TestCase("_buggyRampZ", 14f, CourseIssueKind.RampTooSteep)]
        [TestCase("_ledgeRampZ", 30f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_ledgeRampZ", 45f, CourseIssueKind.RampTooSteep)]
        [TestCase("_ledgeHeight", 4f, CourseIssueKind.LedgeOutOfCraneReach)]
        [TestCase("_ledgeHeight", 2f, CourseIssueKind.LedgeJumpable)]
        [TestCase("_ledgeHeight", 6f, CourseIssueKind.LedgeOutOfOrder)]
        [TestCase("_gateWidth", 4f, CourseIssueKind.GateTooSmallForTruck)]
        [TestCase("_elevatorLength", 5f, CourseIssueKind.ElevatorTooSmall)]
        [TestCase("_ledgeWidth", 25f, CourseIssueKind.ObjectOutsideRoad)]
        public void AWrongNumberIsFlagged(string field, float value, CourseIssueKind expected)
        {
            var spec = Spec();
            CourseTestHelper.Set(Ledge(spec), field, value);
            Assert.That(CourseTestHelper.Validate(spec).Where(i => i.Station == Station).Select(i => i.Kind), Has.Member(expected));
        }

        [Test]
        public void TheCranesReachDoesNotMatterToALedgeNothingSetsTheBuggyOn()
        {
            var spec = Spec(working: false);
            CourseTestHelper.Set(Ledge(spec), "_ledgeHeight", 4f);
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.None.EqualTo(CourseIssueKind.LedgeOutOfCraneReach));
        }

        [Test]
        public void TheStationIsAsWideAsTheTestsAssume() => Assert.That(Spec().Stations[Station].Profile.HalfWidth, Is.EqualTo(HalfWidth));
    }
}
