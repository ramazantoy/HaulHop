using HaulHop.UI;
using NUnit.Framework;

namespace HaulHop.Tests.UI
{
    public sealed class DeviceDebounceTests
    {
        private static readonly object _pad = new object();
        private static readonly object _keyboard = new object();

        [Test]
        public void ANewValue_IsPassedOnOnlyAfterItHeldLongEnough()
        {
            var debounce = new DeviceDebounce<object>(0.5f, _pad);

            Assert.That(debounce.Update(_keyboard, 1.0f), Is.SameAs(_pad));
            Assert.That(debounce.Update(_keyboard, 1.4f), Is.SameAs(_pad));
            Assert.That(debounce.Update(_keyboard, 1.5f), Is.SameAs(_keyboard));
        }

        [Test]
        public void AFlickerBackToTheStableValue_StartsTheWaitOver()
        {
            var debounce = new DeviceDebounce<object>(0.5f, _pad);

            debounce.Update(_keyboard, 1.0f);
            debounce.Update(_pad, 1.3f);
            debounce.Update(_keyboard, 1.4f);

            Assert.That(debounce.Update(_keyboard, 1.8f), Is.SameAs(_pad), "0.4 s since the flicker ended");
            Assert.That(debounce.Update(_keyboard, 1.9f), Is.SameAs(_keyboard));
        }

        [Test]
        public void NothingObservedCanBeTheNewValueToo()
        {
            var debounce = new DeviceDebounce<object>(0.5f, _pad);

            debounce.Update(null, 1.0f);

            Assert.That(debounce.Update(null, 1.6f), Is.Null);
        }

        [Test]
        public void TheSameValueNeverChangesAnything()
        {
            var debounce = new DeviceDebounce<object>(0.5f, _pad);

            Assert.That(debounce.Update(_pad, 100f), Is.SameAs(_pad));
        }
    }
}
