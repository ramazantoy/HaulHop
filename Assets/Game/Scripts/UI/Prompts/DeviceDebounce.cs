namespace HaulHop.UI
{
    /// <summary>
    /// Passes a changed value on only after it has stayed the same for a while, so a device that flickers (a pad's noise, an emulated
    /// mouse beside a real pad) does not make the prompts jump between two sets.
    /// </summary>
    internal sealed class DeviceDebounce<T> where T : class
    {
        private readonly float _holdSeconds;
        private T _pending;
        private bool _hasPending;
        private float _since;

        public DeviceDebounce(float holdSeconds, T initial)
        {
            _holdSeconds = holdSeconds;
            Stable = initial;
        }

        /// <summary>The value that has held long enough.</summary>
        public T Stable { get; private set; }

        /// <summary>Feeds what is observed now; returns the stable value.</summary>
        public T Update(T observed, float now)
        {
            if (ReferenceEquals(observed, Stable))
            {
                _hasPending = false;
                return Stable;
            }

            if (!_hasPending || !ReferenceEquals(observed, _pending))
            {
                _pending = observed;
                _hasPending = true;
                _since = now;
            }

            if (now - _since >= _holdSeconds)
            {
                Stable = observed;
                _hasPending = false;
            }

            return Stable;
        }
    }
}
