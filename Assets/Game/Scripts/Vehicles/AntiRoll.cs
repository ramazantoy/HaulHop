using System.Collections.Generic;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>An anti-roll bar: moves load from the more compressed wheel of an axle to the other.</summary>
    public static class AntiRoll
    {
        /// <summary>Wheels closer than this along the vehicle (m) share an axle.</summary>
        public const float AxleTolerance = 0.05f;

        /// <summary>The force (N) pushing the left wheel's side up and the right wheel's side down. Negative swaps them.</summary>
        public static float Force(float leftCompression, float rightCompression, float stiffness) =>
            (leftCompression - rightCompression) * stiffness;

        /// <summary>Left/right wheel index pairs: a wheel left of the centre and one right of it at the same place along the body.</summary>
        public static List<Vector2Int> Axles(IReadOnlyList<WheelSpot> wheels)
        {
            var axles = new List<Vector2Int>();
            for (var left = 0; left < wheels.Count; left++)
            {
                if (wheels[left].Position.x >= 0f) continue;
                for (var right = 0; right < wheels.Count; right++)
                {
                    if (wheels[right].Position.x <= 0f) continue;
                    if (Mathf.Abs(wheels[left].Position.z - wheels[right].Position.z) > AxleTolerance) continue;
                    axles.Add(new Vector2Int(left, right));
                    break;
                }
            }
            return axles;
        }
    }
}
