using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>
    /// How much a held load shakes against the magnet as drawn. The grip is rigid, so the load's place seen from the magnet
    /// should not change at all: any change between two frames is the picture's fault.
    /// </summary>
    public sealed class HangSteadiness
    {
        private readonly float[] _steps;
        private Vector3 _last;
        private bool _hasLast;
        private int _next;

        /// <summary><paramref name="window"/>: how many frames the worst step is taken over.</summary>
        public HangSteadiness(int window) => _steps = new float[window];

        /// <summary>The largest change between two frames within the window (m).</summary>
        public float Worst
        {
            get
            {
                var worst = 0f;
                foreach (var step in _steps) worst = Mathf.Max(worst, step);
                return worst;
            }
        }

        /// <summary>The load was let go: the next hold is measured from nothing.</summary>
        public void Clear()
        {
            System.Array.Clear(_steps, 0, _steps.Length);
            _hasLast = false;
            _next = 0;
        }

        /// <summary>This frame's place of the load in the magnet's space.</summary>
        public void Add(Vector3 offset)
        {
            if (_hasLast)
            {
                _steps[_next] = Vector3.Distance(offset, _last);
                _next = (_next + 1) % _steps.Length;
            }
            _last = offset;
            _hasLast = true;
        }
    }
}
