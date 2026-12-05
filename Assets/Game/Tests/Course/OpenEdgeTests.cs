using System.Linq;
using HaulHop.Course;
using NUnit.Framework;

namespace HaulHop.Tests.Course
{
    public sealed class OpenEdgeTests
    {
        private static readonly OpenEdge Edge = new OpenEdge(7, -15f);

        private static float[] Heights(float beyond, float floor = 10f) =>
            Enumerable.Range(0, 200).Select(i => Edge.Height(i * 3f, i * 1.7f, beyond, floor)).ToArray();

        [Test]
        public void TheLipStaysAtTheRoadsHeight() => Assert.That(Heights(OpenEdge.LipWidth), Is.All.EqualTo(10f));

        [Test]
        public void BeyondTheCliffLiesTheBasin() => Assert.That(Heights(OpenEdge.FullDrop), Is.All.EqualTo(-15f).Within(0.001f));

        [Test]
        public void BetweenThemTheCliffIsCraggyAndStaysWithinTheDrop()
        {
            var heights = Heights(OpenEdge.LipWidth + 3f);
            Assert.That(heights, Is.All.InRange(-15f, 10f));
            Assert.That(heights.Max() - heights.Min(), Is.GreaterThan(3f));
        }

        [Test]
        public void ARoadBelowTheBasinGetsNoWallUpToIt() => Assert.That(Heights(30f, -20f), Is.All.EqualTo(-20f));
    }
}
