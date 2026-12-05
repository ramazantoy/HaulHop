using HaulHop.Crane;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Crane
{
    public sealed class MagnetPickTests
    {
        private static readonly Vector3 _face = new Vector3(0f, 5f, 0f);

        [Test]
        public void TheNearestPointBelowIsPicked() =>
            Assert.That(Pick(_face + Vector3.down * 0.5f, _face + Vector3.down * 0.2f), Is.EqualTo(1));

        [Test]
        public void APointOutOfRangeIsNot() => Assert.That(Pick(_face + Vector3.down * 0.7f), Is.EqualTo(-1));

        [Test]
        public void APointAboveTheFaceIsNot() => Assert.That(Pick(_face + Vector3.up * 0.2f), Is.EqualTo(-1));

        [Test]
        public void APointOffToTheSideBeyondTheAngleIsNot() =>
            Assert.That(Pick(_face + new Vector3(0.4f, -0.1f, 0f)), Is.EqualTo(-1));

        [Test]
        public void ATouchingPointIsPickedFromAnySide() => Assert.That(Pick(_face + Vector3.up * 0.01f), Is.Zero);

        [Test]
        public void OnlyTheCountedEntriesAreCandidates() =>
            Assert.That(MagnetPick.Nearest(_face, Vector3.down, new[] { _face }, 0, 0.6f, 60f), Is.EqualTo(-1));

        private static int Pick(params Vector3[] points) =>
            MagnetPick.Nearest(_face, Vector3.down, points, points.Length, 0.6f, 60f);
    }
}
