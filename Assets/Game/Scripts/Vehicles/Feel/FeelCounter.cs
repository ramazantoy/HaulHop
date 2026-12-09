namespace HaulHop.Vehicles
{
    /// <summary>
    /// Counts the events that sounds and effects answer (a jump, a landing, a hit) in three bits. A count that moved means the
    /// event happened; it also survives a lost network packet, where an event flag would be gone.
    /// </summary>
    public static class FeelCounter
    {
        public const int Mask = 7;

        public static int Next(int counter) => (counter + 1) & Mask;

        /// <summary>True when the count moved since <paramref name="previous"/>, including past the wrap.</summary>
        public static bool Happened(int previous, int current) => (previous & Mask) != (current & Mask);
    }
}
