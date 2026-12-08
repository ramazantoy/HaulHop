using System.Collections.Generic;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// The main menu's buttons as the bottom panel of the stack. Back on it asks whether to quit; the confirmation is pushed over it.
    /// </summary>
    internal sealed class MainMenuPanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts = { new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT) };

        private readonly ScreenView _screen;
        private readonly VisualElement _buttons;
        private readonly Button _firstButton;
        private readonly UiStack _stack;
        private readonly IUiPanel _quitPrompt;

        public MainMenuPanel(VisualElement root, VisualElement buttons, Button firstButton, UiStack stack, IUiPanel quitPrompt)
        {
            Root = root;
            _screen = new ScreenView(root);
            _buttons = buttons;
            _firstButton = firstButton;
            _stack = stack;
            _quitPrompt = quitPrompt;
        }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        public Focusable DefaultFocus => _firstButton;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Show(Focusable focus) => _screen.Show(focus ?? DefaultFocus);

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => _buttons.SetEnabled(interactable);

        public UiBack Back()
        {
            _stack.Push(_quitPrompt);
            return UiBack.Handled;
        }

        public void OnClosed()
        {
        }
    }
}
