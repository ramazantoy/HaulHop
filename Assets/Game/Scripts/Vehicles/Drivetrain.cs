using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>What the engine and brakes do this step.</summary>
    public readonly struct DriveOutput
    {
        /// <summary>Engine force along the vehicle, all driven wheels together (N). Negative drives backwards.</summary>
        public readonly float Drive;

        /// <summary>Brake force, all wheels together (N).</summary>
        public readonly float Brake;

        /// <summary>Rolling resistance, all wheels together (N).</summary>
        public readonly float Rolling;

        /// <summary>A stand-in for engine speed, 0 (idle) to 1 (top speed), for sound.</summary>
        public readonly float Rpm;

        public DriveOutput(float drive, float brake, float rolling, float rpm)
        {
            Drive = drive;
            Brake = brake;
            Rolling = rolling;
            Rpm = rpm;
        }
    }

    /// <summary>
    /// Turns the throttle into engine and brake force. Throttle against the direction of travel brakes; once the vehicle has
    /// all but stopped it drives the other way. The engine force falls off towards top speed.
    /// </summary>
    public static class Drivetrain
    {
        /// <summary>Below this speed (m/s) a throttle against the motion drives instead of braking.</summary>
        public const float StopSpeed = 0.5f;

        public static DriveOutput Compute(float throttle, float forwardSpeed, float driveForce, float maxSpeed, float maxReverseSpeed,
            float brakeForce, float rollingResistance)
        {
            throttle = Mathf.Clamp(throttle, -1f, 1f);
            var drive = 0f;
            var brake = 0f;

            if (throttle > 0f && forwardSpeed > -StopSpeed)
                drive = driveForce * throttle * Falloff(forwardSpeed, maxSpeed);
            else if (throttle < 0f && forwardSpeed < StopSpeed)
                drive = driveForce * throttle * Falloff(-forwardSpeed, maxReverseSpeed);
            else if (throttle != 0f)
                brake = brakeForce * Mathf.Abs(throttle);

            var top = forwardSpeed >= 0f ? maxSpeed : maxReverseSpeed;
            var rpm = Mathf.Clamp01(0.8f * Mathf.Abs(forwardSpeed) / top + 0.2f * Mathf.Abs(throttle));
            return new DriveOutput(drive, brake, drive == 0f ? rollingResistance : 0f, rpm);
        }

        /// <summary>Share of the engine force left at this speed: 1 at standstill, 0 at top speed.</summary>
        public static float Falloff(float speed, float maxSpeed)
        {
            if (speed <= 0f) return 1f;
            var ratio = speed / maxSpeed;
            return Mathf.Clamp01(1f - ratio * ratio);
        }
    }
}
