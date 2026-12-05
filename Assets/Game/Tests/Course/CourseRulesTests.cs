using System.Collections.Generic;
using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class CourseRulesTests
    {
        /// <summary>The station behind the connector these tests tamper with: 85 m of road.</summary>
        private const int Ravine = 3;

        [Test]
        public void ATunnelTheTruckFitsThroughIsFlagged() => AssertFlagged<GateTunnelSettings>("_tunnelHeight", 3.5f, CourseIssueKind.TunnelFitsTruck);

        [Test]
        public void ATunnelTheBuggyDoesNotFitThroughIsFlagged() =>
            AssertFlagged<GateTunnelSettings>("_tunnelHeight", 1.8f, CourseIssueKind.TunnelTooSmallForBuggy);

        [Test]
        public void AGateNarrowerThanTheTruckIsFlagged() => AssertFlagged<GateTunnelSettings>("_gateWidth", 3.5f, CourseIssueKind.GateTooSmallForTruck);

        [Test]
        public void OverlappingOpeningsAreFlagged() => AssertFlagged<GateTunnelSettings>("_tunnelX", 5f, CourseIssueKind.OpeningsOverlap);

        [Test]
        public void AnElevatorTheTruckDoesNotFitOnIsFlagged() =>
            AssertFlagged<HighLedgeSettings>("_elevatorLength", 6f, CourseIssueKind.ElevatorTooSmall);

        [Test]
        public void APlateSmallerThanItsVehicleIsFlagged() => AssertFlagged<MineSettings>("_truckPlateRadius", 2f, CourseIssueKind.PlateTooSmall);

        [Test]
        public void APlateOutsideTheRoadIsFlagged() => AssertFlagged<MineSettings>("_buggyPlateX", -26f, CourseIssueKind.PlateOutsideRoad);

        [Test]
        public void PlatesThatOverlapAreFlagged() => AssertFlagged<MineSettings>("_buggyPlateX", -3f, CourseIssueKind.PlatesOverlap);

        [Test]
        public void ARavineWiderThanTheBuggyJumpsIsFlagged() => AssertFlagged<RavineSettings>("_gapWidth", 20f, CourseIssueKind.GapTooWide);

        [Test]
        public void ARampThatIsTooSteepIsFlagged() => AssertFlagged<RavineSettings>("_lipAngle", 28f, CourseIssueKind.RampTooSteep);

        [Test]
        public void AStationShorterThanItsContentsIsFlagged() => AssertFlagged<RavineSettings>("_length", 40f, CourseIssueKind.StationTooShort);

        [Test]
        public void AConnectorThatTurnsTooSharplyIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[Ravine].Connector, "_turnDegrees", 120f);
            AssertFlagged(spec, CourseIssueKind.ConnectorTooSharp);
        }

        [Test]
        public void AConnectorWhoseSteepestPartIsTooSteepIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            // 85 m climbing 10 m: 0.12 on average, 0.18 in the middle.
            CourseTestHelper.Set(spec.Stations[Ravine].Connector, "_climb", 10f);
            AssertFlagged(spec, CourseIssueKind.RoadTooSteep);
        }

        [Test]
        public void ADescentThatIsTooSteepIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[Ravine].Connector, "_climb", -10f);
            AssertFlagged(spec, CourseIssueKind.RoadTooSteep);
        }

        [Test]
        public void ASteepRoadIsReportedOnTheStationItLeadsInto()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[Ravine].Connector, "_climb", 10f);
            var steep = CourseTestHelper.Validate(spec).Where(i => i.Kind == CourseIssueKind.RoadTooSteep).ToArray();
            Assert.That(steep.Select(i => i.Station), Is.EqualTo(new[] { Ravine }));
        }

        [Test]
        public void AStepAVehicleDrivesUpAlthoughItShouldStopItIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            // Above the buggy's 0.41 m, within the truck's 0.54 m.
            CourseTestHelper.Set(CourseTestHelper.Station<HighLedgeSettings>(spec), "_cliffHeight", 0.5f);
            var steps = CourseTestHelper.Validate(spec).Where(i => i.Kind == CourseIssueKind.StepMismatch).ToArray();
            Assert.That(steps.Length, Is.EqualTo(1));
            Assert.That(steps[0].Message, Does.Contain("truck"));
        }

        [Test]
        public void AStepAVehicleShouldDriveUpButCannotIsFlagged()
        {
            var issues = new List<CourseIssue>();
            var rises = new[] { new CourseRise(2, UnityEngine.Vector3.zero, 0.5f, Climbers.Both) };
            CourseRules.CheckSteps(rises, CourseTestHelper.Truck, CourseTestHelper.Buggy, new CourseLimits(), issues);
            Assert.That(issues.Single().Kind, Is.EqualTo(CourseIssueKind.StepMismatch));
            Assert.That(issues.Single().Message, Does.Contain("buggy"));
        }

        [Test]
        public void AStepDownIsNotChecked()
        {
            var issues = new List<CourseIssue>();
            var rises = new[] { new CourseRise(2, UnityEngine.Vector3.zero, -3f, Climbers.None) };
            CourseRules.CheckSteps(rises, CourseTestHelper.Truck, CourseTestHelper.Buggy, new CourseLimits(), issues);
            Assert.That(issues, Is.Empty);
        }

        [Test]
        public void ANarrowRoadIsFlagged() => AssertFlagged(CourseTestHelper.WithConnector(new RoadProfile(8f)), CourseIssueKind.RoadTooNarrow);

        [Test]
        public void ANarrowLedgeIsFlagged() =>
            AssertFlagged(CourseTestHelper.WithConnector(new RoadProfile(16f, ledgeSide: RoadSide.Left, ledgeWidth: 5f)),
                CourseIssueKind.LedgeTooNarrow);

        [Test]
        public void ALedgeAVehicleDrivesUpIsFlagged()
        {
            var spec = CourseTestHelper.WithConnector(new RoadProfile(26f, ledgeSide: RoadSide.Left));
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.No.Member(CourseIssueKind.LedgeClimbable));
            CourseTestHelper.Set(spec, "_ledgeHeight", 0.5f);
            AssertFlagged(spec, CourseIssueKind.LedgeClimbable);
        }

        [Test]
        public void AnOpenEdgeBarelyAboveTheBasinIsFlagged()
        {
            var spec = CourseTestHelper.WithConnector(new RoadProfile(26f, RoadSide.Right));
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.No.Member(CourseIssueKind.OpenEdgeTooLow));
            CourseTestHelper.Set(spec, "_basinFloor", 1f);
            AssertFlagged(spec, CourseIssueKind.OpenEdgeTooLow);
        }

        [Test]
        public void AWideStraightRoadDoesNotCountAsFoldingIntoItself()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_hasBasin", false);
            foreach (var station in spec.Stations)
            {
                CourseTestHelper.Set(station.Profile, "_width", 60f);
                CourseTestHelper.Set(station.Connector.Profile, "_width", 60f);
                CourseTestHelper.Set(station.Connector, "_turnDegrees", 0f);
            }
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.No.Member(CourseIssueKind.ConnectorFolds));
        }

        [Test]
        public void LedgesMakeAReturningRoadNeedMoreRoom()
        {
            // Out, a quarter turn, a short crossing, another quarter turn and back: the two arms are about 60 m apart.
            var spec = CourseSpec.Horseshoe();
            var stations = new List<StationSettings> { Arm(60f, 0f), Arm(20f, 90f), Arm(60f, 90f) };
            CourseTestHelper.Set(spec, "_hasBasin", false);
            CourseTestHelper.Set(spec, "_stations", stations);
            Assert.That(Folds(spec), Is.False);
            foreach (var station in stations)
            {
                CourseTestHelper.Set(station.Profile, "_ledgeSide", RoadSide.Left);
                CourseTestHelper.Set(station.Profile, "_ledgeWidth", 20f);
            }
            Assert.That(Folds(spec), Is.True);
        }

        [Test]
        public void AConnectorThatIsTooShortIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[Ravine].Connector, "_length", 5f);
            AssertFlagged(spec, CourseIssueKind.ConnectorTooShort);
        }

        [Test]
        public void ARoadThatTurnsBackIntoItselfIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            for (var i = 1; i < spec.Stations.Count; i++) CourseTestHelper.Set(spec.Stations[i].Connector, "_turnDegrees", 80f);
            AssertFlagged(spec, CourseIssueKind.ConnectorFolds);
        }

        [Test]
        public void TheMineEndsTheCourse()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_stations", spec.Stations.Take(spec.Stations.Count - 1).ToList());
            AssertFlagged(spec, CourseIssueKind.NoFinish);
        }

        [Test]
        public void ASecondStationThatEndsTheCourseIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            var stations = spec.Stations.ToList();
            stations.Add(stations[stations.Count - 1]);
            CourseTestHelper.Set(spec, "_stations", stations);
            AssertFlagged(spec, CourseIssueKind.FinishNotLast);
        }

        [Test]
        public void AFinishThatIsNotLastIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            var stations = spec.Stations.ToList();
            stations.Reverse();
            CourseTestHelper.Set(spec, "_stations", stations);
            AssertFlagged(spec, CourseIssueKind.FinishNotLast);
        }

        [Test]
        public void ACourseWithoutStationsIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_stations", new List<StationSettings>());
            AssertFlagged(spec, CourseIssueKind.NoStations);
        }

        [Test]
        public void AnOpenEdgeFacingAwayFromTheBasinIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[Ravine].Profile, "_openSide", RoadSide.Left);
            AssertFlagged(spec, CourseIssueKind.OpenEdgeOutsideBasin);
        }

        private static StationSettings Arm(float length, float turn)
        {
            var station = new SquareSettings();
            station.Configure("arm", length, new ConnectorSettings(30f, turn, 0f));
            return station;
        }

        private static bool Folds(CourseSpec spec) =>
            CourseTestHelper.Validate(spec).Any(i => i.Kind == CourseIssueKind.ConnectorFolds);

        /// <summary>The course with one number of one of its stations changed.</summary>
        private static void AssertFlagged<T>(string field, float value, CourseIssueKind kind) where T : StationSettings
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(CourseTestHelper.Station<T>(spec), field, value);
            AssertFlagged(spec, kind);
        }

        private static void AssertFlagged(CourseSpec spec, CourseIssueKind kind) =>
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Does.Contain(kind));
    }
}
