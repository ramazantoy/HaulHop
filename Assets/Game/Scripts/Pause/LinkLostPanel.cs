using System.Collections.Generic;
using HaulHop.Menu;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Pause
{
    /// <summary>"Connection lost" (or "could not connect") with one way out, the main menu. Back does nothing: there is nothing to go back to.</summary>
    internal sealed class LinkLostPanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts = { new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT) };

        private readonly ScreenView _screen;
        private readonly Button _menu;

        public LinkLostPanel(VisualElement root, Button menu)
        {
            Root = root;
            _screen = new ScreenView(root);
            _menu = menu;
        }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Modal;

        public Focusable DefaultFocus => _menu;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Show(Focusable focus) => _screen.Show(focus ?? DefaultFocus);

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back() => UiBack.Handled;

        public void OnClosed()
        {
        }
    }
}
