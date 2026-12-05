using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A cliff across the whole road with a seesaw before it on the buggy's side. Solved, two ramps stand in for the launch and
    /// the elevator.
    /// </summary>
    internal static class SeesawShape
    {
        private const float Padding = 2f;
        private const float SeesawThickness = 0.4f;
        private const float CrateSize = 1.6f;
        private const float TargetRadius = 1.5f;
        private const float TargetHeight = 1.4f;
        private const float MidpointSetback = 4f;
        private const float TruckMidpointX = 6f;
        private const float BuggyMidpointX = -8f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        internal static void Build(SeesawSettings s, StationBuilder b)
        {
            var top = s.CliffHeight;
            b.Floor(0f, s.CliffZ);
            b.Cliff(s.CliffZ, s.Length, top);

            if (b.Solved)
            {
                Ramp(b, s, s.BuggyRampZ, s.BuggyX);
                Ramp(b, s, s.TruckRampZ, s.TruckX);
            }

            b.Marker(MarkerKind.Seesaw, s.BuggyX, s.SeesawZ, 0f, new Vector3(s.SeesawWidth, SeesawThickness, s.SeesawLength));
            b.Marker(MarkerKind.Crate, s.BuggyX, s.CrateZ, 0f, Vector3.one * CrateSize);
            b.Marker(MarkerKind.LaunchTarget, s.BuggyX, s.TargetZ, TargetRadius, default, top + TargetHeight);
            b.Marker(MarkerKind.Elevator, s.TruckX, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength));
            b.Marker(MarkerKind.Lever, s.LeverX, s.LeverZ, s.LeverRadius);
            b.Marker(MarkerKind.PlateTruck, s.TruckX, s.PlateZ, s.PlateRadius);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.CliffZ + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, BuggyMidpointX, s.CliffZ + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(SeesawSettings s) =>
            Math.Max(s.LeverZ + s.LeverRadius, s.PlateZ + s.PlateRadius) + Padding;

        private static void Ramp(StationBuilder b, SeesawSettings s, float start, float x) =>
            b.Slope(start, 0f, s.CliffZ, s.CliffHeight, x - s.RampWidth * 0.5f, x + s.RampWidth * 0.5f,
                StationBuilder.FloorThickness, CourseSurface.Wood);
    }
}
