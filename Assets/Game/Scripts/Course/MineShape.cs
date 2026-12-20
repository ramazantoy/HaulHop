using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A gate wall beside a ledge along the left, a trench across the road behind it and a cliff the ledge climbs to; the finish
    /// lies on top. Working, the buggy's plate on the ledge opens the gate, the truck lays two planks from the stack into seats over
    /// the trench, and the lever on top works the elevator at the cliff's foot. Not working, a solved station has the gate open,
    /// ramps in place of the crane and the elevator, and the planks laid; the jump stays a jump.
    /// </summary>
    internal static class MineShape
    {
        private const int GateLink = 0;
        private const int ElevatorLink = 1;
        private const int SeatLink = 2;
        private const float Padding = 2f;
        private const float PlankTop = 0.02f;
        private const float MidpointSetback = 4f;
        private const float TopMidpointSetback = 3f;
        private const float StartMidpointInset = 2f;
        private const float LandingMidpointInset = 2f;
        private const float TruckMidpointX = -10f;
        private const float TopTruckMidpointX = 8f;
        private const float TopBuggyMidpointX = -10f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        internal static void Build(MineSettings s, StationBuilder b)
        {
            var left = -b.HalfWidth;
            var inner = left + s.LedgeWidth;
            var middle = left + s.LedgeWidth * 0.5f;
            var top = s.CliffHeight;
            var flat = s.LedgeHeight;

            // The road is cut across by the trench; the ledge above it is solid down to the bottom of the cut.
            b.Floor(0f, s.TrenchZ);
            b.Cut(s.TrenchZ, s.TrenchEnd, s.TrenchDepth);
            b.Floor(s.TrenchEnd, s.CliffZ);
            b.Fill(s.TrenchZ, s.TrenchEnd, b.LedgeOuter, inner, -s.TrenchDepth, -StationBuilder.FloorThickness);
            b.Cliff(s.CliffZ, s.Length, top);
            b.Ledge(s.LedgeZ, s.JumpZ, inner, flat);
            b.Ledge(s.LandingZ, s.LedgeRampZ, inner, flat);
            b.LedgeClimb(s.LedgeRampZ, s.CliffZ, inner, flat, top);
            b.Lip(s.JumpZ, s.LipLength, s.LipAngle, left, inner, flat);

            var gate = new WallOpening(0f, s.GateWidth, s.GateHeight);
            b.Wall(s.GateZ, s.GateThickness, s.WallHeight, inner, b.HalfWidth, new[] { gate }, CourseSurface.RockMid);

            // A working gate is a leaf the course builds at its marker, a working elevator a platform.
            var trench = s.TrenchZ + s.TrenchWidth * 0.5f;
            if (b.Solved && !s.Working)
            {
                b.Slope(s.GateBack, 0f, s.CliffZ, top, -s.TruckRampWidth * 0.5f, s.TruckRampWidth * 0.5f,
                    StationBuilder.FloorThickness, CourseSurface.Wood);
                b.Slope(s.BuggyRampZ, 0f, s.LedgeZ, flat, b.LedgeOuter, inner, StationBuilder.FloorThickness, CourseSurface.Wood);
                var plank = s.PlankSize;
                for (var side = -1; side <= 1; side += 2)
                {
                    var x = s.SeatX + side * plank.x * 0.5f;
                    b.Slope(trench - plank.z * 0.5f, PlankTop, trench + plank.z * 0.5f, PlankTop,
                        x - plank.x * 0.5f, x + plank.x * 0.5f, plank.y, CourseSurface.Wood);
                }
            }
            else if (!s.Working)
            {
                b.Door(s.GateZ, s.GateThickness, gate);
            }

            // The plate and the gate it opens share a link, the lever and the elevator another.
            var gateLink = s.Working ? GateLink : CourseMarkerData.NoLink;
            var liftLink = s.Working ? ElevatorLink : CourseMarkerData.NoLink;
            b.Marker(MarkerKind.Gate, 0f, s.GateZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.GateThickness), link: gateLink);
            b.Marker(MarkerKind.PlateBuggy, middle, s.PlateZ, s.PlateRadius, default, flat, gateLink);

            // The planks wait in a stack, one marker each, bottom first; the seats are what each lies on once laid, level with the
            // stand-in's top, sunk into the road's edge so that there is no step.
            var floor = b.ElevationAt(s.StackZ);
            for (var i = 0; i < s.PlankCount; i++)
            {
                b.Marker(MarkerKind.Plank, s.StackX, s.StackZ, 0f, s.PlankSize, floor + i * s.PlankSize.y);
            }
            if (s.Working)
            {
                for (var side = -1; side <= 1; side += 2)
                {
                    b.Marker(MarkerKind.PlankSeat, s.SeatX + side * s.PlankSize.x * 0.5f, trench, 0f, s.PlankSize,
                        PlankTop - s.PlankSize.y, SeatLink);
                }
            }

            b.Marker(MarkerKind.Elevator, 0f, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength), link: liftLink);
            b.Marker(MarkerKind.Lever, middle, s.LeverZ, s.LeverRadius, link: liftLink);
            b.Marker(MarkerKind.FinishTruck, s.TruckPlateX, s.FinishZ, s.TruckPlateRadius);
            b.Marker(MarkerKind.FinishBuggy, s.BuggyPlateX, s.FinishZ, s.BuggyPlateRadius);
            b.EndWall(s.Length, s.EndWallHeight);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.GateBack + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LedgeZ + StartMidpointInset, BuggyRadius, default, flat);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LandingZ + LandingMidpointInset, BuggyRadius, default, flat);
            b.Marker(MarkerKind.MidpointTruck, TopTruckMidpointX, s.CliffZ + TopMidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, TopBuggyMidpointX, s.CliffZ + TopMidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(MineSettings s) =>
            s.FinishZ + Math.Max(s.TruckPlateRadius, s.BuggyPlateRadius) + Padding;
    }
}
