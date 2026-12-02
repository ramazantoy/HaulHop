using System;
using System.Collections.Generic;
using HaulHop.UI;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The credits screen: the text of Assets/Game/Credits.txt (licenses and attributions, not translated) rolling up in a loop
    /// while the screen is open. The text is padded by the view's own height top and bottom (Menu.uss), so it enters from below and
    /// leaves at the top before the roll starts over.
    /// </summary>
    internal sealed class CreditsPresenter : IUiPanel, IStartable, IDisposable
    {
        private const long StepMilliseconds = 16;

        private readonly UIDocument _document;
        private readonly TextAsset _credits;
        private readonly CreditsConfig _config;
        private readonly UiStack _stack;
        private static readonly UiPrompt[] _prompts = { new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK) };

        private ScreenView _screen;
        private ScrollView _scroll;
        private IVisualElementScheduledItem _roll;
        private Button _back;
        private float _position;

        public CreditsPresenter(UIDocument document, TextAsset credits, CreditsConfig config, UiStack stack)
        {
            _document = document;
            _credits = credits;
            _config = config;
            _stack = stack;
        }

        public VisualElement Root { get; private set; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        public Focusable DefaultFocus => _back;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Start()
        {
            var root = _document.rootVisualElement;
            Root = root.Require<VisualElement>(MenuElements.CREDITS_SCREEN);
            _screen = new ScreenView(Root);
            root.Require<Label>(MenuElements.CREDITS_TEXT).text = _credits.text;
            _scroll = root.Require<ScrollView>(MenuElements.CREDITS_SCROLL);
            _back = root.Require<Button>(MenuElements.CREDITS_BACK_BUTTON);
            _back.clicked += OnBackClicked;
            // Running only while the screen is open.
            _roll = _scroll.schedule.Execute(Roll).Every(StepMilliseconds);
            _roll.Pause();
        }

        public void Show(Focusable focus)
        {
            if (!_screen.IsOpen)
            {
                _position = 0f;
                _scroll.scrollOffset = Vector2.zero;
                _roll.Resume();
            }

            _screen.Show(focus ?? DefaultFocus);
        }

        public void Hide()
        {
            _roll.Pause();
            _screen.Hide();
        }

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back() => UiBack.Pop;

        public void OnClosed()
        {
        }

        public void Dispose()
        {
            _roll?.Pause();
            if (_back != null)
                _back.clicked -= OnBackClicked;
        }

        private void OnBackClicked() => _stack.Pop();

        private void Roll(TimerState timer)
        {
            // Real time: the menu has no time scale to follow; the scheduler's delta is what has passed since the last step.
            _position = CreditsScroll.Advance(_position, timer.deltaTime / 1000f, _config.ScrollSpeed, _scroll.verticalScroller.highValue);
            _scroll.scrollOffset = new Vector2(0f, _position);
        }
    }
}
