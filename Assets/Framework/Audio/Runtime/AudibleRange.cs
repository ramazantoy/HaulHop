namespace AF.Audio
{
    /// <summary>
    /// When a positioned loop holds a voice: it gets one inside its range and keeps it until it is a margin beyond the range, so
    /// a source on the edge does not switch on and off.
    /// </summary>
    internal static class AudibleRange
    {
        public static bool Next(bool wasAudible, float distance, float range, float hysteresis)
        {
            var margin = wasAudible && hysteresis > 0f ? hysteresis : 0f;
            return distance <= range + margin;
        }
    }
}
