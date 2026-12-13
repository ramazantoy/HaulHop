using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>Whether a vehicle stands on a plate.</summary>
    public static class PlateRule
    {
        /// <summary>
        /// A vehicle is on the plate when its middle is within the plate's radius seen from above and between the two heights above the
        /// plate's top. A vehicle on the road beneath a ledge, or hung from the crane well above, does not count.
        /// </summary>
        public static bool Pressed(in SwitchSpec plate, Vector3 vehicle, float minHeight, float maxHeight)
        {
            var dx = vehicle.x - plate.Position.x;
            var dz = vehicle.z - plate.Position.z;
            if (dx * dx + dz * dz > plate.Radius * plate.Radius) return false;
            var height = vehicle.y - plate.Position.y;
            return height >= minHeight && height <= maxHeight;
        }
    }
}
