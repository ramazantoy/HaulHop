using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A ledge along the left of the road, flat where the crane sets the buggy down and then climbing to the cliff across the road,
    /// which it ends level with. A gate wall closes the road beside the ledge. Working, the buggy's plate opens the gate and the
    /// lever on top works the elevator at the cliff's foot. Not working, a solved station has ramps in place of the crane and
    /// the elevator and a gap in the wall, an unsolved one a leaf that stands shut.
    /// </summary>
    internal static class HighLedgeShape
    {
        private const int GateLink = 0;
        private const int ElevatorLink = 1;
        private const float Padding = 2f;
        private const float MidpointSetback = 4f;
        private const float LedgeMidpointInset = 3f;
        private const float TruckMidpointX = -10f;
        private const float TopMidpointX = 6f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        internal static void Build(HighLedgeSettings s, StationBuilder b)
        {
            var left = -b.HalfWidth;
            var inner = left + s.LedgeWidth;
            var middle = left + s.LedgeWidth * 0.5f;
            var top = s.CliffHeight;
            var flat = s.LedgeHeight;

            b.Floor(0f, s.CliffZ);
            b.Cliff(s.CliffZ, s.Length, top);
            b.Ledge(s.LedgeZ, s.LedgeRampZ, inner, flat);
            b.LedgeClimb(s.LedgeRampZ, s.CliffZ, inner, flat, top);

            var gate = new WallOpening(0f, s.GateWidth, s.GateHeight);
            b.Wall(s.GateZ, s.GateThickness, s.WallHeight, inner, b.HalfWidth, new[] { gate }, CourseSurface.RockMid);

            // A working gate is a leaf the course builds at its marker; the elevator's stand-in ramp is the truck's way up for now.
            if (b.Solved && !s.Working)
            {
                b.Slope(s.GateBack, 0f, s.CliffZ, top, -s.TruckRampWidth * 0.5f, s.TruckRampWidth * 0.5f,
                    StationBuilder.FloorThickness, CourseSurface.Wood);
                b.Slope(s.BuggyRampZ, 0f, s.LedgeZ, flat, b.LedgeOuter, inner, StationBuilder.FloorThickness, CourseSurface.Wood);
            }
            else if (!s.Working)
            {
                b.Door(s.GateZ, s.GateThickness, gate);
            }

            // The plate and the gate it opens share a link.
            var link = s.Working ? GateLink : CourseMarkerData.NoLink;
            b.Marker(MarkerKind.Gate, 0f, s.GateZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.GateThickness), link: link);
            b.Marker(MarkerKind.PlateBuggy, middle, s.PlateZ, s.PlateRadius, default, flat, link);

            // The lever on top works the elevator, which stands at the foot of the cliff.
            var liftLink = s.Working ? ElevatorLink : CourseMarkerData.NoLink;
            b.Marker(MarkerKind.Elevator, 0f, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength), link: liftLink);
            b.Marker(MarkerKind.Lever, middle, s.LeverZ, s.LeverRadius, link: liftLink);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.GateBack + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LedgeZ + LedgeMidpointInset, BuggyRadius, default, flat);
            b.Marker(MarkerKind.MidpointTruck, -TopMidpointX, s.CliffZ + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, TopMidpointX, s.CliffZ + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(HighLedgeSettings s) => s.LeverZ + s.LeverRadius + Padding;
    }
}
