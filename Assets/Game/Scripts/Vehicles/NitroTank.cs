using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// The buggy's nitro: drains while boosting, refills after a short pause. A boost needs a minimum to start, so a nearly
    /// empty tank does not stutter on and off; once going it runs until the tank is empty or the button is let go.
    /// </summary>
    public sealed class NitroTank
    {
        private readonly float _duration;
        private readonly float _refill;
        private readonly float _refillDelay;
        private readonly float _minToStart;
        private float _sinceBoost;

        public NitroTank(float duration, float refill, float refillDelay, float minToStart)
        {
            _duration = duration;
            _refill = refill;
            _refillDelay = refillDelay;
            _minToStart = minToStart;
        }

        /// <summary>0 (empty) to 1 (full).</summary>
        public float Amount { get; private set; } = 1f;

        public bool Boosting { get; private set; }

        /// <summary>Advances the tank; returns whether it boosts this step.</summary>
        public bool Tick(bool wantsBoost, float deltaTime)
        {
            var canBoost = Boosting ? Amount > 0f : Amount >= _minToStart;
            Boosting = wantsBoost && canBoost;
            if (Boosting)
            {
                Amount = Mathf.Max(0f, Amount - deltaTime / _duration);
                _sinceBoost = 0f;
            }
            else
            {
                _sinceBoost += deltaTime;
                if (_sinceBoost >= _refillDelay) Amount = Mathf.Min(1f, Amount + deltaTime / _refill);
            }
            return Boosting;
        }
    }
}
