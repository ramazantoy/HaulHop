namespace HaulHop.Stations
{
    /// <summary>
    /// The course ends when both vehicles stand on their finish plates at once and stay there for a moment. Either one leaving
    /// starts the wait over; once the course has ended it stays ended.
    /// </summary>
    public sealed class FinishRule
    {
        private readonly float _holdSeconds;
        private float _held;

        /// <param name="holdSeconds">How long both must stand on the plates (s); a bounce over a plate does not end the course.</param>
        public FinishRule(float holdSeconds) => _holdSeconds = holdSeconds;

        public bool Finished { get; private set; }

        public bool Step(bool truckOn, bool buggyOn, float deltaSeconds)
        {
            if (Finished) return true;
            if (truckOn && buggyOn)
            {
                _held += deltaSeconds;
                Finished = _held >= _holdSeconds;
            }
            else
            {
                _held = 0f;
            }

            return Finished;
        }
    }
}
