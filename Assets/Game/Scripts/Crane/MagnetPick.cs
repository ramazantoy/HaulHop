using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>Which of the things around the magnet it takes hold of.</summary>
    public static class MagnetPick
    {
        /// <summary>Closer than this (m) a point counts as touching the face, whatever its direction.</summary>
        private const float Touching = 0.05f;

        /// <summary>
        /// The nearest point within <paramref name="radius"/> of the magnet's face and within <paramref name="maxAngle"/>
        /// degrees of the way the face looks. Returns its index, or -1.
        /// </summary>
        /// <param name="down">The way the magnet's face looks (unit length).</param>
        /// <param name="points">Each candidate's closest point to the face.</param>
        /// <param name="count">How many entries of <paramref name="points"/> are candidates.</param>
        public static int Nearest(Vector3 face, Vector3 down, Vector3[] points, int count, float radius, float maxAngle)
        {
            var best = -1;
            var bestDistance = radius;
            for (var i = 0; i < count; i++)
            {
                var towards = points[i] - face;
                var distance = towards.magnitude;
                if (distance > bestDistance) continue;
                if (distance > Touching && Vector3.Angle(down, towards) > maxAngle) continue;
                best = i;
                bestDistance = distance;
            }
            return best;
        }
    }
}
