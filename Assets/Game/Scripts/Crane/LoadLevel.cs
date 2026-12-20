using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// What keeps a load on the magnet in order: a long plank taken off its middle would hang like a pendulum, tilted and turning,
    /// and could not be laid into its seat. The magnet puts the load's up back towards the world's up, takes the spin off it and,
    /// for a plank, lines it up with the truck like a weathervane (end for end does not matter).
    /// </summary>
    public static class LoadLevel
    {
        /// <summary>
        /// The angular acceleration to give the load (rad/s², world axes). Not scaled by its mass: the same hand levels a plank and a crate.
        /// </summary>
        /// <param name="up">The load's up.</param>
        /// <param name="forward">The load's long axis; ignored when <paramref name="headingStiffness"/> is 0.</param>
        /// <param name="heading">Where the truck faces.</param>
        /// <param name="angularVelocity">How it turns now (rad/s).</param>
        /// <param name="stiffness">Pull towards level (1/s²).</param>
        /// <param name="headingStiffness">Pull of its long axis towards the heading, or its opposite (1/s²). 0 for a load that has no front.</param>
        /// <param name="damping">Drag on its turning (1/s).</param>
        public static Vector3 Acceleration(Vector3 up, Vector3 forward, Vector3 heading, Vector3 angularVelocity, float stiffness,
            float headingStiffness, float damping)
        {
            // The cross product is the axis that carries up to the world's up, as long as the angle's sine.
            var tilt = Vector3.Cross(up.normalized, Vector3.up);
            // Exactly upside down has no such axis: any horizontal one turns it over.
            if (tilt.sqrMagnitude < 1e-8f && up.y < 0f) tilt = Vector3.right;
            return tilt * stiffness + Vector3.up * (Turn(forward, heading) * headingStiffness) - angularVelocity * damping;
        }

        /// <summary>The turn about the vertical (radians) that brings the long axis to the heading or its opposite, whichever is nearer.</summary>
        private static float Turn(Vector3 forward, Vector3 heading)
        {
            forward.y = 0f;
            heading.y = 0f;
            if (forward.sqrMagnitude < 1e-6f || heading.sqrMagnitude < 1e-6f) return 0f;
            var degrees = Vector3.SignedAngle(forward, heading, Vector3.up);
            if (degrees > 90f) degrees -= 180f;
            else if (degrees < -90f) degrees += 180f;
            return degrees * Mathf.Deg2Rad;
        }
    }
}
