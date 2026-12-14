namespace HaulHop.Cargo
{
    /// <summary>How close a plank let go of has to be to its seat to be taken into it.</summary>
    public readonly struct SeatCapture
    {
        public SeatCapture(float along, float across, float yaw)
        {
            Along = along;
            Across = across;
            Yaw = yaw;
        }

        /// <summary>Along the plank's length (m).</summary>
        public float Along { get; }

        /// <summary>Across it (m).</summary>
        public float Across { get; }

        /// <summary>Off its heading (degrees); a plank turned end for end is not off.</summary>
        public float Yaw { get; }
    }
}
