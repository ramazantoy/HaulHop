namespace HaulHop.Vehicles
{
    /// <summary>
    /// What a vehicle is doing, for the debug display now and for engine, skid and impact sounds later.
    /// </summary>
    public readonly struct VehicleTelemetry
    {
        /// <summary>Speed along the vehicle (m/s); negative in reverse.</summary>
        public readonly float Speed;

        /// <summary>Engine speed stand-in, 0 to 1.</summary>
        public readonly float Rpm;

        public readonly float Throttle;

        /// <summary>Steering angle (degrees).</summary>
        public readonly float SteerAngle;

        public readonly int GroundedWheels;

        /// <summary>Speed change of the last hit (m/s).</summary>
        public readonly float LastImpact;

        /// <summary>Downward speed of the last landing (m/s).</summary>
        public readonly float LastLanding;

        /// <summary>Nitro left, 0 to 1; -1 without nitro.</summary>
        public readonly float Nitro;

        public readonly bool Boosting;

        public VehicleTelemetry(float speed, float rpm, float throttle, float steerAngle, int groundedWheels, float lastImpact,
            float lastLanding, float nitro, bool boosting)
        {
            Speed = speed;
            Rpm = rpm;
            Throttle = throttle;
            SteerAngle = steerAngle;
            GroundedWheels = groundedWheels;
            LastImpact = lastImpact;
            LastLanding = lastLanding;
            Nitro = nitro;
            Boosting = boosting;
        }
    }
}
