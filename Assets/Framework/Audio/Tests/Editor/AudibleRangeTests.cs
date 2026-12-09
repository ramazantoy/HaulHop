using NUnit.Framework;

namespace AF.Audio.Tests
{
    public class AudibleRangeTests
    {
        [Test]
        public void WithoutAVoice_StartsOnlyWithinTheRange()
        {
            Assert.IsTrue(AudibleRange.Next(false, 29.9f, 30f, 5f));
            Assert.IsTrue(AudibleRange.Next(false, 30f, 30f, 5f));
            Assert.IsFalse(AudibleRange.Next(false, 30.1f, 30f, 5f), "The margin is for keeping a voice, not for getting one.");
        }

        [Test]
        public void WithAVoice_KeepsItUntilBeyondTheMargin()
        {
            Assert.IsTrue(AudibleRange.Next(true, 34.9f, 30f, 5f));
            Assert.IsTrue(AudibleRange.Next(true, 35f, 30f, 5f));
            Assert.IsFalse(AudibleRange.Next(true, 35.1f, 30f, 5f));
        }

        [Test]
        public void OnTheEdge_DoesNotSwitchBackAndForth()
        {
            // Walking out and back across the range: one start, one stop.
            var audible = false;
            var changes = 0;
            foreach (var distance in new[] { 28f, 31f, 33f, 30.5f, 34f, 36f, 31f, 29f })
            {
                var next = AudibleRange.Next(audible, distance, 30f, 5f);
                if (next != audible)
                    changes++;
                audible = next;
            }

            Assert.AreEqual(3, changes, "On at 28, off at 36, on again at 29.");
        }

        [Test]
        public void NoMargin_IsAPlainRange_AndANegativeOneIsIgnored()
        {
            Assert.IsFalse(AudibleRange.Next(true, 30.1f, 30f, 0f));
            Assert.IsFalse(AudibleRange.Next(true, 30.1f, 30f, -5f));
            Assert.IsTrue(AudibleRange.Next(true, 29.9f, 30f, -5f));
        }
    }
}
