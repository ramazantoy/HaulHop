using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A seesaw in the road, a ledge at the side that the buggy gets flung onto, and a second chasm for the drawbridge.</summary>
    internal static class CatapultShape
    {
        private const float LandingLength = 8f;
        private const float SeesawThickness = 0.4f;
        private const float CrateSize = 1.6f;
        private const float CrateSetback = 4f;
        private const float TargetSetback = 4f;
        private const float TargetHeight = 1.4f;
        private const float LeverSetback = 4f;
        private const float BridgeWidth = 8f;
        private const float BridgeThickness = 0.5f;
        private const float BridgeOverlap = 2f;

        internal static void Build(CatapultSettings s, StationBuilder b)
        {
            b.Floor(0f, s.GapZ);
            b.Cut(s.GapZ, s.GapZ + s.GapWidth, s.GapDepth, s.GapDepth * 0.85f);
            b.Floor(s.GapZ + s.GapWidth, s.Length);

            b.Floor(s.LedgeZ0, s.LedgeZ1, -b.HalfWidth, s.LedgeInnerX, s.LedgeHeight);
            b.Fill(s.LedgeZ0, s.LedgeZ1, -b.HalfWidth, s.LedgeInnerX, -StationBuilder.FloorThickness, s.LedgeHeight - StationBuilder.FloorThickness);

            b.Marker(MarkerKind.Seesaw, 0f, s.SeesawZ, 0f, new Vector3(s.SeesawWidth, SeesawThickness, s.SeesawLength));
            b.Marker(MarkerKind.Crate, 0f, s.SeesawZ - CrateSetback, 0f, Vector3.one * CrateSize);
            b.Marker(MarkerKind.LaunchTarget, (-b.HalfWidth + s.LedgeInnerX) * 0.5f, s.LedgeZ0 + TargetSetback, 1.5f, default, s.LedgeHeight + TargetHeight);
            b.Marker(MarkerKind.Lever, s.LeverX, s.LedgeZ1 - LeverSetback, s.LeverRadius, default, s.LedgeHeight);
            b.Marker(MarkerKind.Bridge, 0f, s.GapZ + s.GapWidth * 0.5f, 0f, new Vector3(BridgeWidth, BridgeThickness, s.GapWidth + BridgeOverlap));
            b.Checkpoints();
        }

        internal static float RequiredLength(CatapultSettings s) => Mathf.Max(s.GapZ + s.GapWidth + LandingLength, s.LedgeZ1 + LandingLength);
    }
}
