using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class BuggyAbilityTests
    {
        [Test]
        public void JumpNeedsEnoughWheelsOnTheGround()
        {
            var jump = new JumpCharge(1f, 2);
            Assert.That(jump.TryJump(1), Is.False);
            Assert.That(jump.TryJump(2), Is.True);
        }

        [Test]
        public void JumpWaitsForTheCooldown()
        {
            var jump = new JumpCharge(1f, 2);
            Assert.That(jump.TryJump(4), Is.True);
            jump.Tick(0.6f);
            Assert.That(jump.TryJump(4), Is.False);
            jump.Tick(0.4f);
            Assert.That(jump.TryJump(4), Is.True);
        }

        [Test]
        public void NitroDrainsWhileBoosting()
        {
            var tank = new NitroTank(2f, 4f, 0.5f, 0.2f);
            Assert.That(tank.Tick(true, 1f), Is.True);
            Assert.That(tank.Amount, Is.EqualTo(0.5f).Within(0.001f));
            tank.Tick(true, 1f);
            Assert.That(tank.Amount, Is.Zero);
            Assert.That(tank.Tick(true, 0.1f), Is.False);
        }

        [Test]
        public void NitroRefillsOnlyAfterTheDelay()
        {
            var tank = new NitroTank(2f, 4f, 0.5f, 0.2f);
            tank.Tick(true, 1f);
            tank.Tick(false, 0.4f);
            Assert.That(tank.Amount, Is.EqualTo(0.5f).Within(0.001f));
            tank.Tick(false, 0.2f);
            Assert.That(tank.Amount, Is.EqualTo(0.55f).Within(0.001f));
        }

        [Test]
        public void ABoostNeedsTheMinimumToStartButNotToKeepGoing()
        {
            var tank = new NitroTank(1f, 100f, 0f, 0.2f);
            tank.Tick(true, 0.85f);
            Assert.That(tank.Tick(true, 0.05f), Is.True, "a running boost continues below the minimum");
            tank.Tick(false, 0.01f);
            Assert.That(tank.Tick(true, 0.01f), Is.False, "a new boost needs the minimum");
        }

        [Test]
        public void AirControlPullsTheSpinTowardsTheInput()
        {
            var acceleration = AirControl.Acceleration(1f, 0f, Vector3.zero, 90f, 90f, 2f);
            Assert.That(acceleration.x, Is.EqualTo(Mathf.PI).Within(0.001f));
            Assert.That(acceleration.y, Is.Zero);
        }

        [Test]
        public void WithoutInputAirControlStopsTheTumbleButLeavesRoll()
        {
            var acceleration = AirControl.Acceleration(0f, 0f, new Vector3(1f, -2f, 3f), 90f, 90f, 2f);
            Assert.That(acceleration.x, Is.EqualTo(-2f).Within(0.001f));
            Assert.That(acceleration.y, Is.EqualTo(4f).Within(0.001f));
            Assert.That(acceleration.z, Is.Zero);
        }
    }
}
