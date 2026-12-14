using System.Collections.Generic;
using HaulHop.Course;
using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>
    /// Where the course's cargo waits: one home for each plank marker, in the order of the markers, so both machines of a co-op
    /// session give the same plank the same home.
    /// </summary>
    public static class CargoHomes
    {
        /// <summary>Kept clear of what it is put on, so that it settles and does not start inside it (m).</summary>
        private const float Lift = 0.02f;

        public static List<Pose> From(IEnumerable<CourseMarkerData> markers)
        {
            var homes = new List<Pose>();
            foreach (var marker in markers)
            {
                if (marker.Kind != MarkerKind.Plank) continue;
                // A marker sits on what the plank rests on; the plank's body is centred.
                var middle = marker.Position + Vector3.up * (marker.Size.y * 0.5f + Lift);
                homes.Add(new Pose(middle, Quaternion.Euler(0f, marker.Yaw, 0f)));
            }
            return homes;
        }
    }
}
