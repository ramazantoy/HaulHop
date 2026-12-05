namespace HaulHop.Crane
{
    /// <summary>Everything about the crane that is not left to physics.</summary>
    public readonly struct CraneState
    {
        /// <summary>The turret's turn from straight ahead (degrees, clockwise seen from above, -180 to 180).</summary>
        public readonly float Yaw;

        /// <summary>The boom's rise above level (degrees).</summary>
        public readonly float Pitch;

        /// <summary>How much cable is out below the boom's tip (m).</summary>
        public readonly float CableLength;

        public readonly bool MagnetOn;

        public CraneState(float yaw, float pitch, float cableLength, bool magnetOn)
        {
            Yaw = yaw;
            Pitch = pitch;
            CableLength = cableLength;
            MagnetOn = magnetOn;
        }
    }
}
