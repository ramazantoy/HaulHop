using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A wall across the road with a gate in the middle and a low tunnel at the side; the lever plate lies behind it.</summary>
    internal static class GateTunnelShape
    {
        private const float Padding = 4f;

        internal static void Build(GateTunnelSettings s, StationBuilder b)
        {
            b.Floor(0f, s.Length);
            var openings = new[]
            {
                new WallOpening(0f, s.GateWidth, s.GateHeight),
                new WallOpening(s.TunnelX, s.TunnelWidth, s.TunnelHeight),
            };
            b.Wall(s.WallZ, s.WallThickness, s.WallHeight, openings, CourseSurface.RockMid);
            b.Marker(MarkerKind.Gate, 0f, s.WallZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.WallThickness));
            b.Marker(MarkerKind.Lever, s.LeverX, s.WallZ + s.WallThickness + s.LeverDistance, s.LeverRadius);
            b.Checkpoints();
        }

        internal static float RequiredLength(GateTunnelSettings s) =>
            s.WallZ + s.WallThickness + s.LeverDistance + s.LeverRadius + Padding;
    }
}
