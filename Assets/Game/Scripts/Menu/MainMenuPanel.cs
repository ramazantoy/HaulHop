using System.Collections.Generic;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// The main menu's buttons as the bottom panel of the stack. Back on it asks whether to quit (the confirmation is pushed
    /// over it); once Play has started the scene is on its way out and Back does nothing.
    /// </summary>
    internal sealed class MainMenuPanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts = { new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT) };

        private readonly ScreenView _screen;
        private readonly VisualElement _buttons;
        private readonly Button _play;
        private readonly UiStack _stack;
        private readonly IUiPanel _quitPrompt;

        public MainMenuPanel(VisualElement root, VisualElement buttons, Button play, UiStack stack, IUiPanel quitPrompt)
        {
            Root = root;
            _screen = new ScreenView(root);
            _buttons = buttons;
            _play = play;
            _stack = stack;
            _quitPrompt = quitPrompt;
        }

        /// <summary>Set once Play has started loading the game.</summary>
        public bool Loading { get; set; }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        public Focusable DefaultFocus => _play;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Show(Focusable focus) => _screen.Show(focus ?? DefaultFocus);

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => _buttons.SetEnabled(interactable && !Loading);

        public UiBack Back()
        {
            if (!Loading)
                _stack.Push(_quitPrompt);
            return UiBack.Handled;
        }

        public void OnClosed()
        {
        }
    }
}
