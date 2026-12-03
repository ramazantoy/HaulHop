namespace HaulHop.Vehicles
{
    /// <summary>What the body asks of the wheels this physics step.</summary>
    public readonly struct WheelCommand
    {
        /// <summary>Angle of the steering wheels (degrees).</summary>
        public readonly float SteerAngle;

        /// <summary>Engine force, all driven wheels together (N).</summary>
        public readonly float Drive;

        /// <summary>Brake force, all wheels together (N).</summary>
        public readonly float Brake;

        /// <summary>Rolling resistance, all wheels together (N).</summary>
        public readonly float Rolling;

        public readonly bool Handbrake;

        /// <summary>Every wheel locked.</summary>
        public readonly bool Park;

        public WheelCommand(float steerAngle, float drive, float brake, float rolling, bool handbrake, bool park)
        {
            SteerAngle = steerAngle;
            Drive = drive;
            Brake = brake;
            Rolling = rolling;
            Handbrake = handbrake;
            Park = park;
        }
    }
}
