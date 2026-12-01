using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class CreditsScrollTests
    {
        [Test]
        public void ItMovesBySpeedTimesTime() =>
            Assert.That(CreditsScroll.Advance(100f, 0.5f, 70f, 1000f), Is.EqualTo(135f).Within(0.001f));

        [Test]
        public void ItStartsOverOnceItHasGonePastTheEnd() =>
            Assert.That(CreditsScroll.Advance(990f, 0.5f, 70f, 1000f), Is.EqualTo(0f));

        [Test]
        public void ReachingTheEndExactlyStartsOver() =>
            Assert.That(CreditsScroll.Advance(965f, 0.5f, 70f, 1000f), Is.EqualTo(0f));

        [Test]
        public void WithoutALayoutItStaysAtTheStart() =>
            Assert.That(CreditsScroll.Advance(50f, 1f, 70f, 0f), Is.EqualTo(0f));

        [Test]
        public void ANoTimeStepDoesNotMove() =>
            Assert.That(CreditsScroll.Advance(100f, 0f, 70f, 1000f), Is.EqualTo(100f));
    }
}
