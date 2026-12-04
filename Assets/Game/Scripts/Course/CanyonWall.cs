using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>
    /// The shape of a canyon wall going outwards from the road: buttresses and alcoves along its foot and ledges on the way
    /// up, so it does not hang like one flat curtain. Next to cross walls, blocks and cuts it closes in to the road edge, so
    /// no gap opens beside them.
    /// </summary>
    internal sealed class CanyonWall
    {
        /// <summary>Furthest the foot of the wall steps back from the road edge (m).</summary>
        internal const float MaxRecess = 6f;

        /// <summary>Widest one ledge gets (m).</summary>
        internal const float MaxLedge = 4.5f;

        /// <summary>Within this distance of a cross wall, block or cut the wall stays at the road edge (m).</summary>
        internal const float ClosedWithin = 3f;

        /// <summary>From this distance on it is free to step back fully (m).</summary>
        internal const float OpenFrom = 14f;

        /// <summary>Furthest the roughness of one upper tier moves its face in or out (m).</summary>
        internal const float TierCrag = 0.9f;

        private const float RecessScale = 0.075f;
        private const float LedgeScale = 0.055f;
        private const float LowerShare = 0.45f;
        private const float MiddleShare = 0.3f;
        private const float LowerRun = 3f;
        private const float UpperRun = 2.5f;
        private const float CragScale = 0.23f;

        private readonly List<Footprint> _anchors = new List<Footprint>();
        private readonly int _seed;

        internal CanyonWall(CourseLayout layout)
        {
            _seed = layout.Seed;
            foreach (var piece in layout.Pieces)
            {
                if (piece.Kind != PieceKind.Wall && piece.Kind != PieceKind.Block) continue;
                _anchors.Add(new Footprint(piece.Center, piece.Rotation.eulerAngles.y, piece.Size.x * 0.5f, piece.Size.z * 0.5f));
            }
            foreach (var cut in layout.Cuts) _anchors.Add(new Footprint(cut.Center, cut.Yaw, cut.HalfWidth, cut.HalfLength));
        }

        /// <summary>How free the wall is to move away from the road here: 0 beside something it must meet, 1 in the open.</summary>
        internal float Openness(float x, float z)
        {
            var nearest = OpenFrom;
            foreach (var anchor in _anchors) nearest = Mathf.Min(nearest, anchor.Distance(x, z));
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ClosedWithin, OpenFrom, nearest));
        }

        /// <summary>How far the foot of the wall stands back from the road edge here (m).</summary>
        internal float Recess(float x, float z, float openness)
        {
            var noise = CourseNoise.Fbm(x * RecessScale, z * RecessScale, _seed + 61);
            return MaxRecess * openness * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.65f, noise));
        }

        /// <summary>The share of the cliff's height reached this far beyond the foot of the wall.</summary>
        internal float Rise(float x, float z, float beyondFoot, float openness)
        {
            var first = Ledge(x, z, _seed + 71) * openness;
            var second = Ledge(x, z, _seed + 83) * openness;
            // Each upper tier is rough in its own places: one shared roughness would run grooves from the foot to the rim.
            var middle = beyondFoot - LowerRun - first - Crag(x, z, _seed + 97);
            var top = beyondFoot - LowerRun - UpperRun - first - second - Crag(x, z, _seed + 101);
            return LowerShare * Step(beyondFoot, LowerRun)
                 + MiddleShare * Step(middle, UpperRun)
                 + (1f - LowerShare - MiddleShare) * Step(top, UpperRun);
        }

        private static float Crag(float x, float z, int seed) =>
            (CourseNoise.Value(x * CragScale, z * CragScale, seed) - 0.5f) * 2f * TierCrag;

        private static float Step(float distance, float run) => Mathf.SmoothStep(0f, 1f, distance / run);

        private static float Ledge(float x, float z, int seed) =>
            MaxLedge * Mathf.InverseLerp(0.3f, 0.7f, CourseNoise.Fbm(x * LedgeScale, z * LedgeScale, seed));

        private readonly struct Footprint
        {
            private readonly CourseCut _box;

            internal Footprint(Vector3 center, float yaw, float halfWidth, float halfLength) =>
                _box = new CourseCut(center, yaw, halfWidth, halfLength, 0f, 0f, -1);

            internal float Distance(float x, float z)
            {
                var local = _box.ToLocal(x, z);
                var dx = Mathf.Max(0f, Mathf.Abs(local.x) - _box.HalfWidth);
                var dz = Mathf.Max(0f, Mathf.Abs(local.y) - _box.HalfLength);
                return Mathf.Sqrt(dx * dx + dz * dz);
            }
        }
    }
}
