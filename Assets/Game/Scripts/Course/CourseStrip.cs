using System.Collections.Generic;

namespace HaulHop.Course
{
    /// <summary>A raised ledge that follows the road on one side: one unbroken run of cross sections.</summary>
    public sealed class CourseStrip
    {
        public CourseStrip(RoadSide side, IReadOnlyList<StripPoint> points)
        {
            Side = side;
            Points = points;
        }

        public RoadSide Side { get; }
        public IReadOnlyList<StripPoint> Points { get; }
    }
}
