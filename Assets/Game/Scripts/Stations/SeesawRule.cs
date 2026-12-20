using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// A seesaw's tip, from 0 (at rest, the low end where the buggy waits) to 1 (tipped). A crate that lies on the high end for a
    /// moment tips it; once the crate is gone for a while it goes back, so it can be tried again. The step on which a board that
    /// lay at rest begins to tip is the launch.
    /// </summary>
    public struct SeesawRule
    {
        private float _tip;
        private float _crateSeconds;
        private float _awaySeconds;

        /// <summary>From 0 (at rest) to 1 (tipped).</summary>
        public float Tip => _tip;

        /// <summary>One step. True on the step that begins a tip from rest: the buggy on the low end is thrown now.</summary>
        public bool Step(bool crateOnHighEnd, float deltaTime, float settleSeconds, float holdSeconds, float flipSeconds, float returnSeconds)
        {
            if (crateOnHighEnd)
            {
                _crateSeconds += deltaTime;
                _awaySeconds = 0f;
            }
            else
            {
                _crateSeconds = 0f;
                _awaySeconds += deltaTime;
            }

            var wasAtRest = _tip <= 0f;
            // A board that has begun to tip carries on while the crate is there; one at rest waits for the crate to settle.
            if (crateOnHighEnd && (!wasAtRest || _crateSeconds >= settleSeconds))
            {
                _tip = Mathf.MoveTowards(_tip, 1f, Rate(deltaTime, flipSeconds));
            }
            else if (!crateOnHighEnd && _awaySeconds >= holdSeconds)
            {
                _tip = Mathf.MoveTowards(_tip, 0f, Rate(deltaTime, returnSeconds));
            }
            return wasAtRest && _tip > 0f;
        }

        private static float Rate(float deltaTime, float seconds) => seconds > 0f ? deltaTime / seconds : 1f;
    }
}
