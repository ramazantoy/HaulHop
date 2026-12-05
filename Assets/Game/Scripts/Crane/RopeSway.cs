using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// The swing of a slack cable's middle: a point on a damped spring that follows the middle of the two ends and lags when
    /// they speed up or stop. A taut cable pulls the swing back to nothing. Drawing only.
    /// </summary>
    public sealed class RopeSway
    {
        /// <summary>Longer frames are treated as this long, so a hitch does not throw the rope.</summary>
        private const float MaxStep = 1f / 30f;

        private readonly float _stiffness;
        private readonly float _damping;
        private readonly float _tautReturn;
        private Vector3 _position;
        private Vector3 _velocity;
        private Vector3 _target;
        private bool _started;

        /// <param name="stiffness">Pull back to the middle (1/s²).</param>
        /// <param name="damping">How fast the swing dies (1/s).</param>
        /// <param name="tautReturn">How fast a taut cable loses its swing (1/s).</param>
        public RopeSway(float stiffness, float damping, float tautReturn)
        {
            _stiffness = stiffness;
            _damping = damping;
            _tautReturn = tautReturn;
        }

        /// <summary>Forgets the swing: the next step starts at rest.</summary>
        public void Reset() => _started = false;

        /// <summary>Advances the swing and returns how far the middle is off.</summary>
        /// <param name="middle">The middle between the two ends.</param>
        /// <param name="slack">0 (taut) to 1 (fully loose).</param>
        /// <param name="limit">The swing is never longer than this (m).</param>
        public Vector3 Step(Vector3 middle, float slack, float limit, float deltaTime)
        {
            var dt = Mathf.Min(deltaTime, MaxStep);
            if (!_started || dt <= 0f)
            {
                if (!_started)
                {
                    _position = middle;
                    _target = middle;
                    _velocity = Vector3.zero;
                    _started = true;
                }
                return _position - _target;
            }

            // Damped against the ends' own velocity: driving at a steady speed leaves no lag.
            var targetVelocity = (middle - _target) / dt;
            // The spring pulls to where the middle was when the point was last moved, so the two compare the same instant.
            _velocity += ((_target - _position) * _stiffness + (targetVelocity - _velocity) * _damping) * dt;
            _position += _velocity * dt;
            _target = middle;

            var offset = _position - middle;
            if (slack <= 0f) offset *= Mathf.Exp(-_tautReturn * dt);
            offset = Vector3.ClampMagnitude(offset, limit);
            _position = middle + offset;
            return offset;
        }
    }
}
