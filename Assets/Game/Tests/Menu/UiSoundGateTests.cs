using HaulHop.Menu;
using NUnit.Framework;

namespace HaulHop.Tests.Menu
{
    public sealed class UiSoundGateTests
    {
        private const float Silence = 0.25f;

        [Test]
        public void TheFocusTheScreenStartsWithIsSilent()
        {
            var gate = new UiSoundGate(Silence, 10f);
            Assert.That(gate.AllowsFocus(10f), Is.False);
            Assert.That(gate.AllowsFocus(10.2f), Is.False);
        }

        [Test]
        public void FocusMovedAfterTheWindowIsHeard()
        {
            var gate = new UiSoundGate(Silence, 10f);
            Assert.That(gate.AllowsFocus(10.25f), Is.True);
            Assert.That(gate.AllowsFocus(30f), Is.True);
        }

        [Test]
        public void APressSilencesTheFocusThatFollows()
        {
            var gate = new UiSoundGate(Silence, 0f);
            gate.Silence(5f);
            Assert.That(gate.AllowsFocus(5.1f), Is.False);
            Assert.That(gate.AllowsFocus(5.25f), Is.True);
        }
    }
}
