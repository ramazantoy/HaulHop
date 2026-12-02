using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>The last stretch: two plates and a wall that closes the road.</summary>
    internal static class FinishShape
    {
        private const float Padding = 6f;
        private const float EndWallThickness = 2f;

        internal static void Build(FinishSettings s, StationBuilder b)
        {
            b.Floor(0f, s.Length);
            b.Block(PieceKind.Wall, CourseSurface.RockMid,
                new Vector3(-b.HalfWidth, 0f, s.Length), new Vector3(b.HalfWidth, s.EndWallHeight, s.Length + EndWallThickness));
            b.Marker(MarkerKind.PlateTruck, s.TruckPlateX, s.PlateZ, s.TruckPlateRadius);
            b.Marker(MarkerKind.PlateBuggy, s.BuggyPlateX, s.PlateZ, s.BuggyPlateRadius);
            b.Checkpoints();
        }

        internal static float RequiredLength(FinishSettings s) =>
            s.PlateZ + Math.Max(s.TruckPlateRadius, s.BuggyPlateRadius) + Padding;
    }
}
