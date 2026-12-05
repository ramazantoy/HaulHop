namespace HaulHop.Course
{
    /// <summary>What stands beside the road at one point, on one side.</summary>
    public readonly struct RoadEdge
    {
        public RoadEdge(float ledge, float open)
        {
            Ledge = ledge;
            Open = open;
        }

        /// <summary>Width of the raised ledge beside the road (m), 0 where there is none.</summary>
        public float Ledge { get; }

        /// <summary>0 where a canyon wall stands, 1 where the side drops to the basin; in between where one turns into the other.</summary>
        public float Open { get; }
    }
}
