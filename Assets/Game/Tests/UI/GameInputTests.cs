using System.Collections.Generic;
using System.Linq;
using AF.Input;
using HaulHop.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace HaulHop.Tests.UI
{
    /// <summary>The game's input modes against the real Controls.inputactions, and the menu shortcuts bound in it.</summary>
    public sealed class GameInputTests : InputTestFixture
    {
        private const string CONTROLS = "Assets/Game/Input/Controls.inputactions";

        private readonly List<System.IDisposable> _subscriptions = new List<System.IDisposable>();
        private InputActionAsset _controls;
        private Gamepad _gamepad;
        private Keyboard _keyboard;

        [SetUp]
        public void SetUpControls()
        {
            _controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>(CONTROLS);
            Assert.That(_controls, Is.Not.Null, CONTROLS);
            _gamepad = InputSystem.AddDevice<Gamepad>();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [TearDown]
        public void DisableControls()
        {
            foreach (var subscription in _subscriptions)
                subscription.Dispose();
            _subscriptions.Clear();
            _controls.Disable();
        }

        [TestCaseSource(nameof(AllModes))]
        public void EveryMapOfAMode_ExistsInTheAsset(InputMode mode)
        {
            var missing = mode.Maps.Where(map => _controls.FindActionMap(map) == null).ToList();

            Assert.That(missing, Is.Empty, $"Maps of '{mode}' that Controls.inputactions does not have");
        }

        [Test]
        public void TheMenusAndThePauseUseOnlyTheUiMap()
        {
            Assert.That(InputModes.Menu.Maps, Is.EqualTo(new[] { "UI" }));
            Assert.That(InputModes.Paused.Maps, Is.EqualTo(new[] { "UI" }));
        }

        [Test]
        public void Driving_HasNoUiMap_SoTheStickAndAMoveNoFocus()
        {
            Assert.That(InputModes.Gameplay.Maps, Is.EqualTo(new[] { "Gameplay" }));
        }

        [Test]
        public void TheGameOptions_PauseWithTheUiMode()
        {
            var options = InputModes.CreateOptions();

            Assert.That(options.Paused, Is.SameAs(InputModes.Paused));
        }

        [Test]
        public void TheShoulderButtons_DriveTheTabActions()
        {
            var previous = Count(UiActions.TAB_PREVIOUS);
            var next = Count(UiActions.TAB_NEXT);
            _controls.FindActionMap("UI").Enable();

            PressAndRelease(_gamepad.leftShoulder);
            PressAndRelease(_gamepad.rightShoulder);
            PressAndRelease(_gamepad.rightShoulder);

            Assert.That(previous(), Is.EqualTo(1));
            Assert.That(next(), Is.EqualTo(2));
        }

        [Test]
        public void QAndE_DriveTheTabActionsOnTheKeyboard()
        {
            var previous = Count(UiActions.TAB_PREVIOUS);
            var next = Count(UiActions.TAB_NEXT);
            _controls.FindActionMap("UI").Enable();

            PressAndRelease(_keyboard.qKey);
            PressAndRelease(_keyboard.eKey);

            Assert.That(previous(), Is.EqualTo(1));
            Assert.That(next(), Is.EqualTo(1));
        }

        [Test]
        public void TheNorthButtonAndR_ResetTheDefaults()
        {
            var defaults = Count(UiActions.DEFAULTS);
            _controls.FindActionMap("UI").Enable();

            PressAndRelease(_gamepad.buttonNorth);
            PressAndRelease(_keyboard.rKey);

            Assert.That(defaults(), Is.EqualTo(2));
        }

        [Test]
        public void TheNorthButton_DoesNotPressSubmitOrCancel()
        {
            var submit = Count(UiActions.SUBMIT);
            var cancel = Count(UiActions.CANCEL);
            _controls.FindActionMap("UI").Enable();

            PressAndRelease(_gamepad.buttonNorth);

            Assert.That(submit(), Is.EqualTo(0));
            Assert.That(cancel(), Is.EqualTo(0));
        }

        [Test]
        public void TheSouthAndEastButtons_AreSubmitAndCancel()
        {
            var submit = Count(UiActions.SUBMIT);
            var cancel = Count(UiActions.CANCEL);
            _controls.FindActionMap("UI").Enable();

            PressAndRelease(_gamepad.buttonSouth);
            PressAndRelease(_gamepad.buttonEast);

            Assert.That(submit(), Is.EqualTo(1));
            Assert.That(cancel(), Is.EqualTo(1));
        }

        [Test]
        public void TheGamepadScheme_NeedsNoMouse_SoTheCursorIsHiddenWhileItIsUsed()
        {
            var scheme = _controls.controlSchemes.First(candidate => candidate.name == "Gamepad");

            var mouse = scheme.deviceRequirements.Where(requirement =>
            {
                var layout = InputControlPath.TryGetDeviceLayout(requirement.controlPath);
                return layout != null && InputSystem.IsFirstLayoutBasedOnSecond(layout, "Mouse");
            });

            Assert.That(mouse, Is.Empty);
        }

        private static IEnumerable<InputMode> AllModes() => new[] { InputModes.Menu, InputModes.Paused, InputModes.Gameplay };

        /// <summary>Counts performed callbacks of an action; the returned function reads the count.</summary>
        private System.Func<int> Count(string path)
        {
            var count = 0;
            _subscriptions.Add(_controls.FindAction(path, throwIfNotFound: true).Subscribe(_ => count++));
            return () => count;
        }
    }
}
