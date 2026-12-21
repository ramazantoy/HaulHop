using System.Collections.Generic;
using HaulHop.Menu;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Pause
{
    /// <summary>The other player left the host's game: invite them again, or go back to the menu. Back does nothing.</summary>
    internal sealed class PartnerLeftPanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts = { new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT) };

        private readonly ScreenView _screen;
        private readonly Button _invite;
        private readonly Button _menu;

        public PartnerLeftPanel(VisualElement root, Button invite, Button menu)
        {
            Root = root;
            _screen = new ScreenView(root);
            _invite = invite;
            _menu = menu;
        }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Modal;

        public Focusable DefaultFocus => _invite.enabledSelf ? _invite : _menu;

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
