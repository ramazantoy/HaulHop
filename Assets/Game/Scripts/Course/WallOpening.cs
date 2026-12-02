namespace HaulHop.Course
{
    /// <summary>A gap in a wall across the road: a gate or a tunnel. The wall closes again above <see cref="Height"/>.</summary>
    internal readonly struct WallOpening
    {
        internal WallOpening(float centerX, float width, float height)
        {
            Left = centerX - width * 0.5f;
            Right = centerX + width * 0.5f;
            Height = height;
        }

        internal float Left { get; }
        internal float Right { get; }
        internal float Height { get; }
    }
}
