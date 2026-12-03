namespace HaulHop.Vehicles
{
    /// <summary>What the driver asks of the vehicle.</summary>
    public readonly struct VehicleControls
    {
        /// <summary>A vehicle nobody drives: every brake on.</summary>
        public static readonly VehicleControls Parked = new VehicleControls(0f, 0f, true, false, false, true);

        /// <summary>-1 (brake, then reverse) to 1 (full throttle).</summary>
        public readonly float Throttle;

        /// <summary>-1 (left) to 1 (right).</summary>
        public readonly float Steer;

        public readonly bool Handbrake;

        /// <summary>Jump was pressed since the last read.</summary>
        public readonly bool Jump;

        /// <summary>Nitro is held.</summary>
        public readonly bool Nitro;

        /// <summary>Every wheel brakes fully.</summary>
        public readonly bool Park;

        public VehicleControls(float throttle, float steer, bool handbrake, bool jump, bool nitro, bool park = false)
        {
            Throttle = throttle;
            Steer = steer;
            Handbrake = handbrake;
            Jump = jump;
            Nitro = nitro;
            Park = park;
        }
    }
}
