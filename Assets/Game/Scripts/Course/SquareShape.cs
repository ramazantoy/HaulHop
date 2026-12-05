using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A flat square, or one with a ramp across its whole width from the entry floor to the raised floor.</summary>
    internal static class SquareShape
    {
        private const float MinLength = 20f;
        private const float Padding = 6f;

        internal static void Build(SquareSettings s, StationBuilder b)
        {
            if (Mathf.Approximately(s.Rise, 0f))
            {
                b.Floor(0f, s.Length);
            }
            else
            {
                var end = s.RampStart + s.RampLength;
                b.Ramp(s.RampStart, end, s.Rise);
                b.Floor(0f, s.RampStart);
                b.Slope(s.RampStart, 0f, end, s.Rise, -b.HalfWidth, b.HalfWidth, StationBuilder.FloorThickness, CourseSurface.Sand);
                b.Floor(end, s.Length);
            }
            b.Checkpoints();
        }

        internal static float RequiredLength(SquareSettings s) =>
            Mathf.Approximately(s.Rise, 0f) ? MinLength : s.RampStart + s.RampLength + Padding;
    }
}
