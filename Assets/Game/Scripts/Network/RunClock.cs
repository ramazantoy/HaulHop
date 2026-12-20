using System;

namespace HaulHop.Network
{
    /// <summary>The time of the run: it counts while the room runs, and stands still while it waits for a player and once it is finished.</summary>
    public sealed class RunClock
    {
        public float Elapsed { get; private set; }

        /// <summary>Takes up a saved time. Only a clock that has not counted yet accepts it; a negative or non-finite time is ignored.</summary>
        public void Resume(float elapsed)
        {
            if (Elapsed > 0f || float.IsNaN(elapsed) || float.IsInfinity(elapsed) || elapsed < 0f) return;
            Elapsed = elapsed;
        }

        public void Step(RoomPhase phase, float deltaSeconds)
        {
            if (phase == RoomPhase.Running) Elapsed += deltaSeconds;
        }
    }

    /// <summary>The run's time as the screen shows it: 1:05.3, or 1:02:05 from the hour.</summary>
    public static class RunTimeFormat
    {
        public static string Of(float seconds)
        {
            var total = Math.Max(0f, seconds);
            var whole = (int)total;
            var hours = whole / 3600;
            var minutes = whole / 60 % 60;
            var rest = whole % 60;
            if (hours > 0) return $"{hours}:{minutes:00}:{rest:00}";
            var tenths = (int)((total - whole) * 10f);
            return $"{minutes}:{rest:00}.{tenths}";
        }
    }
}
