using System.Globalization;
using System.Linq;
using AF.Settings;
using HaulHop.Menu;
using NUnit.Framework;
using UnityEngine;

namespace HaulHop.Tests.Menu
{
    public sealed class SettingsFormatTests
    {
        [Test]
        public void ResolutionIsWidthByHeight() =>
            Assert.That(SettingsFormat.Resolution(new Vector2Int(1920, 1080)), Is.EqualTo("1920 × 1080"));

        [Test]
        public void NoFrameLimitReadsAsUnlimited_AndALimitAsItsNumber()
        {
            Assert.That(SettingsFormat.FrameRate(0, "Unlimited"), Is.EqualTo("Unlimited"));
            Assert.That(SettingsFormat.FrameRate(144, "Unlimited"), Is.EqualTo("144"));
        }

        [Test]
        public void EveryWindowModeHasItsOwnKey()
        {
            var modes = new[] { WindowMode.Windowed, WindowMode.Borderless, WindowMode.Exclusive };
            var keys = modes.Select(SettingsFormat.WindowModeKey).ToList();
            Assert.That(keys, Is.Unique);
            Assert.That(keys, Is.EquivalentTo(new[] { UiText.WINDOW_WINDOWED, UiText.WINDOW_BORDERLESS, UiText.WINDOW_EXCLUSIVE }));
        }

        [Test]
        public void LanguageIsItsOwnNameCapitalized()
        {
            var turkish = CultureInfo.GetCultureInfo("tr");
            var english = CultureInfo.GetCultureInfo("en");
            Assert.That(SettingsFormat.Language(turkish, "tr"), Is.EqualTo("Türkçe"));
            Assert.That(SettingsFormat.Language(english, "en"), Is.EqualTo("English"));
        }

        [Test]
        public void LanguageCapitalizesInItsOwnCasing()
        {
            // A native name starting with a lower-case letter gets the capital of its own culture.
            var culture = CultureInfo.GetCultureInfo("fr");
            Assert.That(SettingsFormat.Language(culture, "fr"), Is.EqualTo("Français"));
        }

        [Test]
        public void LanguageWithoutCultureUsesTheFallback() =>
            Assert.That(SettingsFormat.Language(null, "Klingon"), Is.EqualTo("Klingon"));
    }
}
