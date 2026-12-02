using UnityEngine;

namespace HaulHop.Fly
{
    /// <summary>The maths of the free camera: turning by look input and moving along where it looks.</summary>
    internal static class FlyLook
    {
        /// <summary>New heading and tilt after a look input. Yaw wraps into 0..360; pitch stays within the limit (positive looks down).</summary>
        internal static (float yaw, float pitch) Turn(float yaw, float pitch, Vector2 look, float degreesPerUnit, float pitchLimit)
        {
            var newYaw = (yaw + look.x * degreesPerUnit) % 360f;
            if (newYaw < 0f) newYaw += 360f;
            var newPitch = Mathf.Clamp(pitch - look.y * degreesPerUnit, -pitchLimit, pitchLimit);
            return (newYaw, newPitch);
        }

        /// <summary>Movement for one frame: input x is sideways, y is along the way the camera looks, up and down included.</summary>
        internal static Vector3 Move(Quaternion rotation, Vector2 input, float speed, float deltaTime) =>
            rotation * new Vector3(input.x, 0f, input.y) * (speed * deltaTime);
    }
}
