using HaulHop.Crane;
using HaulHop.Network;
using HaulHop.Vehicles;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class ControlPackingTests
    {
        [Test]
        public void TheDrivingControlsSurviveTheTrip()
        {
            var command = ControlPacking.Pack(9, new VehicleControls(1f, -0.5f, true, false, false), CraneControls.Idle, 3, 4);

            var controls = ControlPacking.Vehicle(command, true);

            Assert.That(command.Sequence, Is.EqualTo(9));
            Assert.That(command.JumpCount, Is.EqualTo(3));
            Assert.That(command.MagnetCount, Is.EqualTo(4));
            Assert.That(controls.Throttle, Is.EqualTo(1f));
            Assert.That(controls.Steer, Is.EqualTo(-0.5f).Within(0.005f));
            Assert.That(controls.Handbrake, Is.True);
            Assert.That(controls.Nitro, Is.False);
            Assert.That(controls.Jump, Is.True);
            Assert.That(controls.Park, Is.False);
        }

        [Test]
        public void TheHeldButtonsAreKeptApart()
        {
            var command = ControlPacking.Pack(0, new VehicleControls(0f, 0f, false, false, true), CraneControls.Idle, 0, 0);

            var controls = ControlPacking.Vehicle(command, false);

            Assert.That(controls.Handbrake, Is.False);
            Assert.That(controls.Nitro, Is.True);
        }

        [Test]
        public void TheCraneAxesSurviveTheTrip()
        {
            var command = ControlPacking.Pack(0, VehicleControls.Parked, new CraneControls(-1f, 0.25f, 1f, false), 0, 0);

            var controls = ControlPacking.Crane(command, true);

            Assert.That(controls.Yaw, Is.EqualTo(-1f));
            Assert.That(controls.Boom, Is.EqualTo(0.25f).Within(0.005f));
            Assert.That(controls.Winch, Is.EqualTo(1f));
            Assert.That(controls.ToggleMagnet, Is.True);
        }

        [Test]
        public void AxesOutOfRangeAreHeldToIt()
        {
            var command = ControlPacking.Pack(0, new VehicleControls(5f, -5f, false, false, false), CraneControls.Idle, 0, 0);

            var controls = ControlPacking.Vehicle(command, false);

            Assert.That(controls.Throttle, Is.EqualTo(1f));
            Assert.That(controls.Steer, Is.EqualTo(-1f));
            Assert.That(ControlPacking.Vehicle(new SeatCommand { Throttle = sbyte.MinValue }, false).Throttle, Is.EqualTo(-1f));
        }
    }
}
