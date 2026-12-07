using HaulHop.Network;
using NUnit.Framework;

namespace HaulHop.Tests.Network
{
    public sealed class LatencyProbeTests
    {
        [Test]
        public void TheFirstAnswerIsTheValue()
        {
            var probe = new LatencyProbe();
            probe.Sent(3, 1f);

            probe.Applied(3, 1.2f);

            Assert.That(probe.HasSample, Is.True);
            Assert.That(probe.Seconds, Is.EqualTo(0.2f).Within(0.0001f));
        }

        [Test]
        public void LaterAnswersMoveItGradually()
        {
            var probe = new LatencyProbe();
            probe.Sent(1, 0f);
            probe.Applied(1, 0.1f);
            probe.Sent(2, 1f);

            probe.Applied(2, 1.2f);

            Assert.That(probe.Seconds, Is.EqualTo(0.11f).Within(0.0001f));
        }

        [Test]
        public void RepeatedAndUnknownAnswersAreIgnored()
        {
            var probe = new LatencyProbe();
            probe.Applied(7, 5f);

            Assert.That(probe.HasSample, Is.False);

            probe.Sent(1, 0f);
            probe.Applied(1, 0.1f);
            probe.Applied(1, 3f);
            probe.Applied(513, 3f);

            Assert.That(probe.Seconds, Is.EqualTo(0.1f).Within(0.0001f));
        }
    }
}
