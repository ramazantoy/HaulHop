using HaulHop.Network;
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

        [Test]
        public void SwappingTradesTheSeats()
        {
            var swapped = SeatRules.Swap(new Seating(Seat.Truck, Seat.Buggy));

            Assert.That(swapped.Host, Is.EqualTo(Seat.Buggy));
            Assert.That(swapped.Client, Is.EqualTo(Seat.Truck));
        }

        [Test]
        public void AHostAloneChangesVehiclesAndNobodyAppears()
        {
            var swapped = SeatRules.Swap(new Seating(Seat.Truck, Seat.None));

            Assert.That(swapped.Host, Is.EqualTo(Seat.Buggy));
            Assert.That(swapped.Client, Is.EqualTo(Seat.None));
        }
    }
}
