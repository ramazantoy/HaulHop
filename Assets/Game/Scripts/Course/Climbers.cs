using System;

namespace HaulHop.Course
{
    /// <summary>Which vehicles are meant to drive up a step of the road.</summary>
    [Flags]
    public enum Climbers
    {
        None = 0,
        Truck = 1,
        Buggy = 2,
        Both = Truck | Buggy,
    }
}
