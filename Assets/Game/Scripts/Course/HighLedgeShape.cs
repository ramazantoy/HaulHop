using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A ledge along the left of the road up to a cliff across it, which it is level with. A gate wall closes the road beside
    /// the ledge. Solved, the gate stands open and two ramps stand in for the crane and the elevator.
    /// </summary>
    internal static class HighLedgeShape
    {
        private const float Padding = 2f;
        private const float MidpointSetback = 4f;
        private const float LedgeMidpointInset = 3f;
        private const float TruckMidpointX = -10f;
        private const float TopMidpointX = 6f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        /// <summary>The ledge reaches this far past the road into the canyon wall, which only starts to rise there (m).</summary>
        private const float WallBite = 2.5f;

        internal static void Build(HighLedgeSettings s, StationBuilder b)
        {
            var left = -b.HalfWidth;
            var inner = left + s.LedgeWidth;
            var middle = left + s.LedgeWidth * 0.5f;
            var top = s.CliffHeight;
            var outer = left - WallBite;

            b.Floor(0f, s.CliffZ);
            b.Rise(s.CliffZ, top);
            b.Floor(s.CliffZ, s.Length);
            b.Fill(s.CliffZ, s.Length, -b.HalfWidth, b.HalfWidth, -StationBuilder.FloorThickness, top - StationBuilder.FloorThickness);

            b.Floor(s.LedgeZ, s.CliffZ, outer, inner, top);
            b.Fill(s.LedgeZ, s.CliffZ, outer, inner, -StationBuilder.FloorThickness, top - StationBuilder.FloorThickness);

            var gate = new WallOpening(0f, s.GateWidth, s.GateHeight);
            b.Wall(s.GateZ, s.GateThickness, s.WallHeight, inner, b.HalfWidth, new[] { gate }, CourseSurface.RockMid);

            if (b.Solved)
            {
                b.Slope(s.GateBack, 0f, s.CliffZ, top, -s.TruckRampWidth * 0.5f, s.TruckRampWidth * 0.5f,
                    StationBuilder.FloorThickness, CourseSurface.Wood);
                b.Slope(s.BuggyRampZ, 0f, s.LedgeZ, top, outer, inner, StationBuilder.FloorThickness, CourseSurface.Wood);
            }
            else
            {
                b.Door(s.GateZ, s.GateThickness, gate);
            }

            b.Marker(MarkerKind.Gate, 0f, s.GateZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.GateThickness));
            b.Marker(MarkerKind.PlateBuggy, middle, s.PlateZ, s.PlateRadius, default, top);
            b.Marker(MarkerKind.Elevator, 0f, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength));
            b.Marker(MarkerKind.Lever, middle, s.LeverZ, s.LeverRadius);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.GateBack + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LedgeZ + LedgeMidpointInset, BuggyRadius, default, top);
            b.Marker(MarkerKind.MidpointTruck, -TopMidpointX, s.CliffZ + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, TopMidpointX, s.CliffZ + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(HighLedgeSettings s) => s.LeverZ + s.LeverRadius + Padding;
    }
}
