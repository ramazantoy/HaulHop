using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A cliff across the road; the road continues on top. The elevator waits at the foot, the lever plate on top.</summary>
    internal static class CliffLiftShape
    {
        private const float Padding = 3f;

        internal static void Build(CliffLiftSettings s, StationBuilder b)
        {
            b.Floor(0f, s.CliffZ);
            b.Rise(s.CliffZ, s.CliffHeight);
            b.Floor(s.CliffZ, s.Length);
            b.Fill(s.CliffZ, s.Length, -b.HalfWidth, b.HalfWidth, -StationBuilder.FloorThickness, s.CliffHeight - StationBuilder.FloorThickness);
            b.Marker(MarkerKind.Elevator, s.ElevatorX, s.CliffZ - s.ElevatorLength * 0.5f - 0.2f, 0f,
                new Vector3(s.ElevatorWidth, s.CliffHeight, s.ElevatorLength));
            b.Marker(MarkerKind.Lever, s.LeverX, s.CliffZ + s.LeverDistance, s.LeverRadius);
            b.Checkpoints();
        }

        internal static float RequiredLength(CliffLiftSettings s) => s.CliffZ + s.LeverDistance + s.LeverRadius + Padding;
    }
}
