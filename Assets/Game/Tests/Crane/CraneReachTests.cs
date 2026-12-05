using HaulHop.Crane;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Crane
{
    public sealed class CraneReachTests
    {
        // A turret behind the middle of the truck, a boom hinged above it and 5 m long.
        private static readonly CraneReach _reach =
            new CraneReach(new Vector3(0f, 1f, -1f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 5f));

        [Test]
        public void LevelAndAheadTheTipIsABoomLengthInFrontOfTheHinge() => AssertTip(0f, 0f, new Vector3(0f, 2f, 4f));

        [Test]
        public void TurnedRightTheTipIsBesideTheTurret() => AssertTip(90f, 0f, new Vector3(5f, 2f, -1f));

        [Test]
        public void RaisingTheBoomLiftsTheTipAndDrawsItIn() => AssertTip(0f, 30f, new Vector3(0f, 4.5f, -1f + 5f * 0.866025f));

        private static void AssertTip(float yaw, float pitch, Vector3 expected)
        {
            var tip = _reach.Tip(yaw, pitch);
            Assert.That(Vector3.Distance(tip, expected), Is.LessThan(0.001f), $"tip {tip:F3}, expected {expected:F3}");
        }
    }
}
