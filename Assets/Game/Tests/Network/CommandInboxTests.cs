using HaulHop.Crane;
using HaulHop.Network;
using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class CommandInboxTests
    {
        private static SeatCommand Command(ushort sequence, float throttle = 0f, byte jumps = 0, byte magnets = 0) =>
            ControlPacking.Pack(sequence, new VehicleControls(throttle, 0f, false, false, false),
                new CraneControls(0f, 0f, 0f, false), jumps, magnets);

        [Test]
        public void WithNothingReceivedTheSeatIsParked()
        {
            var inbox = new CommandInbox(0.5f);

            Assert.That(inbox.TakeVehicle(0f).Park, Is.True);
            Assert.That(inbox.TakeCrane(0f).ToggleMagnet, Is.False);
        }

        [Test]
        public void OnlyNewerCommandsCount()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(5, 1f), 0f);

            Assert.That(inbox.Receive(Command(4, -1f), 0.1f), Is.False);
            Assert.That(inbox.Receive(Command(5, -1f), 0.1f), Is.False);
            Assert.That(inbox.TakeVehicle(0.1f).Throttle, Is.EqualTo(1f));
        }

        [Test]
        public void TheSequenceWraps()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(ushort.MaxValue), 0f);

            Assert.That(inbox.Receive(Command(1), 0.1f), Is.True);
            Assert.That(inbox.Sequence, Is.EqualTo(1));
        }

        [Test]
        public void AJumpWaitsUntilTakenAndIsTakenOnce()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(1), 0f);
            inbox.Receive(Command(2, jumps: 1), 0.1f);
            inbox.Receive(Command(3, jumps: 1), 0.2f);

            Assert.That(inbox.TakeVehicle(0.2f).Jump, Is.True);
            Assert.That(inbox.TakeVehicle(0.2f).Jump, Is.False);
        }

        [Test]
        public void TwoMagnetPressesLeaveItAsItWas()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(1), 0f);
            inbox.Receive(Command(2, magnets: 2), 0.1f);

            Assert.That(inbox.TakeCrane(0.1f).ToggleMagnet, Is.False);

            inbox.Receive(Command(3, magnets: 3), 0.2f);
            inbox.Receive(Command(4, magnets: 4), 0.3f);

            Assert.That(inbox.TakeCrane(0.3f).ToggleMagnet, Is.False, "one press, then another before it was taken");

            inbox.Receive(Command(5, magnets: 5), 0.4f);

            Assert.That(inbox.TakeCrane(0.4f).ToggleMagnet, Is.True);
            Assert.That(inbox.TakeCrane(0.4f).ToggleMagnet, Is.False);
        }

        [Test]
        public void ASilentSeatParksAndAReturningOnePressesNothingOld()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(40, 1f), 0f);

            Assert.That(inbox.TakeVehicle(0.6f).Park, Is.True);
            // A client that restarted: its sequence and counts start again.
            Assert.That(inbox.Receive(Command(1, 1f, jumps: 3, magnets: 1), 1f), Is.True);
            Assert.That(inbox.TakeVehicle(1f).Jump, Is.False);
            Assert.That(inbox.TakeCrane(1f).ToggleMagnet, Is.False);
        }

        [Test]
        public void ClearingForgetsTheSender()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(Command(40, 1f), 0f);
            inbox.Clear();

            Assert.That(inbox.TakeVehicle(0f).Park, Is.True);
            Assert.That(inbox.Receive(Command(2), 0.1f), Is.True);
        }
    }
}
