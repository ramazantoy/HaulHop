using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Gathers the cross sections of the ledges while the layout walks the road; neighbouring stretches join into one.</summary>
    internal sealed class CourseStrips
    {
        private readonly float _height;
        private readonly List<CourseStrip> _strips = new List<CourseStrip>();
        private List<StripPoint> _left;
        private List<StripPoint> _right;

        internal CourseStrips(float height) => _height = height;

        internal IReadOnlyList<CourseStrip> Strips => _strips;

        /// <summary>Takes the next sample of the road, in order.</summary>
        internal void Add(PathSample sample)
        {
            Add(ref _left, RoadSide.Left, sample, sample.Left.Ledge);
            Add(ref _right, RoadSide.Right, sample, sample.Right.Ledge);
        }

        private void Add(ref List<StripPoint> run, RoadSide side, PathSample sample, float ledge)
        {
            if (ledge <= 0f)
            {
                run = null;
                return;
            }
            if (run == null)
            {
                run = new List<StripPoint>();
                _strips.Add(new CourseStrip(side, run));
            }
            run.Add(new StripPoint(sample.Position, sample.Yaw, sample.HalfWidth, sample.HalfWidth + ledge, sample.Position.y + _height));
        }
    }
}
