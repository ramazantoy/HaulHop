using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A wall with a wide and a narrow gate. The two plates lie in front of it and a crate waits by the heavy one.</summary>
    internal static class WeightGateShape
    {
        private const float Padding = 10f;
        private const float CrateX = -10.5f;
        private const float CrateDistance = 4f;
        private const float CrateSize = 1.6f;

        internal static void Build(WeightGateSettings s, StationBuilder b)
        {
            b.Floor(0f, s.Length);
            var openings = new[]
            {
                new WallOpening(s.TruckGateX, s.TruckGateWidth, s.TruckGateHeight),
                new WallOpening(s.BuggyGateX, s.BuggyGateWidth, s.BuggyGateHeight),
            };
            b.Wall(s.WallZ, s.WallThickness, s.WallHeight, openings, CourseSurface.RockMid);
            b.Marker(MarkerKind.Gate, s.TruckGateX, s.WallZ, 0f, new Vector3(s.TruckGateWidth, s.TruckGateHeight, s.WallThickness));
            b.Marker(MarkerKind.Gate, s.BuggyGateX, s.WallZ, 0f, new Vector3(s.BuggyGateWidth, s.BuggyGateHeight, s.WallThickness));
            b.Marker(MarkerKind.PlateTruck, s.HeavyPlateX, s.PlateZ, s.HeavyPlateRadius);
            b.Marker(MarkerKind.PlateBuggy, s.LightPlateX, s.PlateZ, s.LightPlateRadius);
            b.Marker(MarkerKind.Crate, CrateX, s.PlateZ - CrateDistance, 0f, Vector3.one * CrateSize);
            b.Checkpoints();
        }

        internal static float RequiredLength(WeightGateSettings s) => s.WallZ + s.WallThickness + Padding;
    }
}
