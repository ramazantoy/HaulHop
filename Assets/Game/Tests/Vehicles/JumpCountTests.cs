using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class JumpCountTests
    {
        private GameObject _vehicle;
        private Rigidbody _body;
        private BuggyAbilitiesConfig _config;
        private BuggyAbilities _abilities;

        [SetUp]
        public void SetUp()
        {
            _vehicle = new GameObject("Buggy");
            _body = _vehicle.AddComponent<Rigidbody>();
            _config = ScriptableObject.CreateInstance<BuggyAbilitiesConfig>();
            _abilities = new BuggyAbilities(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_vehicle);
            Object.DestroyImmediate(_config);
        }

        private void Step(bool jumpPressed, int grounded = 4, bool carried = false, float deltaTime = 0.02f) =>
            _abilities.Step(_body, VehicleControls.Parked, jumpPressed, grounded, 0f, 20f, carried, deltaTime);

        [Test]
        public void ACompletedJumpCountsOnce()
        {
            Step(true);

            Assert.That(_abilities.JumpCount, Is.EqualTo(1));
        }

        [Test]
        public void NoJumpPressedIsNotCounted()
        {
            Step(false);

            Assert.That(_abilities.JumpCount, Is.EqualTo(0));
        }

        [Test]
        public void AJumpTheTyresCannotMakeIsNotCounted()
        {
            Step(true, grounded: 0);
            Assert.That(_abilities.JumpCount, Is.EqualTo(0), "in the air");

            Step(true);
            Step(true);
            Assert.That(_abilities.JumpCount, Is.EqualTo(1), "the second press waits for the cooldown");
        }

        [Test]
        public void HangingFromTheCraneThereIsNoJump()
        {
            Step(true, carried: true);

            Assert.That(_abilities.JumpCount, Is.EqualTo(0));
        }

        [Test]
        public void TheCountWrapsLikeAnyOtherFeelCounter()
        {
            for (var i = 0; i < FeelCounter.Mask + 1; i++)
            {
                Step(true);
                Step(false, deltaTime: _config.JumpCooldown + 0.1f);
            }

            Assert.That(_abilities.JumpCount, Is.EqualTo(0));
        }
    }
}
