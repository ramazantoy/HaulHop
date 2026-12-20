using System.Linq;
using HaulHop.Course;
using HaulHop.Stations;
using HaulHop.Tests.Course;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Stations
{
    public sealed class MechanismGraphTests
    {
        private static CourseMarkerData Marker(MarkerKind kind, int station, int link) =>
            new CourseMarkerData(kind, Vector3.zero, 0f, 1f, Vector3.one, station, link);

        [Test]
        public void MarkersWithoutALinkAreNotMechanisms()
        {
            var graph = MechanismGraph.From(new[]
            {
                Marker(MarkerKind.PlateBuggy, 1, CourseMarkerData.NoLink), Marker(MarkerKind.Gate, 1, CourseMarkerData.NoLink),
                Marker(MarkerKind.CheckpointTruck, 1, 0), Marker(MarkerKind.Lever, 1, CourseMarkerData.NoLink),
            });
            Assert.That(graph.Switches, Is.Empty);
            Assert.That(graph.Movers, Is.Empty);
        }

        [Test]
        public void ThePlateAndTheGateOfAStationArePairedByLink()
        {
            var graph = MechanismGraph.From(new[]
            {
                Marker(MarkerKind.PlateBuggy, 2, 0), Marker(MarkerKind.Gate, 2, 0),
                Marker(MarkerKind.PlateTruck, 2, 1), Marker(MarkerKind.Gate, 2, 1),
            });
            Assert.That(graph.Switches.Count, Is.EqualTo(2));
            Assert.That(graph.Movers.Count, Is.EqualTo(2));
            Assert.That(graph.Switches[0].Truck, Is.False);
            Assert.That(graph.Switches[1].Truck, Is.True);
            Assert.That(graph.Wanted(0, new[] { true, false }), Is.True);
            Assert.That(graph.Wanted(0, new[] { false, true }), Is.False);
            Assert.That(graph.Wanted(1, new[] { false, true }), Is.True);
        }

        [Test]
        public void TheSameLinkInAnotherStationIsAnotherPair()
        {
            var graph = MechanismGraph.From(new[]
            {
                Marker(MarkerKind.PlateBuggy, 1, 0), Marker(MarkerKind.Gate, 1, 0),
                Marker(MarkerKind.PlateBuggy, 2, 0), Marker(MarkerKind.Gate, 2, 0),
            });
            Assert.That(graph.Wanted(0, new[] { false, true }), Is.False, "the plate of station 2 does not work the gate of station 1");
            Assert.That(graph.Wanted(1, new[] { false, true }), Is.True);
        }

        [Test]
        public void TwoPlatesCanWorkOneGate()
        {
            var graph = MechanismGraph.From(new[]
            {
                Marker(MarkerKind.PlateBuggy, 1, 0), Marker(MarkerKind.PlateTruck, 1, 0), Marker(MarkerKind.Gate, 1, 0),
            });
            Assert.That(graph.Wanted(0, new[] { false, true }), Is.True);
            Assert.That(graph.Wanted(0, new[] { false, false }), Is.False);
        }

        [Test]
        public void APlateWithoutAGateIsIncomplete()
        {
            Assert.That(MechanismGraph.From(new[] { Marker(MarkerKind.PlateBuggy, 1, 0) }).IsComplete(), Is.False);
            Assert.That(MechanismGraph.From(new[] { Marker(MarkerKind.Gate, 1, 0) }).IsComplete(), Is.False);
            Assert.That(MechanismGraph.From(new[] { Marker(MarkerKind.PlateBuggy, 1, 0), Marker(MarkerKind.Gate, 1, 1) }).IsComplete(), Is.False);
            Assert.That(MechanismGraph.From(new CourseMarkerData[0]).IsComplete(), Is.True);
        }

        private static bool[] On(int count, int index)
        {
            var on = new bool[count];
            on[index] = true;
            return on;
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TheStationsMechanismsAreCompleteSolvedOrNot(bool solved)
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", solved);
            var graph = MechanismGraph.From(CourseLayout.Compute(spec).Markers);

            // The river gate: the buggy's lever and the gate. The high ledge: the buggy's plate and its gate, the lever and the elevator.
            // The ravine: the lever and the depot's gate. The seesaw: the lever on top and the elevator. The mine: the buggy's plate
            // and its gate, the lever on top and the elevator.
            Assert.That(graph.Switches.Count, Is.EqualTo(7));
            Assert.That(graph.Movers.Count, Is.EqualTo(7));
            Assert.That(graph.Switches.Select(s => s.Latching), Is.EqualTo(new[] { true, false, true, true, true, false, true }));
            Assert.That(graph.Switches.Any(s => s.Truck), Is.False, "the buggy works every switch");
            Assert.That(graph.Movers.Select(m => m.Elevator), Is.EqualTo(new[] { false, false, true, false, true, false, true }));
            Assert.That(graph.IsComplete(), Is.True);
            Assert.That(graph.Wanted(0, On(7, 0)), Is.True, "the first lever opens the first gate");
            Assert.That(graph.Wanted(1, On(7, 0)), Is.False);
            Assert.That(graph.Wanted(1, On(7, 1)), Is.True);
            Assert.That(graph.Wanted(2, On(7, 2)), Is.True);
            Assert.That(graph.Wanted(3, On(7, 3)), Is.True);
            Assert.That(graph.Wanted(4, On(7, 4)), Is.True, "the seesaw's lever lifts its elevator");
            Assert.That(graph.Wanted(5, On(7, 5)), Is.True, "the mine's plate opens its gate");
            Assert.That(graph.Wanted(6, On(7, 6)), Is.True, "the mine's lever lifts its elevator");
            Assert.That(graph.Wanted(6, On(7, 5)), Is.False, "the plate does not work the elevator");
            Assert.That(graph.Wanted(4, On(7, 3)), Is.False);
        }

        [Test]
        public void MechanismsThatDoNotWorkLeaveNothingToWork()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(CourseTestHelper.Station<HighLedgeSettings>(spec), "_working", false);
            CourseTestHelper.Set(CourseTestHelper.Station<GateTunnelSettings>(spec), "_working", false);
            CourseTestHelper.Set(CourseTestHelper.Station<RavineSettings>(spec), "_working", false);
            CourseTestHelper.Set(CourseTestHelper.Station<SeesawSettings>(spec), "_working", false);
            CourseTestHelper.Set(CourseTestHelper.Station<MineSettings>(spec), "_working", false);
            var graph = MechanismGraph.From(CourseLayout.Compute(spec).Markers);
            Assert.That(graph.Switches, Is.Empty);
            Assert.That(graph.Movers, Is.Empty);
        }

        [Test]
        public void TheNumberingFollowsTheMarkersSoBothMachinesAgree()
        {
            var spec = CourseSpec.Horseshoe();
            CourseTestHelper.Set(spec, "_solved", false);
            var a = MechanismGraph.From(CourseLayout.Compute(spec).Markers);
            var b = MechanismGraph.From(CourseLayout.Compute(spec).Markers);
            Assert.That(a.Switches.Select(s => s.Position), Is.EqualTo(b.Switches.Select(s => s.Position)));
        }

        [Test]
        public void ALeverIsALatchingSwitchAndAnElevatorAMover()
        {
            var graph = MechanismGraph.From(new[] { Marker(MarkerKind.Lever, 2, 1), Marker(MarkerKind.Elevator, 2, 1) });
            Assert.That(graph.Switches.Count, Is.EqualTo(1));
            Assert.That(graph.Switches[0].Latching, Is.True);
            Assert.That(graph.Switches[0].Truck, Is.False, "the buggy pulls the lever");
            Assert.That(graph.Movers[0].Elevator, Is.True);
            Assert.That(graph.Wanted(0, new[] { true }), Is.True);
            Assert.That(graph.IsComplete(), Is.True);
        }

        [Test]
        public void APlateAndALeverOfOneStationDoNotWorkEachOthersMovers()
        {
            var graph = MechanismGraph.From(new[]
            {
                Marker(MarkerKind.PlateBuggy, 2, 0), Marker(MarkerKind.Gate, 2, 0),
                Marker(MarkerKind.Lever, 2, 1), Marker(MarkerKind.Elevator, 2, 1),
            });
            Assert.That(graph.Wanted(0, new[] { false, true }), Is.False);
            Assert.That(graph.Wanted(1, new[] { false, true }), Is.True);
            Assert.That(graph.Wanted(1, new[] { true, false }), Is.False);
        }

        [Test]
        public void AnElevatorWithoutALeverIsNotComplete()
        {
            var graph = MechanismGraph.From(new[] { Marker(MarkerKind.Elevator, 2, 1) });
            Assert.That(graph.IsComplete(), Is.False);
        }
    }
}
