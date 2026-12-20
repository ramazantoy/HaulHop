using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A cliff across the whole road with a seesaw before it on the buggy's side. Working, a crate dropped on the seesaw's high end
    /// throws the buggy waiting on its low end up onto the cliff, and the lever up there works the elevator that lifts the truck.
    /// Not working, a solved station has two ramps in place of the launch and the elevator.
    /// </summary>
    internal static class SeesawShape
    {
        private const int ElevatorLink = 0;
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
        private const float IdleCrateZ = 17f;

        internal static void Build(SeesawSettings s, StationBuilder b)
        {
            var top = s.CliffHeight;
            b.Floor(0f, s.CliffZ);
            b.Cliff(s.CliffZ, s.Length, top);

            if (b.Solved && !s.Working)
            {
                Ramp(b, s, s.BuggyRampZ, s.BuggyX);
                Ramp(b, s, s.TruckRampZ, s.TruckX);
            }

            // A working seesaw's marker says how it leans (degrees) in its radius; the board's middle lies where the marker does.
            var link = s.Working ? ElevatorLink : CourseMarkerData.NoLink;
            b.Marker(MarkerKind.Seesaw, s.BuggyX, s.SeesawZ, s.Working ? s.RestAngle : 0f,
                new Vector3(s.SeesawWidth, SeesawThickness, s.SeesawLength), link: link);
            b.Marker(MarkerKind.Crate, s.Working ? s.CrateX : s.BuggyX, s.Working ? s.CrateZ : IdleCrateZ, 0f, Vector3.one * CrateSize,
                link: link);
            b.Marker(MarkerKind.LaunchTarget, s.BuggyX, s.TargetZ, TargetRadius, default, top + TargetHeight, link);
            b.Marker(MarkerKind.Elevator, s.TruckX, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, top, s.ElevatorLength), link: link);
            b.Marker(MarkerKind.Lever, s.LeverX, s.LeverZ, s.LeverRadius, link: link);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, TruckMidpointX, s.CliffZ + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, BuggyMidpointX, s.CliffZ + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(SeesawSettings s) => s.LeverZ + s.LeverRadius + Padding;

        private static void Ramp(StationBuilder b, SeesawSettings s, float start, float x) =>
            b.Slope(start, 0f, s.CliffZ, s.CliffHeight, x - s.RampWidth * 0.5f, x + s.RampWidth * 0.5f,
                StationBuilder.FloorThickness, CourseSurface.Wood);
    }
}
