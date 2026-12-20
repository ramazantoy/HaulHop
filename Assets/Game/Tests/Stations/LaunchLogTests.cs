using HaulHop.Stations;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Stations
{
    public sealed class LaunchLogTests
    {
        [Test]
        public void ItKeepsTheHighestPointAboveTheStart()
        {
            var log = new LaunchLog();
            log.Begin(new Vector3(0f, 2f, 0f));
            log.Observe(new Vector3(0f, 5f, 3f), false, 0.1f);
            log.Observe(new Vector3(0f, 9f, 6f), false, 0.1f);
            log.Observe(new Vector3(0f, 7f, 9f), false, 0.1f);
            Assert.That(log.Peak, Is.EqualTo(7f));
            Assert.That(log.Flying, Is.True);
        }

        [Test]
        public void ItNotesWhereTheBodyFirstComesDown()
        {
            var log = new LaunchLog();
            log.Begin(Vector3.zero);
            log.Observe(new Vector3(0f, 4f, 10f), false, 0.5f);
            log.Observe(new Vector3(0f, 1f, 20f), true, 0.5f);
            log.Observe(new Vector3(0f, 1f, 24f), true, 0.5f);
            Assert.That(log.HasLanded, Is.True);
            Assert.That(log.Landed, Is.EqualTo(new Vector3(0f, 1f, 20f)));
            Assert.That(log.Flying, Is.False);
        }

        [Test]
        public void AWheelThatGrazesWhatThrewItAsItRisesIsNotALanding()
        {
            var log = new LaunchLog();
            log.Begin(Vector3.zero);
            log.Observe(new Vector3(0f, 0.1f, 0.1f), true, 0.1f);
            log.Observe(new Vector3(0f, 0.8f, 1.2f), false, 0.1f);
            log.Observe(new Vector3(0f, 1.2f, 2.4f), true, 0.1f);
            Assert.That(log.HasLanded, Is.False);
            Assert.That(log.Flying, Is.True);
        }

        [Test]
        public void ANewLaunchStartsOver()
        {
            var log = new LaunchLog();
            log.Begin(Vector3.zero);
            log.Observe(new Vector3(0f, 8f, 5f), false, 1f);
            log.Observe(new Vector3(0f, 0f, 30f), true, 1f);
            log.Begin(Vector3.zero);
            Assert.That(log.HasLanded, Is.False);
            Assert.That(log.Peak, Is.Zero);
            Assert.That(log.HasLaunched, Is.True);
        }
    }
}
