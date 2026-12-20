using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// The velocity that sends a body from one point over a given height to another. It follows the physics step: gravity changes
    /// the speed first, then the speed moves the body, so the apex and the landing come out where asked and not a little short.
    /// </summary>
    public static class LaunchRule
    {
        private const int Iterations = 40;
        private const float MaxLiftSpeed = 100f;
        private const int MaxSteps = 100000;

        /// <summary>
        /// The velocity from <paramref name="from"/> that peaks <paramref name="apexAboveTarget"/> above <paramref name="to"/> (or at
        /// the start, if that is higher) and comes down through <paramref name="to"/>'s height right over it.
        /// </summary>
        /// <param name="gravity">Gravity's size, positive (m/s²).</param>
        /// <param name="deltaTime">The physics step (s).</param>
        public static Vector3 Velocity(Vector3 from, Vector3 to, float apexAboveTarget, float gravity, float deltaTime)
        {
            var rise = Mathf.Max(0f, to.y + apexAboveTarget - from.y);
            var lift = LiftFor(rise, gravity, deltaTime);
            var seconds = SecondsToFall(lift, to.y - from.y, gravity, deltaTime);
            var across = new Vector3(to.x - from.x, 0f, to.z - from.z);
            var horizontal = seconds > 0f ? across / seconds : Vector3.zero;
            return new Vector3(horizontal.x, lift, horizontal.z);
        }

        /// <summary>How high a body thrown up at this speed gets, as the physics step moves it (m).</summary>
        public static float Peak(float lift, float gravity, float deltaTime)
        {
            var height = 0f;
            var speed = lift;
            var peak = 0f;
            for (var i = 0; i < MaxSteps && speed > 0f; i++)
            {
                speed -= gravity * deltaTime;
                height += speed * deltaTime;
                peak = Mathf.Max(peak, height);
            }
            return peak;
        }

        private static float LiftFor(float rise, float gravity, float deltaTime)
        {
            var low = 0f;
            var high = MaxLiftSpeed;
            for (var i = 0; i < Iterations; i++)
            {
                var middle = (low + high) * 0.5f;
                if (Peak(middle, gravity, deltaTime) < rise) low = middle;
                else high = middle;
            }
            return (low + high) * 0.5f;
        }

        /// <summary>The time until a body thrown up at this speed is back down through the height (s), between steps interpolated.</summary>
        private static float SecondsToFall(float lift, float height, float gravity, float deltaTime)
        {
            var y = 0f;
            var speed = lift;
            var rising = true;
            for (var i = 1; i < MaxSteps; i++)
            {
                speed -= gravity * deltaTime;
                var next = y + speed * deltaTime;
                if (speed <= 0f) rising = false;
                if (!rising && next <= height)
                {
                    var share = y == next ? 0f : (y - height) / (y - next);
                    return (i - 1 + Mathf.Clamp01(share)) * deltaTime;
                }
                y = next;
            }
            return 0f;
        }
    }
}
