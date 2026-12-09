namespace HaulHop.Vehicles
{
    /// <summary>
    /// What the sounds and effects of a vehicle are driven by, and all they know of it. On the machine that runs the physics it
    /// comes from the physics; on one that only shows the vehicle, from what the network carries. Nothing here tells the two apart.
    /// </summary>
    public readonly struct VehicleFeel
    {
        /// <summary>Speed along the vehicle (m/s); negative in reverse.</summary>
        public readonly float Speed;

        /// <summary>The driver's throttle, -1 to 1.</summary>
        public readonly float Throttle;

        /// <summary>Engine speed stand-in, 0 to 1.</summary>
        public readonly float Rpm;

        /// <summary>The worst tyre slip of the wheels on the ground, 0 to 1.</summary>
        public readonly float Skid;

        /// <summary>Bit i is set while wheel i touches the ground.</summary>
        public readonly uint GroundedMask;

        public readonly bool Boosting;

        /// <summary>Nitro left, 0 to 1; -1 without nitro.</summary>
        public readonly float Nitro;

        /// <summary>Held still by its seat (the driver is away or paused): the engine idles and the tyres stay quiet.</summary>
        public readonly bool Parked;

        /// <summary>Counts of jumps, landings and hits (<see cref="FeelCounter"/>).</summary>
        public readonly int JumpCount;
        public readonly int LandingCount;
        public readonly int ImpactCount;

        /// <summary>Downward speed of the last landing (m/s).</summary>
        public readonly float LandingSpeed;

        /// <summary>Speed change of the last hit (m/s).</summary>
        public readonly float ImpactSpeed;

        public VehicleFeel(float speed, float throttle, float rpm, float skid, uint groundedMask, bool boosting, float nitro, bool parked,
            int jumpCount, int landingCount, float landingSpeed, int impactCount, float impactSpeed)
        {
            Speed = speed;
            Throttle = throttle;
            Rpm = rpm;
            Skid = skid;
            GroundedMask = groundedMask;
            Boosting = boosting;
            Nitro = nitro;
            Parked = parked;
            JumpCount = jumpCount;
            LandingCount = landingCount;
            LandingSpeed = landingSpeed;
            ImpactCount = impactCount;
            ImpactSpeed = impactSpeed;
        }

        /// <summary>The same with another throttle and engine speed.</summary>
        public VehicleFeel WithDrive(float throttle, float rpm) => new VehicleFeel(Speed, throttle, rpm, Skid, GroundedMask, Boosting, Nitro, Parked,
            JumpCount, LandingCount, LandingSpeed, ImpactCount, ImpactSpeed);

        /// <summary>Standing still with the engine idling: no throttle, no slip, no boost, held by its seat. The counts stay.</summary>
        public VehicleFeel Idling() => new VehicleFeel(0f, 0f, 0f, 0f, GroundedMask, false, Nitro, true, JumpCount, LandingCount, LandingSpeed,
            ImpactCount, ImpactSpeed);

        public bool IsGrounded(int wheel) => (GroundedMask & (1u << wheel)) != 0;

        public bool AnyGrounded => GroundedMask != 0;
    }
}
