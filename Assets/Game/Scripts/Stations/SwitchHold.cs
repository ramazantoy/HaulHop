namespace HaulHop.Stations
{
    /// <summary>
    /// Keeps a switch on for a moment after the weight leaves it, so a buggy that bounces on its plate does not make the gate
    /// stutter.
    /// </summary>
    public struct SwitchHold
    {
        private float _until;

        /// <summary>Whether the switch is on at this time, given whether it is pressed now.</summary>
        public bool Step(bool pressed, float now, float holdSeconds)
        {
            if (pressed) _until = now + holdSeconds;
            return pressed || now < _until;
        }
    }
}
