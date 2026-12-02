using System.Collections.Generic;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>"Quit the game?" over the main menu. The focus starts on No; Back answers No.</summary>
    internal sealed class QuitPromptPanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK),
        };

        private readonly ScreenView _screen;
        private readonly Button _no;

        public QuitPromptPanel(VisualElement root, Button no)
        {
            Root = root;
            _screen = new ScreenView(root);
            _no = no;
        }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Modal;

        public Focusable DefaultFocus => _no;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Show(Focusable focus) => _screen.Show(focus ?? DefaultFocus);

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back() => UiBack.Pop;

        public void OnClosed()
        {
        }
    }
}
