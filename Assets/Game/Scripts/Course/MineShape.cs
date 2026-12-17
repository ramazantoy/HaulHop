using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A ledge along the left with two gaps in it, a gate wall beside it and a cliff across the road that it leads onto; the
    /// finish lies on top. Solved, the gate stands open, ramps stand in for the crane and the elevator and the plank is in
    /// place; the jump stays a jump.
    /// </summary>
    internal static class MineShape
    {
        private const float Padding = 2f;
        private const float PlankThickness = 0.36f;
        private const float PlankRest = 1.5f;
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

            b.Floor(0f, s.CliffZ);
            b.Cliff(s.CliffZ, s.Length, top);
            b.Ledge(s.LedgeZ, s.JumpZ, inner, top);
            b.Ledge(s.LandingZ, s.PlankZ, inner, top);
            b.Lip(s.JumpZ, s.LipLength, s.LipAngle, left, inner, top);

            var gate = new WallOpening(0f, s.GateWidth, s.GateHeight);
            b.Wall(s.GateZ, s.GateThickness, s.WallHeight, inner, b.HalfWidth, new[] { gate }, CourseSurface.RockMid);

            var plankMiddle = (s.PlankZ + s.CliffZ) * 0.5f;
            var plankLength = s.CliffZ - s.PlankZ + 2f * PlankRest;
            if (b.Solved)
            {
                b.Slope(s.GateBack, 0f, s.CliffZ, top, -s.TruckRampWidth * 0.5f, s.TruckRampWidth * 0.5f,
                    StationBuilder.FloorThickness, CourseSurface.Wood);
                b.Slope(s.BuggyRampZ, 0f, s.LedgeZ, top, b.LedgeOuter, inner, StationBuilder.FloorThickness, CourseSurface.Wood);
                b.Slope(plankMiddle - plankLength * 0.5f, top + PlankTop, plankMiddle + plankLength * 0.5f, top + PlankTop,
                    middle - s.PlankWidth * 0.5f, middle + s.PlankWidth * 0.5f, PlankThickness, CourseSurface.Wood);
            }
            else
            {
                b.Door(s.GateZ, s.GateThickness, gate);
            }

            b.Marker(MarkerKind.Gate, 0f, s.GateZ, 0f, new Vector3(s.GateWidth, s.GateHeight, s.GateThickness));
            b.Marker(MarkerKind.PlateBuggy, middle, s.PlateZ, s.PlateRadius, default, top);
            b.Marker(MarkerKind.PlankSeat, middle, plankMiddle, 0f, new Vector3(s.PlankWidth, PlankThickness, plankLength), top);
            b.Marker(MarkerKind.Elevator, 0f, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength));
            b.Marker(MarkerKind.Lever, middle, s.LeverZ, s.LeverRadius);
            b.Marker(MarkerKind.FinishTruck, s.TruckPlateX, s.FinishZ, s.TruckPlateRadius);
            b.Marker(MarkerKind.FinishBuggy, s.BuggyPlateX, s.FinishZ, s.BuggyPlateRadius);
            b.EndWall(s.Length, s.EndWallHeight);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.GateBack + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LedgeZ + StartMidpointInset, BuggyRadius, default, top);
            b.Marker(MarkerKind.MidpointBuggy, middle, s.LandingZ + LandingMidpointInset, BuggyRadius, default, top);
            b.Marker(MarkerKind.MidpointTruck, TopTruckMidpointX, s.CliffZ + TopMidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, TopBuggyMidpointX, s.CliffZ + TopMidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(MineSettings s) =>
            s.FinishZ + Math.Max(s.TruckPlateRadius, s.BuggyPlateRadius) + Padding;
    }
}
