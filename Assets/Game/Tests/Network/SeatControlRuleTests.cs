using HaulHop.Crane;
using HaulHop.Network;
using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class SeatControlRuleTests
    {
        private static readonly VehicleControls Gas = new VehicleControls(1f, 0.5f, false, true, true);
        private static readonly CraneControls Lift = new CraneControls(1f, 1f, 1f, true);

        [Test]
        public void ARunningUnpausedSeatKeepsItsControls()
        {
            Assert.That(SeatControlRule.Vehicle(true, false, Gas), Is.EqualTo(Gas));
            Assert.That(SeatControlRule.Crane(true, false, Lift), Is.EqualTo(Lift));
        }

        [Test]
        public void APausedSeatStandsStillWhileTheRoomRuns()
        {
            Assert.That(SeatControlRule.Vehicle(true, true, Gas), Is.EqualTo(VehicleControls.Parked));
            Assert.That(SeatControlRule.Crane(true, true, Lift), Is.EqualTo(CraneControls.Idle));
        }

        [Test]
        public void NothingMovesBeforeTheRoomRuns()
        {
            Assert.That(SeatControlRule.Vehicle(false, false, Gas), Is.EqualTo(VehicleControls.Parked));
            Assert.That(SeatControlRule.Crane(false, false, Lift), Is.EqualTo(CraneControls.Idle));
        }

        [Test]
        public void ThePausedFlagTravelsInTheCommandWithoutTouchingTheButtons()
        {
            var plain = ControlPacking.Pack(1, new VehicleControls(0f, 0f, true, false, true), CraneControls.Idle, 0, 0);
            var paused = ControlPacking.Pack(1, new VehicleControls(0f, 0f, true, false, true), CraneControls.Idle, 0, 0, true);

            Assert.That(ControlPacking.IsPaused(plain), Is.False);
            Assert.That(ControlPacking.IsPaused(paused), Is.True);
            Assert.That(ControlPacking.Vehicle(paused, false).Handbrake, Is.True);
            Assert.That(ControlPacking.Vehicle(paused, false).Nitro, Is.True);
        }

        [Test]
        public void TheInboxFollowsTheNewestCommandsPausedFlagAndForgetsItOnClear()
        {
            var inbox = new CommandInbox(0.5f);
            var idle = new VehicleControls(0f, 0f, false, false, false);
            Assert.That(inbox.Paused, Is.False);

            inbox.Receive(ControlPacking.Pack(5, idle, CraneControls.Idle, 0, 0, true), 0f);
            Assert.That(inbox.Paused, Is.True);

            inbox.Receive(ControlPacking.Pack(4, idle, CraneControls.Idle, 0, 0, false), 0.1f);
            Assert.That(inbox.Paused, Is.True, "an older command does not unpause");

            inbox.Receive(ControlPacking.Pack(6, idle, CraneControls.Idle, 0, 0, false), 0.2f);
            Assert.That(inbox.Paused, Is.False);

            inbox.Receive(ControlPacking.Pack(7, idle, CraneControls.Idle, 0, 0, true), 0.3f);
            inbox.Clear();
            Assert.That(inbox.Paused, Is.False);
        }

        [Test]
        public void SilenceIsNotAPause()
        {
            var inbox = new CommandInbox(0.5f);
            inbox.Receive(ControlPacking.Pack(1, VehicleControls.Parked, CraneControls.Idle, 0, 0, false), 0f);

            Assert.That(inbox.Paused, Is.False);
        }
    }
}
