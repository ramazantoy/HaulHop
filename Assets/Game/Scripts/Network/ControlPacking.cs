using HaulHop.Crane;
using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>Between the controls the vehicle and crane read and the command that travels.</summary>
    public static class ControlPacking
    {
        private const float AxisScale = 127f;
        private const byte HandbrakeFlag = 1;
        private const byte NitroFlag = 2;
        private const byte PausedFlag = 4;

        public static SeatCommand Pack(ushort sequence, in VehicleControls vehicle, in CraneControls crane, byte jumpCount,
            byte magnetCount, bool paused = false)
        {
            var held = 0;
            if (vehicle.Handbrake) held |= HandbrakeFlag;
            if (vehicle.Nitro) held |= NitroFlag;
            if (paused) held |= PausedFlag;
            return new SeatCommand
            {
                Sequence = sequence,
                Throttle = Axis(vehicle.Throttle),
                Steer = Axis(vehicle.Steer),
                Yaw = Axis(crane.Yaw),
                Boom = Axis(crane.Boom),
                Winch = Axis(crane.Winch),
                Held = (byte)held,
                JumpCount = jumpCount,
                MagnetCount = magnetCount,
            };
        }

        /// <summary>The sender has their pause menu open: a state, so every command carries it.</summary>
        public static bool IsPaused(in SeatCommand command) => (command.Held & PausedFlag) != 0;

        public static VehicleControls Vehicle(in SeatCommand command, bool jump) => new VehicleControls(
            Axis(command.Throttle), Axis(command.Steer), (command.Held & HandbrakeFlag) != 0, jump,
            (command.Held & NitroFlag) != 0);

        public static CraneControls Crane(in SeatCommand command, bool toggleMagnet) =>
            new CraneControls(Axis(command.Yaw), Axis(command.Boom), Axis(command.Winch), toggleMagnet);

        private static sbyte Axis(float value) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * AxisScale);

        private static float Axis(sbyte value) => Mathf.Clamp(value / AxisScale, -1f, 1f);
    }
}
