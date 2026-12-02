using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>A river across the road, too wide to jump. The raft waits at the near bank, the lever plate on the far one.</summary>
    internal static class RiverCrossingShape
    {
        private const float Padding = 4f;
        private const float RaftSize = 6f;
        private const float RaftThickness = 0.6f;

        internal static void Build(RiverCrossingSettings s, StationBuilder b)
        {
            b.Floor(0f, s.RiverZ);
            b.Cut(s.RiverZ, s.RiverZ + s.RiverWidth, s.RiverDepth, s.WaterDepth);
            b.Floor(s.RiverZ + s.RiverWidth, s.Length);

            b.Marker(MarkerKind.Raft, 0f, s.RiverZ + RaftSize * 0.5f, 0f, new Vector3(RaftSize, RaftThickness, RaftSize));
            b.Marker(MarkerKind.Lever, s.LeverX, s.RiverZ + s.RiverWidth + s.LeverDistance, s.LeverRadius);
            b.Checkpoints();
        }

        internal static float RequiredLength(RiverCrossingSettings s) =>
            s.RiverZ + s.RiverWidth + s.LeverDistance + s.LeverRadius + Padding;
    }
}
