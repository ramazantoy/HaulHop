using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A ravine across the road: a launch lip on the buggy's side, two piers reaching into it on the truck's. Solved, planks lie
    /// from pier to pier; the jump stays a jump.
    /// </summary>
    internal static class RavineShape
    {
        private const float Padding = 2f;
        private const float LandingLength = 14f;
        private const float PlankTop = 0.02f;
        private const float MidpointSetback = 6f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        /// <summary>One plank: width, thickness, length.</summary>
        private static readonly Vector3 PlankSize = new Vector3(2.3f, 0.36f, 11f);

        internal static void Build(RavineSettings s, StationBuilder b)
        {
            b.Floor(0f, s.GapZ);
            b.Cut(s.GapZ, s.GapEnd, s.GapDepth, 0f);
            b.Floor(s.GapEnd, s.Length);

            var left = s.PierX - s.PierWidth * 0.5f;
            var right = s.PierX + s.PierWidth * 0.5f;
            Pier(b, s, s.GapZ, s.GapZ + s.PierLength, left, right);
            Pier(b, s, s.GapEnd - s.PierLength, s.GapEnd, left, right);

            b.Lip(s.GapZ, s.LipLength, s.LipAngle, s.JumpX - s.LipWidth * 0.5f, s.JumpX + s.LipWidth * 0.5f, 0f);

            if (b.Solved)
            {
                var middle = s.GapZ + s.GapWidth * 0.5f;
                for (var side = -1; side <= 1; side += 2)
                {
                    var x = s.PierX + side * PlankSize.x * 0.5f;
                    b.Slope(middle - PlankSize.z * 0.5f, PlankTop, middle + PlankSize.z * 0.5f, PlankTop,
                        x - PlankSize.x * 0.5f, x + PlankSize.x * 0.5f, PlankSize.y, CourseSurface.Wood);
                }
            }

            b.Marker(MarkerKind.Plank, s.StackX, s.StackZ, 0f, PlankSize);
            b.Marker(MarkerKind.Lever, s.LeverX, s.LeverZ, s.LeverRadius);

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, s.PierX, s.GapEnd + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, s.JumpX, s.GapEnd + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(RavineSettings s) =>
            Math.Max(s.GapEnd + LandingLength, s.LeverZ + s.LeverRadius + Padding);

        private static void Pier(StationBuilder b, RavineSettings s, float z0, float z1, float xMin, float xMax)
        {
            b.Floor(z0, z1, xMin, xMax, 0f);
            b.Fill(z0, z1, xMin, xMax, -s.GapDepth, -StationBuilder.FloorThickness);
        }
    }
}
