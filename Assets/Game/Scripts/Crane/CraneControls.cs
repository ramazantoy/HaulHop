namespace HaulHop.Crane
{
    /// <summary>What the operator asks of the crane.</summary>
    public readonly struct CraneControls
    {
        /// <summary>A crane nobody operates: it holds its pose, and its magnet stays as it is.</summary>
        public static readonly CraneControls Idle = default;

        /// <summary>-1 (turn left) to 1 (turn right).</summary>
        public readonly float Yaw;

        /// <summary>-1 (lower the boom) to 1 (raise it).</summary>
        public readonly float Boom;

        /// <summary>-1 (pay out the cable) to 1 (reel it in, which lifts the load).</summary>
        public readonly float Winch;

        /// <summary>The magnet button was pressed since the last read.</summary>
        public readonly bool ToggleMagnet;

        public CraneControls(float yaw, float boom, float winch, bool toggleMagnet)
        {
            Yaw = yaw;
            Boom = boom;
            Winch = winch;
            ToggleMagnet = toggleMagnet;
        }
    }
}
