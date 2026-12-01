namespace HaulHop.Menu
{
    /// <summary>
    /// Whether a focus change should be heard. Focus the player moves is; focus that follows a screen opening, a press or a
    /// click is not, since that sound is already playing or nobody asked for the focus.
    /// </summary>
    internal sealed class UiSoundGate
    {
        private readonly float _silenceSeconds;
        private float _quietUntil;

        public UiSoundGate(float silenceSeconds, float now)
        {
            _silenceSeconds = silenceSeconds;
            Silence(now);
        }

        public void Silence(float now) => _quietUntil = now + _silenceSeconds;

        public bool AllowsFocus(float now) => now >= _quietUntil;
    }
}
