using HaulHop.Network;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Network
{
    public sealed class HangSteadinessTests
    {
        [Test]
        public void ALoadThatStaysPutDoesNotShake()
        {
            var steadiness = new HangSteadiness(4);

            steadiness.Add(Vector3.down);
            steadiness.Add(Vector3.down);

            Assert.That(steadiness.Worst, Is.Zero);
        }

        [Test]
        public void TheWorstStepStaysForTheWindow()
        {
            var steadiness = new HangSteadiness(3);
            steadiness.Add(Vector3.zero);
            steadiness.Add(new Vector3(0.02f, 0f, 0f));
            steadiness.Add(new Vector3(0.02f, 0f, 0f));
            steadiness.Add(new Vector3(0.025f, 0f, 0f));

            Assert.That(steadiness.Worst, Is.EqualTo(0.02f).Within(0.00001f));

            steadiness.Add(new Vector3(0.025f, 0f, 0f));

            Assert.That(steadiness.Worst, Is.EqualTo(0.005f).Within(0.00001f), "the big step has left the window");
        }

        [Test]
        public void ClearingStartsTheNextHoldFromNothing()
        {
            var steadiness = new HangSteadiness(4);
            steadiness.Add(Vector3.zero);
            steadiness.Add(Vector3.one);

            steadiness.Clear();
            steadiness.Add(new Vector3(9f, 0f, 0f));

            Assert.That(steadiness.Worst, Is.Zero);
        }
    }
}
