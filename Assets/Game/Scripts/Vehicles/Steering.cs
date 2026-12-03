using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>The steering angle: smaller at speed, turning towards the asked angle at a limited rate.</summary>
    public static class Steering
    {
        public static float TargetAngle(float input, float speed, float maxSpeed, float angle, float angleAtMaxSpeed)
        {
            var t = Mathf.Clamp01(Mathf.Abs(speed) / maxSpeed);
            return Mathf.Clamp(input, -1f, 1f) * Mathf.Lerp(angle, angleAtMaxSpeed, t);
        }

        public static float Step(float current, float target, float degreesPerSecond, float deltaTime) =>
            Mathf.MoveTowards(current, target, degreesPerSecond * deltaTime);
    }
}
