namespace HaulHop.Vehicles
{
    /// <summary>One wheel as the debug display (and later the skid sound) sees it.</summary>
    public readonly struct WheelState
    {
        public readonly bool Grounded;

        /// <summary>0 (fully extended) to 1 (fully compressed).</summary>
        public readonly float Compression;

        /// <summary>The WheelCollider's slip along the wheel: positive spins, negative locks.</summary>
        public readonly float ForwardSlip;

        /// <summary>The WheelCollider's slip across the wheel.</summary>
        public readonly float SideSlip;

        /// <summary>Suspension force (N).</summary>
        public readonly float Load;

        public WheelState(bool grounded, float compression, float forwardSlip, float sideSlip, float load)
        {
            Grounded = grounded;
            Compression = compression;
            ForwardSlip = forwardSlip;
            SideSlip = sideSlip;
            Load = load;
        }
    }
}
