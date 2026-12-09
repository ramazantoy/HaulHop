using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class EngineVoiceTests
    {
        private VehicleFxConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<VehicleFxConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void AtIdle_OnlyTheIdleLayerSounds()
        {
            var mix = EngineVoice.Compute(0f, 0f, false, _config);

            Assert.That(mix.IdleVolume, Is.EqualTo(1f).Within(0.001f));
            Assert.That(mix.LoadVolume, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void AsTheEngineSpeedsUp_BothPitchesRise_AndTheIdleLayerFades()
        {
            var slow = EngineVoice.Compute(0.1f, 0f, false, _config);
            var fast = EngineVoice.Compute(0.9f, 0f, false, _config);

            Assert.That(fast.IdlePitch, Is.GreaterThan(slow.IdlePitch));
            Assert.That(fast.LoadPitch, Is.GreaterThan(slow.LoadPitch));
            Assert.That(fast.IdleVolume, Is.LessThan(slow.IdleVolume));
            Assert.That(fast.LoadVolume, Is.GreaterThan(slow.LoadVolume));
        }

        [Test]
        public void TheThrottleBringsTheLoadLayerUp_AndReleasingItLeavesTheCoastShare()
        {
            var coasting = EngineVoice.Compute(0.6f, 0f, false, _config);
            var pushing = EngineVoice.Compute(0.6f, 1f, false, _config);
            var reversing = EngineVoice.Compute(0.6f, -1f, false, _config);

            Assert.That(coasting.LoadVolume, Is.EqualTo(pushing.LoadVolume * _config.CoastShare).Within(0.001f));
            Assert.That(reversing.LoadVolume, Is.EqualTo(pushing.LoadVolume).Within(0.001f));
        }

        [Test]
        public void AParkedVehicleHasNoThrottle()
        {
            var parked = EngineVoice.Compute(0.6f, 1f, true, _config);
            var coasting = EngineVoice.Compute(0.6f, 0f, false, _config);

            Assert.That(parked.LoadVolume, Is.EqualTo(coasting.LoadVolume).Within(0.001f));
        }

        [Test]
        public void EngineSpeedOutsideItsRangeIsClamped()
        {
            var top = EngineVoice.Compute(1f, 1f, false, _config);
            var beyond = EngineVoice.Compute(5f, 1f, false, _config);

            Assert.That(beyond.LoadPitch, Is.EqualTo(top.LoadPitch).Within(0.0001f));
            Assert.That(beyond.IdleVolume, Is.EqualTo(top.IdleVolume).Within(0.0001f));
        }
    }
}
