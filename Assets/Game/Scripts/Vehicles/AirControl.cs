using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Steering in the air: throttle pitches, steer yaws. The spin is pulled towards the asked rate, so with no input the
    /// vehicle stops tumbling. Roll is left alone.
    /// </summary>
    public static class AirControl
    {
        /// <summary>Angular acceleration in body space (rad/s²).</summary>
        public static Vector3 Acceleration(float pitchInput, float yawInput, Vector3 localAngularVelocity, float pitchRate, float yawRate,
            float response)
        {
            var target = new Vector3(
                Mathf.Clamp(pitchInput, -1f, 1f) * pitchRate * Mathf.Deg2Rad,
                Mathf.Clamp(yawInput, -1f, 1f) * yawRate * Mathf.Deg2Rad,
                localAngularVelocity.z);
            return (target - localAngularVelocity) * response;
        }
    }
}
