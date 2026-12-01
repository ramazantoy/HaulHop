namespace HaulHop.Menu
{
    /// <summary>The credits roll: how far the text has moved up, wrapping to the start once it has gone past the end.</summary>
    internal static class CreditsScroll
    {
        /// <param name="position">Pixels scrolled so far.</param>
        /// <param name="seconds">Real time since the last step.</param>
        /// <param name="speed">Pixels per second.</param>
        /// <param name="max">The furthest the view can scroll; zero or less while it has no layout yet.</param>
        public static float Advance(float position, float seconds, float speed, float max)
        {
            if (max <= 0f)
                return 0f;
            var next = position + speed * seconds;
            return next >= max ? 0f : next;
        }
    }
}
