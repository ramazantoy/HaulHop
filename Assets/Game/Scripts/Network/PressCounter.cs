namespace HaulHop.Network
{
    /// <summary>
    /// Button presses sent as a running count rather than as an event: a lost packet loses nothing, because the next one
    /// carries the same count, and a repeated packet presses nothing twice.
    /// </summary>
    public static class PressCounter
    {
        /// <summary>A difference this large or larger is an older count, not new presses.</summary>
        private const int Half = 128;

        public static byte Press(byte count) => unchecked((byte)(count + 1));

        /// <summary>How many presses happened between the two counts.</summary>
        public static int Since(byte previous, byte current)
        {
            var presses = unchecked((byte)(current - previous));
            return presses < Half ? presses : 0;
        }
    }
}
