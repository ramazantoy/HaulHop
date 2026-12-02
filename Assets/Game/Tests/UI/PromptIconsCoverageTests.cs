using System;
using System.Collections.Generic;
using System.Linq;
using HaulHop.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace HaulHop.Tests.UI
{
    /// <summary>
    /// The real PromptIcons.asset against the Input System's own control lists: a rebind screen may bind any key or button, so each
    /// one that Kenney's pack has art for must be in the set; the rest show as a blank key with their name.
    /// </summary>
    public sealed class PromptIconsCoverageTests : InputTestFixture
    {
        private const string ICONS = "Assets/Game/UI/Prompts/PromptIcons.asset";

        // Keys the pack has no picture for. They are drawn as the blank key with the name the keyboard layout gives them.
        private static readonly HashSet<Key> _withoutPicture = new HashSet<Key>
        {
            Key.None, Key.IMESelected, Key.ContextMenu, Key.OEM1, Key.OEM2, Key.OEM3, Key.OEM4, Key.OEM5, Key.NumpadDivide,
            Key.NumpadMultiply, Key.NumpadMinus, Key.NumpadPeriod, Key.NumpadEquals, Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3,
            Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9, Key.MediaPlayPause, Key.MediaRewind,
            Key.MediaForward,
        };

        private PromptIcons _icons;
        private HashSet<(PromptFamily, string)> _controls;

        [SetUp]
        public void LoadIcons()
        {
            _icons = AssetDatabase.LoadAssetAtPath<PromptIcons>(ICONS);
            Assert.That(_icons, Is.Not.Null, ICONS);
            _controls = new HashSet<(PromptFamily, string)>(_icons.Controls);
        }

        [Test]
        public void TheBlankKeyIsSet() => Assert.That(_icons.BlankKey, Is.Not.Null);

        [Test]
        public void EveryEntryHasASprite()
        {
            var missing = _icons.Controls.Where(entry => !_icons.TryGet(entry.Family, entry.Control, out _)).ToList();

            Assert.That(missing, Is.Empty);
        }

        [TestCase(PromptFamily.Xbox)]
        [TestCase(PromptFamily.PlayStation4)]
        [TestCase(PromptFamily.PlayStation5)]
        public void EveryButtonStickAndDpadOfAGamepad_HasAPicture(PromptFamily family)
        {
            var gamepad = InputSystem.AddDevice<Gamepad>();

            var missing = gamepad.allControls
                .Where(control => control is ButtonControl || control is StickControl || control is DpadControl)
                .Select(control => control.path.Substring(gamepad.path.Length + 1))
                .Where(path => !_controls.Contains((family, path)))
                .ToList();

            Assert.That(missing, Is.Empty, $"{family} controls without a picture");
        }

        [Test]
        public void EveryPlayStationPad_HasItsOwnOptionsShareAndTouchpad()
        {
            foreach (var family in new[] { PromptFamily.PlayStation4, PromptFamily.PlayStation5 })
            {
                foreach (var control in new[] { "start", "select", "touchpadButton" })
                    Assert.That(_controls, Contains.Item((family, control)), family.ToString());
            }

            Assert.That(_icons.TryGet(PromptFamily.PlayStation4, "start", out var options4), Is.True);
            Assert.That(_icons.TryGet(PromptFamily.PlayStation5, "select", out var create5), Is.True);
            Assert.That(_icons.TryGet(PromptFamily.PlayStation4, "select", out var share4), Is.True);
            Assert.That(create5, Is.Not.SameAs(share4), "PlayStation 5 has Create where PlayStation 4 has Share");
            Assert.That(options4, Is.Not.Null);
        }

        [Test]
        public void EveryKeyThePackHasArtFor_HasAPicture()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();

            var missing = Enum.GetValues(typeof(Key)).Cast<Key>()
                .Where(key => !_withoutPicture.Contains(key) && !IsBeyondF12(key))
                .Select(key => keyboard[key])
                .Where(control => !_controls.Contains((PromptFamily.Keyboard, control.name)) &&
                                  !_controls.Contains((PromptFamily.Keyboard, control.displayName.ToLowerInvariant())))
                .Select(control => control.name)
                .ToList();

            Assert.That(missing, Is.Empty, "Keys without a picture (add art, or list them in _withoutPicture)");
        }

        // F13 and up exist on few keyboards; the pack stops at F12.
        private static bool IsBeyondF12(Key key)
        {
            var name = key.ToString();
            return name.Length > 1 && name[0] == 'F' && int.TryParse(name.Substring(1), out var number) && number > 12;
        }

        [Test]
        public void EveryMouseButtonAndTheWheel_HasAPicture()
        {
            var mouse = InputSystem.AddDevice<Mouse>();

            var missing = new[] { mouse.leftButton, mouse.rightButton, mouse.middleButton, mouse.forwardButton, mouse.backButton }
                .Select(control => control.name)
                .Concat(new[] { "scroll", "scroll/up", "scroll/down" })
                .Where(name => !_controls.Contains((PromptFamily.Keyboard, name)))
                .ToList();

            Assert.That(missing, Is.Empty);
        }
    }
}
