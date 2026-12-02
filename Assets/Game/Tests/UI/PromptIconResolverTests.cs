using System.Collections.Generic;
using HaulHop.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HaulHop.Tests.UI
{
    public sealed class PromptIconResolverTests : InputTestFixture
    {
        private const string KEYBOARD_GROUP = "Keyboard&Mouse";
        private const string GAMEPAD_GROUP = "Gamepad";

        private readonly List<PromptIcon> _icons = new List<PromptIcon>();
        private readonly List<Object> _created = new List<Object>();
        private Keyboard _keyboard;
        private Gamepad _gamepad;
        private Sprite _blank;
        private Sprite _keyQ;
        private Sprite _keyE;
        private Sprite _keyW;
        private Sprite _keyS;
        private Sprite _keyEnter;
        private Sprite _xboxLb;
        private Sprite _ps5L1;
        private Sprite _xboxSouth;
        private Sprite _ps5Cross;
        private PromptIcons _set;
        private InputActionMap _map;

        [SetUp]
        public void SetUpDevicesAndIcons()
        {
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _gamepad = InputSystem.AddDevice<Gamepad>();
            _blank = NewSprite();
            _keyQ = NewSprite();
            _keyE = NewSprite();
            _keyW = NewSprite();
            _keyS = NewSprite();
            _keyEnter = NewSprite();
            _xboxLb = NewSprite();
            _ps5L1 = NewSprite();
            _xboxSouth = NewSprite();
            _ps5Cross = NewSprite();
            _set = PromptIcons.Create(_blank,
                (PromptFamily.Keyboard, "q", _keyQ), (PromptFamily.Keyboard, "e", _keyE), (PromptFamily.Keyboard, "w", _keyW),
                (PromptFamily.Keyboard, "s", _keyS), (PromptFamily.Keyboard, "enter", _keyEnter),
                (PromptFamily.Xbox, "leftShoulder", _xboxLb), (PromptFamily.PlayStation5, "leftShoulder", _ps5L1),
                (PromptFamily.Xbox, "buttonSouth", _xboxSouth), (PromptFamily.PlayStation5, "buttonSouth", _ps5Cross));
            _created.Add(_set);
            _map = new InputActionMap("Test");
        }

        [TearDown]
        public void DestroyCreated()
        {
            _map.Dispose();
            foreach (var created in _created)
                Object.DestroyImmediate(created);
            _created.Clear();
        }

        [Test]
        public void ThePadFamilyDecidesWhichPictureOfTheSameButtonShows()
        {
            var action = _map.AddAction("Tab", InputActionType.Button);
            action.AddBinding("<Gamepad>/leftShoulder", groups: GAMEPAD_GROUP);

            PromptIconResolver.Resolve(action, PromptFamily.Xbox, _set, _icons);
            Assert.That(_icons.Count, Is.EqualTo(1));
            Assert.That(_icons[0].Sprite, Is.SameAs(_xboxLb));

            PromptIconResolver.Resolve(action, PromptFamily.PlayStation5, _set, _icons);
            Assert.That(_icons[0].Sprite, Is.SameAs(_ps5L1));
        }

        [Test]
        public void TheKeyboardFamily_TakesTheKeyboardBinding_AndSkipsThePadOne()
        {
            var action = _map.AddAction("Tab", InputActionType.Button);
            action.AddBinding("<Gamepad>/leftShoulder", groups: GAMEPAD_GROUP);
            action.AddBinding("<Keyboard>/q", groups: KEYBOARD_GROUP);

            PromptIconResolver.Resolve(action, PromptFamily.Keyboard, _set, _icons);

            Assert.That(_icons.Count, Is.EqualTo(1));
            Assert.That(_icons[0].Sprite, Is.SameAs(_keyQ));
        }

        [Test]
        public void AGenericBinding_ResolvesToTheControlOfTheDeviceInUse()
        {
            // "*/{Submit}" is how the UI map binds Submit: south button on a pad, Enter on the keyboard.
            var action = _map.AddAction("Submit", InputActionType.Button);
            action.AddBinding("*/{Submit}", groups: "Keyboard&Mouse;Gamepad;Touch");

            PromptIconResolver.Resolve(action, PromptFamily.PlayStation5, _set, _icons);
            Assert.That(_icons[0].Sprite, Is.SameAs(_ps5Cross));

            PromptIconResolver.Resolve(action, PromptFamily.Keyboard, _set, _icons);
            Assert.That(_icons[0].Sprite, Is.SameAs(_keyEnter));
        }

        [Test]
        public void ARebind_IsFollowed()
        {
            var action = _map.AddAction("Tab", InputActionType.Button);
            action.AddBinding("<Keyboard>/q", groups: KEYBOARD_GROUP);

            action.ApplyBindingOverride("<Keyboard>/e");
            PromptIconResolver.Resolve(action, PromptFamily.Keyboard, _set, _icons);

            Assert.That(_icons[0].Sprite, Is.SameAs(_keyE));
        }

        [Test]
        public void ACompositeGivesOneIconPerPart()
        {
            var action = _map.AddAction("Move", InputActionType.Value);
            action.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/s", groups: KEYBOARD_GROUP)
                .With("Positive", "<Keyboard>/w", groups: KEYBOARD_GROUP);

            PromptIconResolver.Resolve(action, PromptFamily.Keyboard, _set, _icons);

            Assert.That(_icons.Count, Is.EqualTo(2));
            Assert.That(_icons[0].Sprite, Is.SameAs(_keyS));
            Assert.That(_icons[1].Sprite, Is.SameAs(_keyW));
        }

        [Test]
        public void ABindingOfAnotherScheme_GivesNothing()
        {
            var action = _map.AddAction("Tab", InputActionType.Button);
            action.AddBinding("<Gamepad>/leftShoulder", groups: GAMEPAD_GROUP);

            PromptIconResolver.Resolve(action, PromptFamily.Keyboard, _set, _icons);

            Assert.That(_icons, Is.Empty);
        }

        [Test]
        public void AControlWithoutAPicture_GetsTheBlankKeyWithItsName()
        {
            var icon = PromptIconResolver.For(_keyboard.f9Key, PromptFamily.Keyboard, _set);

            Assert.That(icon.Sprite, Is.Null);
            Assert.That(icon.Text, Is.Not.Empty);
        }

        [TestCase("A", "q", ExpectedResult = "a", Description = "AZERTY: the key in Q's place prints A")]
        [TestCase("Z", "w", ExpectedResult = "z", Description = "AZERTY: W's place prints Z")]
        [TestCase("Q", "q", ExpectedResult = "q")]
        [TestCase("-", "minus", ExpectedResult = "-")]
        [TestCase("&", "1", ExpectedResult = "&", Description = "AZERTY: the 1 key prints & unshifted; no picture, so the blank key shows it")]
        [TestCase("Enter", "enter", ExpectedResult = "enter")]
        [TestCase(" ", "space", ExpectedResult = "space")]
        [TestCase(null, "leftShoulder", ExpectedResult = "leftShoulder")]
        public string TheSpriteKey_IsTheCharacterAKeyPrints_ElseItsControlPath(string displayName, string controlPath) =>
            PromptIconResolver.SpriteKey(displayName, controlPath);

        private Sprite NewSprite()
        {
            var texture = new Texture2D(2, 2);
            var sprite = Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero);
            _created.Add(texture);
            _created.Add(sprite);
            return sprite;
        }
    }
}
