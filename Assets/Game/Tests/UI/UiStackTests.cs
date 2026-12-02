using System;
using System.Collections.Generic;
using AF.Input;
using HaulHop.UI;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace HaulHop.Tests.UI
{
    public sealed class UiStackTests
    {
        private readonly List<string> _log = new List<string>();
        private FakeInput _input;
        private Focusable _focus;
        private UiStack _stack;

        [SetUp]
        public void SetUp()
        {
            _log.Clear();
            _input = new FakeInput();
            _focus = null;
            _stack = new UiStack(() => _focus, _input, InputModes.Menu);
        }

        [TearDown]
        public void TearDown() => _stack.Dispose();

        [Test]
        public void PushingAScreen_HidesTheOneBelow_AndShowsItselfWithTheDefaultFocus()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);

            _stack.Push(main);
            _stack.Push(settings);

            Assert.That(_log, Is.EqualTo(new[] { "main.show(default)", "main.hide", "settings.show(default)" }));
            Assert.That(_stack.Top, Is.SameAs(settings));
        }

        [Test]
        public void PushingAModal_DisablesTheOneBelow_AndKeepsItVisible()
        {
            var main = new FakePanel("main", _log);
            var quit = new FakePanel("quit", _log) { Kind = UiPanelKind.Modal };

            _stack.Push(main);
            _stack.Push(quit);

            Assert.That(_log, Is.EqualTo(new[] { "main.show(default)", "main.interactable(False)", "quit.show(default)" }));
        }

        [Test]
        public void Popping_ReturnsTheFocusTheLowerPanelHadWhenItWasCovered()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            _stack.Push(main);
            _focus = main.Credits;
            _stack.Push(settings);
            _log.Clear();

            _stack.Pop();

            Assert.That(_log, Is.EqualTo(new[] { "settings.hide", "main.show(credits)", "settings.closed" }));
        }

        [Test]
        public void PoppingAModal_EnablesTheLowerPanelBeforeFocusingIt()
        {
            var main = new FakePanel("main", _log);
            var quit = new FakePanel("quit", _log) { Kind = UiPanelKind.Modal };
            _stack.Push(main);
            _focus = main.Credits;
            _stack.Push(quit);
            _log.Clear();

            _stack.Pop();

            Assert.That(_log, Is.EqualTo(new[] { "quit.hide", "main.interactable(True)", "main.show(credits)", "quit.closed" }));
        }

        [Test]
        public void Popping_FallsBackToTheDefaultFocus_WhenTheRememberedControlCannotTakeIt()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            _stack.Push(main);
            _focus = main.Credits;
            _stack.Push(settings);
            main.Credits.SetEnabled(false);
            _log.Clear();

            _stack.Pop();

            Assert.That(_log, Contains.Item("main.show(play)"));
        }

        [Test]
        public void Popping_FallsBackToTheDefaultFocus_WhenTheRememberedControlIsOutsideThePanel()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            _stack.Push(main);
            _focus = new Button();
            _stack.Push(settings);
            _log.Clear();

            _stack.Pop();

            Assert.That(_log, Contains.Item("main.show(play)"));
        }

        [Test]
        public void Popping_WithNothingRemembered_UsesTheDefaultFocus()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            _stack.Push(main);
            _stack.Push(settings);
            _log.Clear();

            _stack.Pop();

            Assert.That(_log, Contains.Item("main.show(play)"));
        }

        [Test]
        public void Back_PopsWhenThePanelSaysSo()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            _stack.Push(main);
            _stack.Push(settings);

            _stack.Back();

            Assert.That(_stack.Top, Is.SameAs(main));
            Assert.That(_stack.Count, Is.EqualTo(1));
        }

        [Test]
        public void Back_DoesNothingMoreWhenThePanelHandlesItself()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log) { BackResult = UiBack.Handled };
            _stack.Push(main);
            _stack.Push(settings);

            _stack.Back();

            Assert.That(_stack.Top, Is.SameAs(settings));
        }

        [Test]
        public void Back_NeverPopsThePanelAtTheBottom()
        {
            var main = new FakePanel("main", _log);
            _stack.Push(main);

            _stack.Back();

            Assert.That(_stack.Top, Is.SameAs(main));
            Assert.That(_input.Live, Is.EqualTo(1));
        }

        [Test]
        public void Back_OnAnEmptyStack_DoesNothing()
        {
            Assert.DoesNotThrow(() => _stack.Back());
            Assert.That(_stack.Pop(), Is.False);
        }

        [Test]
        public void ThePanelAskedForOnBackCanPushAnotherOne()
        {
            var quit = new FakePanel("quit", _log) { Kind = UiPanelKind.Modal };
            var main = new FakePanel("main", _log);
            main.OnBack = () =>
            {
                _stack.Push(quit);
                return UiBack.Handled;
            };
            _stack.Push(main);

            _stack.Back();

            Assert.That(_stack.Top, Is.SameAs(quit));
            Assert.That(_stack.Count, Is.EqualTo(2));
        }

        [Test]
        public void PushingTheSamePanelTwice_Throws()
        {
            var main = new FakePanel("main", _log);
            _stack.Push(main);

            Assert.Throws<InvalidOperationException>(() => _stack.Push(main));
        }

        [Test]
        public void TheUiInputMode_IsHeldWhileAnyPanelIsOpen()
        {
            var main = new FakePanel("main", _log);
            var settings = new FakePanel("settings", _log);
            Assert.That(_input.Live, Is.EqualTo(0));

            _stack.Push(main);
            _stack.Push(settings);
            Assert.That(_input.Live, Is.EqualTo(1), "One request however many panels.");
            Assert.That(_input.LastMode, Is.SameAs(InputModes.Menu));

            _stack.Pop();
            Assert.That(_input.Live, Is.EqualTo(1));
            _stack.Pop();
            Assert.That(_input.Live, Is.EqualTo(0));
        }

        [Test]
        public void Disposing_ReleasesTheInputMode()
        {
            _stack.Push(new FakePanel("main", _log));

            _stack.Dispose();

            Assert.That(_input.Live, Is.EqualTo(0));
        }

        [Test]
        public void Changed_IsRaisedOnPushAndPop()
        {
            var count = 0;
            _stack.Changed += () => count++;

            _stack.Push(new FakePanel("main", _log));
            _stack.Push(new FakePanel("settings", _log));
            _stack.Pop();

            Assert.That(count, Is.EqualTo(3));
        }

        private sealed class FakeInput : IInputModeService
        {
            public int Live { get; private set; }

            public InputMode LastMode { get; private set; }

            public InputMode Current => LastMode;

            public IReadOnlyList<InputMode> Requests => Array.Empty<InputMode>();

            public bool ConfineCursor { get; set; }

            public IDisposable Request(InputMode mode)
            {
                LastMode = mode;
                Live++;
                return new Handle(this);
            }

            private sealed class Handle : IDisposable
            {
                private FakeInput _owner;

                public Handle(FakeInput owner) => _owner = owner;

                public void Dispose()
                {
                    if (_owner == null)
                        return;
                    _owner.Live--;
                    _owner = null;
                }
            }
        }

        private sealed class FakePanel : IUiPanel
        {
            private readonly string _name;
            private readonly List<string> _log;

            public FakePanel(string name, List<string> log)
            {
                _name = name;
                _log = log;
                Root = new VisualElement();
                Play = new Button { name = "play" };
                Credits = new Button { name = "credits" };
                Root.Add(Play);
                Root.Add(Credits);
            }

            public Button Play { get; }

            public Button Credits { get; }

            public UiBack BackResult { get; set; } = UiBack.Pop;

            public Func<UiBack> OnBack { get; set; }

            public VisualElement Root { get; }

            public UiPanelKind Kind { get; set; }

            public Focusable DefaultFocus => Play;

            public IReadOnlyList<UiPrompt> Prompts => Array.Empty<UiPrompt>();

            public void Show(Focusable focus) => _log.Add($"{_name}.show({(focus == null ? "default" : ((VisualElement)focus).name)})");

            public void Hide() => _log.Add($"{_name}.hide");

            public void SetInteractable(bool interactable) => _log.Add($"{_name}.interactable({interactable})");

            public UiBack Back() => OnBack?.Invoke() ?? BackResult;

            public void OnClosed() => _log.Add($"{_name}.closed");
        }
    }
}
