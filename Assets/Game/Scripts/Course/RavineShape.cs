using System;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// A ravine across the road: a launch lip on the buggy's side, two piers reaching into it on the truck's. Working, the planks
    /// wait in a walled depot whose gate the lever past the ravine opens, and the truck lays them into seats on the piers. Not
    /// working, a solved station has them lying there already. The jump stays a jump.
    /// </summary>
    internal static class RavineShape
    {
        private const int DepotLink = 0;
        private const float Padding = 2f;
        private const float LandingLength = 14f;
        private const float PlankTop = 0.02f;
        private const float MidpointSetback = 6f;
        private const float TruckRadius = 3f;
        private const float BuggyRadius = 2f;

        internal static void Build(RavineSettings s, StationBuilder b)
        {
            b.Floor(0f, s.GapZ);
            b.Cut(s.GapZ, s.GapEnd, s.GapDepth);
            b.Floor(s.GapEnd, s.Length);

            var left = s.PierX - s.PierWidth * 0.5f;
            var right = s.PierX + s.PierWidth * 0.5f;
            Pier(b, s, s.GapZ, s.GapZ + s.PierLength, left, right);
            Pier(b, s, s.GapEnd - s.PierLength, s.GapEnd, left, right);

            b.Lip(s.GapZ, s.LipLength, s.LipAngle, s.JumpX - s.LipWidth * 0.5f, s.JumpX + s.LipWidth * 0.5f, 0f);

            var middle = s.GapZ + s.GapWidth * 0.5f;
            if (b.Solved && !s.Working)
            {
                var plank = s.PlankSize;
                for (var side = -1; side <= 1; side += 2)
                {
                    var x = s.PierX + side * plank.x * 0.5f;
                    b.Slope(middle - plank.z * 0.5f, PlankTop, middle + plank.z * 0.5f, PlankTop,
                        x - plank.x * 0.5f, x + plank.x * 0.5f, plank.y, CourseSurface.Wood);
                }
            }

            // The planks wait in a stack, one marker each, bottom first.
            var floor = b.ElevationAt(s.StackZ);
            for (var i = 0; i < s.PlankCount; i++)
            {
                b.Marker(MarkerKind.Plank, s.StackX, s.StackZ, 0f, s.PlankSize, floor + i * s.PlankSize.y);
            }
            var link = s.Working ? DepotLink : CourseMarkerData.NoLink;
            b.Marker(MarkerKind.Lever, s.LeverX, s.LeverZ, s.LeverRadius, link: link);
            if (s.Working)
            {
                Depot(s, b, link);
                // What each seated plank lies on: its top comes out as the stand-in's, sunk into the piers, so there is no step.
                for (var side = -1; side <= 1; side += 2)
                {
                    b.Marker(MarkerKind.PlankSeat, s.PierX + side * s.PlankSize.x * 0.5f, middle, 0f, s.PlankSize,
                        PlankTop - s.PlankSize.y, link);
                }
            }

            b.Checkpoints();
            b.Marker(MarkerKind.MidpointTruck, s.PierX, s.GapEnd + MidpointSetback, TruckRadius);
            b.Marker(MarkerKind.MidpointBuggy, s.JumpX, s.GapEnd + MidpointSetback, BuggyRadius);
        }

        internal static float RequiredLength(RavineSettings s) =>
            Math.Max(s.GapEnd + LandingLength, s.LeverZ + s.LeverRadius + Padding);

        /// <summary>Walls round the plank stack, high enough that the crane cannot reach over, with the gate towards the entry.</summary>
        private static void Depot(RavineSettings s, StationBuilder b, int link)
        {
            var x0 = s.DepotX - s.DepotWidth * 0.5f;
            var x1 = s.DepotX + s.DepotWidth * 0.5f;
            var z0 = s.StackZ - s.DepotLength * 0.5f;
            var z1 = s.StackZ + s.DepotLength * 0.5f;
            var t = s.DepotWall;
            var floor = b.ElevationAt(s.StackZ);
            var top = floor + s.DepotHeight;
            b.Block(PieceKind.Wall, CourseSurface.RockMid, new Vector3(x0 - t, floor, z0 - t), new Vector3(x0, top, z1 + t));
            b.Block(PieceKind.Wall, CourseSurface.RockMid, new Vector3(x1, floor, z0 - t), new Vector3(x1 + t, top, z1 + t));
            b.Block(PieceKind.Wall, CourseSurface.RockMid, new Vector3(x0, floor, z1), new Vector3(x1, top, z1 + t));
            var gate = new WallOpening(s.DepotX, s.GateWidth, s.GateHeight);
            b.Wall(z0 - t, t, s.DepotHeight, x0, x1, new[] { gate }, CourseSurface.RockMid);
            b.Marker(MarkerKind.Gate, s.DepotX, z0 - t, 0f, new Vector3(s.GateWidth, s.GateHeight, t), link: link);
        }

        private static void Pier(StationBuilder b, RavineSettings s, float z0, float z1, float xMin, float xMax)
        {
            b.Floor(z0, z1, xMin, xMax, 0f);
            b.Fill(z0, z1, xMin, xMax, -s.GapDepth, -StationBuilder.FloorThickness);
        }
    }
}
