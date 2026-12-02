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
        public void AConnectorThatClimbsTooSteeplyIsFlagged()
        {
            var spec = CourseSpec.Default();
            CourseTestHelper.Set(spec.Stations[3].Connector, "_climb", 40f);
            AssertFlagged(spec, CourseIssueKind.ConnectorTooSteep);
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

        private static void AssertFlagged(CourseSpec spec, CourseIssueKind kind) =>
            Assert.That(CourseTestHelper.Validate(spec).Select(i => i.Kind), Does.Contain(kind));
    }
}
