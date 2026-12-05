using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// The drawn shape of a cable between two ends: straight when the ends are a cable's length apart, a parabola holding the
    /// spare length when they are closer. Drawing only: nothing here pulls on anything.
    /// </summary>
    public static class RopeShape
    {
        /// <summary>How strongly an upright rope still bows to its preferred side, where gravity cannot choose one.</summary>
        private const float SideBias = 0.6f;

        /// <summary>Cable that is out but not spanned by the ends (m).</summary>
        public static float Spare(Vector3 from, Vector3 to, float length) => Mathf.Max(0f, length - Vector3.Distance(from, to));

        /// <summary>
        /// How far the middle hangs off the straight line (m). Small spare length matches the parabola's arc length; with the
        /// ends together the rope folds to half its length.
        /// </summary>
        public static float Depth(float span, float length)
        {
            var spare = Mathf.Max(0f, length - span);
            return Mathf.Sqrt(0.375f * spare * span + 0.25f * spare * spare);
        }

        /// <summary>Fills <paramref name="points"/> (at least two) from one end to the other.</summary>
        /// <param name="side">The way a rope that hangs nearly upright bows out.</param>
        /// <param name="sway">Added to the middle on top of the hang.</param>
        public static void Fill(Vector3 from, Vector3 to, float length, Vector3 side, Vector3 sway, Vector3[] points)
        {
            var span = Vector3.Distance(from, to);
            var middle = Bow(from, to, side) * Depth(span, length) + sway;
            var last = points.Length - 1;
            for (var i = 0; i <= last; i++)
            {
                var t = i / (float)last;
                points[i] = Vector3.Lerp(from, to, t) + middle * (4f * t * (1f - t));
            }
        }

        // Not normalised: it changes smoothly as the ends swing past upright, where a unit vector would flip.
        private static Vector3 Bow(Vector3 from, Vector3 to, Vector3 side)
        {
            var along = (to - from).normalized;
            var down = Vector3.ProjectOnPlane(Vector3.down, along);
            var aside = Vector3.ProjectOnPlane(side, along);
            return down + aside * (SideBias * (1f - down.magnitude));
        }
    }
}
