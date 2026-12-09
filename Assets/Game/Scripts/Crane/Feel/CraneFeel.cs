namespace HaulHop.Crane
{
    /// <summary>What the crane is doing right now, as sound and effects need it.</summary>
    public readonly struct CraneFeel
    {
        /// <summary>How hard the turret turns or the boom rises, 0 (still) to 1 (full rate).</summary>
        public readonly float Hydraulic;

        /// <summary>How fast the cable runs, 0 to 1.</summary>
        public readonly float Winch;

        /// <summary>The cable is being reeled in (shorter), not paid out.</summary>
        public readonly bool Reeling;

        public readonly bool MagnetOn;

        /// <summary>The magnet holds something.</summary>
        public readonly bool Holding;

        /// <summary>The magnet went on this step.</summary>
        public readonly bool SwitchedOn;

        /// <summary>The magnet went off this step.</summary>
        public readonly bool SwitchedOff;

        /// <summary>It took hold of something this step.</summary>
        public readonly bool Gripped;

        /// <summary>It let go of something this step.</summary>
        public readonly bool Released;

        public CraneFeel(float hydraulic, float winch, bool reeling, bool magnetOn, bool holding, bool switchedOn, bool switchedOff, bool gripped,
            bool released)
        {
            Hydraulic = hydraulic;
            Winch = winch;
            Reeling = reeling;
            MagnetOn = magnetOn;
            Holding = holding;
            SwitchedOn = switchedOn;
            SwitchedOff = switchedOff;
            Gripped = gripped;
            Released = released;
        }
    }
}
