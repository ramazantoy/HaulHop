using System;

namespace HaulHop.Course
{
    /// <summary>The two vehicles a course is checked against.</summary>
    internal readonly struct Vehicles
    {
        internal Vehicles(VehicleBox truck, VehicleBox buggy)
        {
            Truck = truck;
            Buggy = buggy;
        }

        internal VehicleBox Truck { get; }
        internal VehicleBox Buggy { get; }

        /// <summary>Radius of the smallest circle that holds the vehicle from above.</summary>
        internal static float Footprint(VehicleBox box) => Math.Max(box.width, box.length) * 0.5f;
    }
}
