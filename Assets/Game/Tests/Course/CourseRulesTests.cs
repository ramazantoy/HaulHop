using System.Collections.Generic;
using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class CourseRulesTests
    {
        [Test]
        public void TheDefaultCourseHasNoIssues() =>
            Assert.That(CourseTestHelper.Validate(CourseSpec.Default()), Is.Empty);

        [Test]
        public void ATunnelTheTruckFitsThroughIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_tunnelHeight", 3.5f);
            AssertFlagged(spec, CourseIssueKind.TunnelFitsTruck);
        }

        [Test]
        public void ATunnelTheBuggyDoesNotFitThroughIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_tunnelHeight", 1.8f);
            AssertFlagged(spec, CourseIssueKind.TunnelTooSmallForBuggy);
        }

        [Test]
        public void AGateNarrowerThanTheTruckIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_gateWidth", 3.5f);
            AssertFlagged(spec, CourseIssueKind.GateTooSmallForTruck);
        }

        [Test]
        public void ABuggyGateTheTruckFitsThroughIsFlagged()
        {
            var spec = CourseSpec.Default();
            var gate = CourseTestHelper.Station<WeightGateSettings>(spec);
            CourseTestHelper.Set(gate, "_buggyGateWidth", 4f);
            CourseTestHelper.Set(gate, "_buggyGateHeight", 4f);
            AssertFlagged(spec, CourseIssueKind.GateFitsTruck);
        }

        [Test]
        public void OverlappingOpeningsAreFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_tunnelX", 5f);
            AssertFlagged(spec, CourseIssueKind.OpeningsOverlap);
        }

        [Test]
        public void AnElevatorTheTruckDoesNotFitOnIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<CliffLiftSettings>(spec), "_elevatorLength", 6f);
            AssertFlagged(spec, CourseIssueKind.ElevatorTooSmall);
        }

        [Test]
        public void APlateSmallerThanItsVehicleIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<FinishSettings>(spec), "_truckPlateRadius", 2f);
            AssertFlagged(spec, CourseIssueKind.PlateTooSmall);
        }

        [Test]
        public void APlateOutsideTheRoadIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<FinishSettings>(spec), "_buggyPlateX", 12f);
            AssertFlagged(spec, CourseIssueKind.PlateOutsideRoad);
        }

        [Test]
        public void PlatesThatOverlapAreFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<FinishSettings>(spec), "_buggyPlateX", -3f);
            AssertFlagged(spec, CourseIssueKind.PlatesOverlap);
        }

        [Test]
        public void AChasmWiderThanThePlanksIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<ChasmSettings>(spec), "_gapWidth", 12f);
            AssertFlagged(spec, CourseIssueKind.GapTooWide);
        }

        [Test]
        public void ARampThatIsTooSteepIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<ChasmSettings>(spec), "_rampAngle", 28f);
            AssertFlagged(spec, CourseIssueKind.RampTooSteep);
        }

        [Test]
        public void AStationShorterThanItsContentsIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<ChasmSettings>(spec), "_length", 40f);
            AssertFlagged(spec, CourseIssueKind.StationTooShort);
        }

        [Test]
        public void AConnectorThatTurnsTooSharplyIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[3].Connector, "_turnDegrees", 120f);
            AssertFlagged(spec, CourseIssueKind.ConnectorTooSharp);
        }

        [Test]
        public void AConnectorWhoseSteepestPartIsTooSteepIsFlagged()
        {
            var spec = CourseSpec.Default();
            // 70 m climbing 8 m: 0.11 on average, 0.17 in the middle.
            CourseTestHelper.Set(spec.Stations[3].Connector, "_climb", 8f);
            AssertFlagged(spec, CourseIssueKind.RoadTooSteep);
        }

        [Test]
        public void ADescentThatIsTooSteepIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[3].Connector, "_climb", -8f);
            AssertFlagged(spec, CourseIssueKind.RoadTooSteep);
        }

        [Test]
        public void ASteepRoadIsReportedOnTheStationItLeadsInto()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[3].Connector, "_climb", 8f);
            var steep = CourseTestHelper.Validate(spec).Where(i => i.Kind == CourseIssueKind.RoadTooSteep).ToArray();
            Assert.That(steep.Select(i => i.Station), Is.EqualTo(new[] { 3 }));
        }

        [Test]
        public void AStepAVehicleDrivesUpAlthoughItShouldStopItIsFlagged()
        {
            var spec = CourseSpec.Default();
            // Above the buggy's 0.41 m, within the truck's 0.54 m.
            CourseTestHelper.Set(CourseTestHelper.Station<CrateStepSettings>(spec), "_ledgeHeight", 0.5f);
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
        public void ANarrowRoadIsFlagged() => AssertFlagged(WithConnectorProfile(new RoadProfile(8f)), CourseIssueKind.RoadTooNarrow);

        [Test]
        public void ANarrowLedgeIsFlagged() =>
            AssertFlagged(WithConnectorProfile(new RoadProfile(16f, ledgeSide: RoadSide.Left, ledgeWidth: 5f)), CourseIssueKind.LedgeTooNarrow);

        [Test]
        public void ALedgeAVehicleDrivesUpIsFlagged()
        {
            var spec = WithConnectorProfile(new RoadProfile(26f, ledgeSide: RoadSide.Left));
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.No.Member(CourseIssueKind.LedgeClimbable));
            CourseTestHelper.Set(spec, "_ledgeHeight", 0.5f);
            AssertFlagged(spec, CourseIssueKind.LedgeClimbable);
        }

        [Test]
        public void AnOpenEdgeBarelyAboveTheBasinIsFlagged()
        {
            var spec = WithConnectorProfile(new RoadProfile(26f, RoadSide.Right));
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Has.No.Member(CourseIssueKind.OpenEdgeTooLow));
            CourseTestHelper.Set(spec, "_basinFloor", 1f);
            AssertFlagged(spec, CourseIssueKind.OpenEdgeTooLow);
        }

        [Test]
        public void AWideStraightRoadDoesNotCountAsFoldingIntoItself()
        {
            var spec = CourseSpec.Default();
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
            var spec = CourseSpec.Default();
            var stations = new List<StationSettings> { Bumps(60f, 0f), Bumps(20f, 90f), Bumps(60f, 90f) };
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
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[3].Connector, "_length", 5f);
            AssertFlagged(spec, CourseIssueKind.ConnectorTooShort);
        }

        [Test]
        public void ARoadThatTurnsBackIntoItselfIsFlagged()
        {
            var spec = CourseSpec.Default();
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
        public void ACourseWithoutAFinishIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec, "_stations", spec.Stations.Take(spec.Stations.Count - 1).ToList());
            AssertFlagged(spec, CourseIssueKind.NoFinish);
        }

        [Test]
        public void AFinishThatIsNotLastIsFlagged()
        {
            var spec = CourseSpec.Default();
            var stations = spec.Stations.ToList();
            stations.Reverse();
            CourseTestHelper.Set(spec, "_stations", stations);
            AssertFlagged(spec, CourseIssueKind.FinishNotLast);
        }

        [Test]
        public void ACourseWithoutStationsIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec, "_stations", new List<StationSettings>());
            AssertFlagged(spec, CourseIssueKind.NoStations);
        }

        [Test]
        public void ARiverWithWaterBelowItsBedIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<RiverCrossingSettings>(spec), "_waterDepth", 14f);
            AssertFlagged(spec, CourseIssueKind.WaterAboveBed);
        }

        [Test]
        public void ALedgeThatEndsAfterTheSecondChasmIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(CourseTestHelper.Station<CatapultSettings>(spec), "_ledgeZ1", 56f);
            AssertFlagged(spec, CourseIssueKind.LedgeOutOfOrder);
        }

        [Test]
        public void AnOpenEdgeFacingAwayFromTheBasinIsFlagged()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec.Stations[3].Profile, "_openSide", RoadSide.Left);
            AssertFlagged(spec, CourseIssueKind.OpenEdgeOutsideBasin);
        }

        private static StationSettings Bumps(float length, float turn)
        {
            var station = new BumpsSettings();
            station.Configure("arm", length, new ConnectorSettings(30f, turn, 0f));
            return station;
        }

        private static bool Folds(CourseSpec spec) =>
            CourseTestHelper.Validate(spec).Any(i => i.Kind == CourseIssueKind.ConnectorFolds);

        private static CourseSpec WithConnectorProfile(RoadProfile profile)
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[1].Connector, "_profile", profile);
            return spec;
        }

        private static void AssertFlagged(CourseSpec spec, CourseIssueKind kind) =>
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Does.Contain(kind));
    }
}
