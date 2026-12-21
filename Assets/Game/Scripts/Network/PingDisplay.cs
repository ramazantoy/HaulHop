using System;

namespace HaulHop.Network
{
    /// <summary>How playable a round trip time is.</summary>
    public enum PingBand
    {
        Good,
        Fair,
        Poor,
    }

    /// <summary>The round trip time as the player sees it: whole milliseconds and how playable that is.</summary>
    public readonly struct PingReading
    {
        public PingReading(int ms, PingBand band, bool hasSample)
        {
            Ms = ms;
            Band = band;
            HasSample = hasSample;
        }

        public int Ms { get; }
        public PingBand Band { get; }

        /// <summary>False until the first ping has come back.</summary>
        public bool HasSample { get; }
    }

    /// <summary>Turns a measured round trip time into what the ping display shows.</summary>
    public static class PingDisplay
    {
        /// <summary>
        /// A time of zero or less is no sample yet. The whole milliseconds decide the band: below <paramref name="fairMs"/> is good,
        /// below <paramref name="poorMs"/> fair, anything above poor.
        /// </summary>
        public static PingReading Of(double rttSeconds, int fairMs, int poorMs)
        {
            if (rttSeconds <= 0.0)
                return new PingReading(0, PingBand.Good, false);
            var ms = (int)Math.Round(rttSeconds * 1000.0);
            var band = ms < fairMs ? PingBand.Good : ms < poorMs ? PingBand.Fair : PingBand.Poor;
            return new PingReading(ms, band, true);
        }
    }
}
