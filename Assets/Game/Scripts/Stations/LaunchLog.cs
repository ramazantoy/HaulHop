using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// What became of the last launch: how high the body got and where it first came down. For the debug lines. A body that is
    /// still touching what threw it, or grazes it as it rises, has not landed: it has to be in the air for a while first.
    /// </summary>
    public sealed class LaunchLog
    {
        /// <summary>A body that touches the ground again sooner than this after the launch has not flown (s).</summary>
        private const float MinFlightSeconds = 0.6f;

        private float _seconds;

        public bool Flying { get; private set; }
        public bool HasLanded { get; private set; }
        public bool HasLaunched { get; private set; }
        public Vector3 Start { get; private set; }
        public Vector3 Landed { get; private set; }

        /// <summary>How high above where it left the body got (m).</summary>
        public float Peak { get; private set; }

        public void Begin(Vector3 start)
        {
            Flying = true;
            HasLaunched = true;
            HasLanded = false;
            Start = start;
            Peak = 0f;
            _seconds = 0f;
        }

        /// <summary>Once per physics step: where the body is and whether it stands on the ground.</summary>
        public void Observe(Vector3 position, bool grounded, float deltaTime)
        {
            if (!Flying) return;
            _seconds += deltaTime;
            Peak = Mathf.Max(Peak, position.y - Start.y);
            if (!grounded || _seconds < MinFlightSeconds) return;
            Landed = position;
            HasLanded = true;
            Flying = false;
        }
    }
}
