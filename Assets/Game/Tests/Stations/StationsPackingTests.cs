using HaulHop.Stations;
using NUnit.Framework;

namespace HaulHop.Tests.Stations
{
    public sealed class StationsPackingTests
    {
        [Test]
        public void SizeIsAByteForEightSwitchesAndAByteForEveryMover()
        {
            Assert.That(StationsPacking.Size(0, 0), Is.Zero);
            Assert.That(StationsPacking.Size(1, 0), Is.EqualTo(1));
            Assert.That(StationsPacking.Size(8, 2), Is.EqualTo(3));
            Assert.That(StationsPacking.Size(9, 2), Is.EqualTo(4));
        }

        [Test]
        public void EverySwitchAndMoverSurvivesTheTrip()
        {
            var switches = new[] { true, false, true, true, false, false, false, true, true, false };
            var movers = new[] { 0f, 0.5f, 1f };
            var data = new byte[StationsPacking.Size(switches.Length, movers.Length)];

            StationsPacking.Write(data, switches, movers);

            for (var i = 0; i < switches.Length; i++) Assert.That(StationsPacking.SwitchOn(data, i), Is.EqualTo(switches[i]), $"switch {i}");
            for (var i = 0; i < movers.Length; i++)
            {
                Assert.That(StationsPacking.MoverOpen(data, switches.Length, i), Is.EqualTo(movers[i]).Within(0.003f), $"mover {i}");
            }
        }

        [Test]
        public void ValuesOutsideTheRangeAreHeldAtTheEdge()
        {
            var data = new byte[2];
            StationsPacking.Write(data, new[] { false }, new[] { 3f });
            Assert.That(StationsPacking.MoverOpen(data, 1, 0), Is.EqualTo(1f));

            StationsPacking.Write(data, new[] { false }, new[] { -1f });
            Assert.That(StationsPacking.MoverOpen(data, 1, 0), Is.Zero);
        }

        [Test]
        public void WritingAgainLeavesNothingOfTheOldState()
        {
            var data = new byte[StationsPacking.Size(3, 1)];
            StationsPacking.Write(data, new[] { true, true, true }, new[] { 1f });
            StationsPacking.Write(data, new[] { false, true, false }, new[] { 0f });

            Assert.That(StationsPacking.SwitchOn(data, 0), Is.False);
            Assert.That(StationsPacking.SwitchOn(data, 1), Is.True);
            Assert.That(StationsPacking.SwitchOn(data, 2), Is.False);
            Assert.That(StationsPacking.MoverOpen(data, 3, 0), Is.Zero);
        }
    }
}
