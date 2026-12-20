using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class RunClockTests
    {
        [Test]
        public void ItCountsOnlyWhileTheRoomRuns()
        {
            var clock = new RunClock();
            clock.Step(RoomPhase.Waiting, 5f);
            clock.Step(RoomPhase.Running, 2f);
            clock.Step(RoomPhase.Waiting, 5f);
            clock.Step(RoomPhase.Running, 1.5f);
            clock.Step(RoomPhase.Finished, 9f);
            Assert.That(clock.Elapsed, Is.EqualTo(3.5f).Within(0.0001f));
        }

        [Test]
        public void ItResumesASavedTimeOnlyBeforeItHasCounted()
        {
            var clock = new RunClock();
            clock.Resume(100f);
            Assert.That(clock.Elapsed, Is.EqualTo(100f));
            clock.Resume(5f);
            Assert.That(clock.Elapsed, Is.EqualTo(100f), "a clock that already holds a time keeps it");
            clock.Step(RoomPhase.Running, 2f);
            Assert.That(clock.Elapsed, Is.EqualTo(102f).Within(0.0001f), "it counts on from the saved time");
        }

        [Test]
        public void ItIgnoresASavedTimeThatMakesNoSense()
        {
            var clock = new RunClock();
            clock.Resume(-3f);
            clock.Resume(float.NaN);
            clock.Resume(float.PositiveInfinity);
            Assert.That(clock.Elapsed, Is.Zero);
        }

        [Test]
        public void TheTimeShowsMinutesSecondsAndTenths()
        {
            Assert.That(RunTimeFormat.Of(0f), Is.EqualTo("0:00.0"));
            Assert.That(RunTimeFormat.Of(65.34f), Is.EqualTo("1:05.3"));
            Assert.That(RunTimeFormat.Of(599.99f), Is.EqualTo("9:59.9"));
        }

        [Test]
        public void FromTheHourItDropsTheTenths()
        {
            Assert.That(RunTimeFormat.Of(3725f), Is.EqualTo("1:02:05"));
        }

        [Test]
        public void ANegativeTimeShowsAsZero()
        {
            Assert.That(RunTimeFormat.Of(-3f), Is.EqualTo("0:00.0"));
        }
    }
}
