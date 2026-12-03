using System.Linq;
using HaulHop.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Vehicles
{
    public sealed class ShellShapeTests
    {
        private static readonly Vector3 _center = new Vector3(0f, 1f, 0.5f);
        private static readonly Vector3 _size = new Vector3(2f, 1f, 4f);

        [Test]
        public void TheShellStaysInsideTheBox()
        {
            var bounds = new Bounds(_center, _size + Vector3.one * 0.0001f);
            Assert.That(ShellShape.Corners(_center, _size, 0.3f).All(bounds.Contains), Is.True);
        }

        [Test]
        public void TheBottomIsInsetByTheChamfer()
        {
            var corners = ShellShape.Corners(_center, _size, 0.3f);
            var bottom = corners.Where(c => Mathf.Approximately(c.y, 0.5f)).ToArray();
            Assert.That(bottom.Length, Is.EqualTo(4));
            Assert.That(bottom.Max(c => c.x), Is.EqualTo(0.7f).Within(0.0001f));
            Assert.That(bottom.Max(c => c.z), Is.EqualTo(2.2f).Within(0.0001f));
        }

        [Test]
        public void TheSidesStartAboveTheChamfer()
        {
            var corners = ShellShape.Corners(_center, _size, 0.3f);
            var widest = corners.Where(c => Mathf.Approximately(Mathf.Abs(c.x), 1f)).ToArray();
            Assert.That(widest.Length, Is.EqualTo(8));
            Assert.That(widest.Min(c => c.y), Is.EqualTo(0.8f).Within(0.0001f));
        }

        [Test]
        public void ZeroChamferIsThePlainBox()
        {
            var corners = ShellShape.Corners(_center, _size, 0f);
            Assert.That(corners.Count(c => Mathf.Approximately(c.y, 0.5f) && Mathf.Approximately(Mathf.Abs(c.x), 1f)), Is.EqualTo(8));
        }

        [Test]
        public void AnOversizedChamferIsClamped()
        {
            var corners = ShellShape.Corners(_center, _size, 10f);
            var limit = ShellShape.MaxChamferShare * 1f;
            Assert.That(corners.Min(c => c.y), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(corners.Where(c => Mathf.Approximately(c.y, 0.5f)).Max(c => c.x), Is.EqualTo(1f - limit).Within(0.0001f));
        }
    }
}
