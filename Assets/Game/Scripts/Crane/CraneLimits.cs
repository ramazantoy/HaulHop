namespace HaulHop.Crane
{
    /// <summary>How fast the crane moves and how far.</summary>
    public readonly struct CraneLimits
    {
        /// <summary>Turret turn rate (degrees/s).</summary>
        public readonly float YawRate;

        /// <summary>Boom rise rate (degrees/s).</summary>
        public readonly float BoomRate;

        /// <summary>Cable speed (m/s).</summary>
        public readonly float WinchRate;

        public readonly float MinPitch;
        public readonly float MaxPitch;
        public readonly float MinCable;
        public readonly float MaxCable;

        public CraneLimits(float yawRate, float boomRate, float winchRate, float minPitch, float maxPitch, float minCable, float maxCable)
        {
            YawRate = yawRate;
            BoomRate = boomRate;
            WinchRate = winchRate;
            MinPitch = minPitch;
            MaxPitch = maxPitch;
            MinCable = minCable;
            MaxCable = maxCable;
        }

        /// <summary>The crane folded for driving: straight ahead, boom low, cable in, magnet off.</summary>
        public CraneState Folded => new CraneState(0f, MinPitch, MinCable, false);
    }
}
