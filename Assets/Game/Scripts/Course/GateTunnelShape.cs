using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A wall across the road with a gate in the middle and a low tunnel at the side; the lever plate lies behind it. Solved,
    /// the gate stands open.
    /// </summary>
    internal static class GateTunnelShape
    {
        private const float Padding = 4f;
        private const float MidpointSetback = 3f;
        private const float TruckMidpointX = -6f;
        private const float BuggyMidpointInset = 5f;

        internal static void Build(GateTunnelSettings s, StationBuilder b)
        {
            b.Floor(0f, s.Length);
            var gate = new WallOpening(0f, s.GateWidth, s.GateHeight);
            var openings = new[] { gate, new WallOpening(s.TunnelX, s.TunnelWidth, s.TunnelHeight) };
            b.Wall(s.WallZ, s.WallThickness, s.WallHeight, openings, CourseSurface.RockMid);
            if (!b.Solved) b.Door(s.WallZ, s.WallThickness, gate);
            b.Marker(MarkerKind.Gate, 0f, s.WallZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.WallThickness));
            b.Marker(MarkerKind.Lever, s.LeverX, s.WallZ + s.WallThickness + s.LeverDistance, s.LeverRadius);
            b.Checkpoints();

            var behind = s.WallZ + s.WallThickness + MidpointSetback;
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, behind, 3f);
            b.Marker(MarkerKind.MidpointBuggy, s.TunnelX - BuggyMidpointInset, behind, 2f);
        }

        internal static float RequiredLength(GateTunnelSettings s) =>
            s.WallZ + s.WallThickness + s.LeverDistance + s.LeverRadius + Padding;
    }
}
