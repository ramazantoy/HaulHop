namespace HaulHop.Course
{
    /// <summary>The road as seen from a point beside it or on it.</summary>
    internal readonly struct RoadSpot
    {
        internal RoadSpot(float distance, float floor, float carve, float halfWidth, RoadEdge edge)
        {
            Distance = distance;
            Floor = floor;
            Carve = carve;
            HalfWidth = halfWidth;
            Edge = edge;
        }

        /// <summary>From the point to the road's middle line, seen from above.</summary>
        internal float Distance { get; }

        internal float Floor { get; }

        /// <summary>How far the terrain sits below the floor.</summary>
        internal float Carve { get; }

        internal float HalfWidth { get; }

        /// <summary>What stands on the point's side of the road.</summary>
        internal RoadEdge Edge { get; }

        /// <summary>From the middle line to the far side of the road and its ledge on this side.</summary>
        internal float Reach => HalfWidth + Edge.Ledge;
    }
}
