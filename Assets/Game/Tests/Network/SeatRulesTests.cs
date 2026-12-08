using HaulHop.Network;
using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class SeatRulesTests
    {
        [Test]
        public void TheHostStartsAloneInTheTruckUnlessAnotherIsPreferred()
        {
            Assert.That(SeatRules.Start(Seat.None).Host, Is.EqualTo(Seat.Truck));
            Assert.That(SeatRules.Start(Seat.Buggy).Host, Is.EqualTo(Seat.Buggy));
            Assert.That(SeatRules.Start(Seat.Buggy).Client, Is.EqualTo(Seat.None));
        }

        [TestCase(Seat.Truck, Seat.Buggy)]
        [TestCase(Seat.Buggy, Seat.Truck)]
        public void AClientTakesTheOtherVehicle(Seat host, Seat expected)
        {
            var joined = SeatRules.Join(SeatRules.Start(host));

            Assert.That(joined.Host, Is.EqualTo(host));
            Assert.That(joined.Client, Is.EqualTo(expected));
        }

        [Test]
        public void ALeavingClientEmptiesItsSeatOnly()
        {
            var left = SeatRules.Leave(new Seating(Seat.Buggy, Seat.Truck));

            Assert.That(left.Host, Is.EqualTo(Seat.Buggy));
            Assert.That(left.Client, Is.EqualTo(Seat.None));
        }

        [TestCase(LobbyVehicle.Truck, Seat.Truck)]
        [TestCase(LobbyVehicle.Buggy, Seat.Buggy)]
        [TestCase(LobbyVehicle.None, Seat.None)]
        public void ALobbyPickMapsToItsSeat(LobbyVehicle pick, Seat expected) =>
            Assert.That(SeatRules.Of(pick), Is.EqualTo(expected));

        [Test]
        public void TheLobbyPickOfTheHostLeavesTheOtherVehicleToTheGuest()
        {
            var joined = SeatRules.Join(SeatRules.Start(SeatRules.Of(LobbyVehicle.Buggy)));

            Assert.That(joined.Host, Is.EqualTo(Seat.Buggy));
            Assert.That(joined.Client, Is.EqualTo(Seat.Truck));
        }
    }
}
