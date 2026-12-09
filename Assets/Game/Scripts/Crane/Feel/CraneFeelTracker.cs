using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// Turns the crane's state, frame after frame, into <see cref="CraneFeel"/>: speeds from how far each part moved since the
    /// last step, and one-time events from what changed. It works on the state alone, so it serves the machine that simulates the
    /// crane and one that only shows it alike.
    /// </summary>
    public sealed class CraneFeelTracker
    {
        private CraneState _last;
        private bool _lastHolding;
        private bool _primed;

        /// <summary>One step. The first call only learns the starting state: no movement, no events.</summary>
        public CraneFeel Step(in CraneState state, bool holding, in CraneLimits limits, float deltaTime)
        {
            var first = !_primed;
            var hydraulic = 0f;
            var winch = 0f;
            var reeling = false;
            var switchedOn = false;
            var switchedOff = false;
            var gripped = false;
            var released = false;

            if (!first)
            {
                if (deltaTime > 0f)
                {
                    var yaw = Rate(Mathf.Abs(Mathf.DeltaAngle(_last.Yaw, state.Yaw)), limits.YawRate, deltaTime);
                    var boom = Rate(Mathf.Abs(state.Pitch - _last.Pitch), limits.BoomRate, deltaTime);
                    hydraulic = Mathf.Max(yaw, boom);
                    winch = Rate(Mathf.Abs(state.CableLength - _last.CableLength), limits.WinchRate, deltaTime);
                    reeling = state.CableLength < _last.CableLength;
                }
                switchedOn = state.MagnetOn && !_last.MagnetOn;
                switchedOff = !state.MagnetOn && _last.MagnetOn;
                gripped = holding && !_lastHolding;
                released = !holding && _lastHolding;
            }

            _last = state;
            _lastHolding = holding;
            _primed = true;
            return new CraneFeel(hydraulic, winch, reeling, state.MagnetOn, holding, switchedOn, switchedOff, gripped, released);
        }

        private static float Rate(float moved, float rate, float deltaTime) => rate <= 0f ? 0f : Mathf.Clamp01(moved / deltaTime / rate);
    }
}
