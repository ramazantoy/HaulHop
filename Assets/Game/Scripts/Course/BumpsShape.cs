namespace HaulHop.Course
{
    /// <summary>A flat road with a row of bumps, each a rise and a fall.</summary>
    internal static class BumpsShape
    {
        private const float FirstBumpZ = 10f;
        private const float Padding = 6f;
        private const float SlabThickness = 0.5f;

        internal static void Build(BumpsSettings s, StationBuilder b)
        {
            b.Floor(0f, s.Length);
            for (var i = 0; i < s.BumpCount; i++)
            {
                var start = FirstBumpZ + i * s.BumpSpacing;
                b.Slope(start, 0f, start + s.BumpRun, s.BumpHeight, -b.HalfWidth, b.HalfWidth, SlabThickness, CourseSurface.RockLight);
                b.Slope(start + s.BumpRun, s.BumpHeight, start + 2f * s.BumpRun, 0f, -b.HalfWidth, b.HalfWidth, SlabThickness, CourseSurface.RockLight);
            }
            b.Checkpoints();
        }

        internal static float RequiredLength(BumpsSettings s) =>
            FirstBumpZ + (s.BumpCount - 1) * s.BumpSpacing + 2f * s.BumpRun + Padding;
    }
}
