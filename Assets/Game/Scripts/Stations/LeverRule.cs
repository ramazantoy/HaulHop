namespace HaulHop.Stations
{
    /// <summary>
    /// A lever the buggy pulls by driving into it: every time it comes onto the lever the lever changes over, and it has to leave
    /// before it can pull it back. A buggy that bounces on the spot counts once, as the hold makes it one stay.
    /// </summary>
    public struct LeverRule
    {
        private SwitchHold _hold;
        private bool _was;
        private bool _on;

        public bool On => _on;

        /// <summary>Whether the lever is pulled at this time, given whether the buggy is on it now.</summary>
        public bool Step(bool pressed, float now, float holdSeconds)
        {
            var held = _hold.Step(pressed, now, holdSeconds);
            if (held && !_was) _on = !_on;
            _was = held;
            return _on;
        }
    }
}
