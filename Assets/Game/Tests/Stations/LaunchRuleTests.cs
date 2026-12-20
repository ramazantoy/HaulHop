using HaulHop.Stations;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Stations
{
    public sealed class LaunchRuleTests
    {
        private const float Gravity = 9.81f;
        private const float Step = 0.02f;

        /// <summary>Flies a body as the physics step does and says how high it got and where it came down through the height.</summary>
        private static void Fly(Vector3 from, Vector3 velocity, float landingHeight, out float peak, out Vector3 landing)
        {
            var position = from;
            peak = from.y;
            landing = position;
            for (var i = 0; i < 10000; i++)
            {
                var before = position;
                velocity.y -= Gravity * Step;
                position += velocity * Step;
                peak = Mathf.Max(peak, position.y);
                if (velocity.y < 0f && position.y <= landingHeight)
                {
                    var share = (before.y - landingHeight) / (before.y - position.y);
                    landing = Vector3.Lerp(before, position, share);
                    return;
                }
            }
            Assert.Fail("The body never came down.");
        }

        [TestCase(0f, 0f, 0f, 7.5f)]
        [TestCase(0f, 5f, 24f, 1.5f)]
        [TestCase(-3f, 2f, 18f, 3f)]
        public void TheBodyPeaksAndLandsWhereAsked(float fromX, float toHeight, float distance, float apexAbove)
        {
            var from = new Vector3(fromX, 0f, 14f);
            var to = new Vector3(fromX + 4f, toHeight, 14f + distance);
            var velocity = LaunchRule.Velocity(from, to, apexAbove, Gravity, Step);
            Fly(from, velocity, to.y, out var peak, out var landing);
            Assert.That(peak, Is.EqualTo(to.y + apexAbove).Within(0.05f), "peak");
            Assert.That(landing.x, Is.EqualTo(to.x).Within(0.05f), "x");
            Assert.That(landing.z, Is.EqualTo(to.z).Within(0.05f), "z");
        }

        [Test]
        public void ATargetBelowTheStartIsReachedOnTheWayDown()
        {
            var from = new Vector3(0f, 6f, 0f);
            var to = new Vector3(0f, 0f, 12f);
            var velocity = LaunchRule.Velocity(from, to, 9f, Gravity, Step);
            Fly(from, velocity, to.y, out var peak, out var landing);
            Assert.That(peak, Is.EqualTo(9f).Within(0.05f));
            Assert.That(landing.z, Is.EqualTo(12f).Within(0.05f));
        }

        [Test]
        public void ADiscreteStepRisesALittleLessThanTheFormulaSays()
        {
            // v²/2g is the continuous rise; stepping gravity first loses half a step's worth of speed.
            var speed = 12f;
            var formula = speed * speed / (2f * Gravity);
            Assert.That(LaunchRule.Peak(speed, Gravity, Step), Is.LessThan(formula));
            Assert.That(LaunchRule.Peak(speed, Gravity, Step), Is.EqualTo(formula).Within(0.2f));
        }
    }
}
