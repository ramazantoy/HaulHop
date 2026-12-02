using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A ledge across the road. The crates wait at its foot, the truck's ramp is anchored beside them, the lever plate is on top.</summary>
    internal static class CrateStepShape
    {
        private const float Padding = 4f;
        private const float CrateRowX = -8f;
        private const float CrateGap = 0.8f;
        private const float CrateDistance = 8f;
        private const float RampX = 6f;

        internal static void Build(CrateStepSettings s, StationBuilder b)
        {
            b.Floor(0f, s.LedgeZ);
            b.Rise(s.LedgeZ, s.LedgeHeight);
            b.Floor(s.LedgeZ, s.Length);
            b.Fill(s.LedgeZ, s.Length, -b.HalfWidth, b.HalfWidth, -StationBuilder.FloorThickness, s.LedgeHeight - StationBuilder.FloorThickness);

            for (var i = 0; i < s.CrateCount; i++)
            {
                var x = CrateRowX + i * (s.CrateSize + CrateGap);
                b.Marker(MarkerKind.Crate, x, s.LedgeZ - CrateDistance, 0f, Vector3.one * s.CrateSize);
            }
            b.Marker(MarkerKind.TruckRamp, RampX, s.LedgeZ - s.RampLength * 0.5f, 0f, new Vector3(s.RampWidth, s.LedgeHeight, s.RampLength));
            b.Marker(MarkerKind.Lever, s.LeverX, s.LedgeZ + s.LeverDistance, s.LeverRadius);
            b.Checkpoints();
        }

        internal static float RequiredLength(CrateStepSettings s) => s.LedgeZ + s.LeverDistance + s.LeverRadius + Padding;
    }
}
