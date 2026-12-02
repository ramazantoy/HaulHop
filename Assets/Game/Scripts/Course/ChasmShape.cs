using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A chasm across the road with a launch ramp before it. The planks wait on both sides of the ramp.</summary>
    internal static class ChasmShape
    {
        private const float LandingLength = 14f;
        private const float RampFill = 0.3f;
        private static readonly Vector3 PlankSize = new Vector3(2.3f, 0.36f, 11f);

        internal static void Build(ChasmSettings s, StationBuilder b)
        {
            b.Floor(0f, s.GapZ);
            b.Cut(s.GapZ, s.GapZ + s.GapWidth, s.GapDepth, s.GapDepth * 0.85f);
            b.Floor(s.GapZ + s.GapWidth, s.Length);

            var height = s.RampLength * Mathf.Tan(s.RampAngle * Mathf.Deg2Rad);
            b.Slope(s.GapZ - s.RampLength, 0f, s.GapZ, height, -s.RampWidth * 0.5f, s.RampWidth * 0.5f, height + RampFill, CourseSurface.Wood);

            var plankZ = s.GapZ - s.PlankDistance;
            b.Marker(MarkerKind.Plank, -s.PlankX, plankZ, 0f, PlankSize);
            b.Marker(MarkerKind.Plank, s.PlankX, plankZ, 0f, PlankSize);
            b.Checkpoints();
        }

        internal static float RequiredLength(ChasmSettings s) => s.GapZ + s.GapWidth + LandingLength;
    }
}
