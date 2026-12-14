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

        /// <summary>
        /// The seats planks are laid into, in the order of their markers. Only a seat that belongs to a working mechanism counts;
        /// a plank seated there sits exactly on what the marker lies on.
        /// </summary>
        public static List<Pose> Seats(IEnumerable<CourseMarkerData> markers)
        {
            var seats = new List<Pose>();
            foreach (var marker in markers)
            {
                if (marker.Kind != MarkerKind.PlankSeat || marker.Link == CourseMarkerData.NoLink) continue;
                seats.Add(new Pose(marker.Position + Vector3.up * (marker.Size.y * 0.5f), Quaternion.Euler(0f, marker.Yaw, 0f)));
            }
            return seats;
        }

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
