using System.Collections.Generic;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.UI;
using UnityEngine.UIElements;

namespace HaulHop.Pause
{
    /// <summary>
    /// The pause menu: Resume, Settings, Main menu. It is the bottom of its stack, so Back (Escape, the gamepad's east button)
    /// means resume; closing the pause closes the whole stack.
    /// </summary>
    internal sealed class PausePanel : IUiPanel
    {
        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_RESUME),
        };

        private readonly ScreenView _screen;
        private readonly Button _resume;
        private readonly ICoopPause _pause;

        public PausePanel(VisualElement root, Button resume, ICoopPause pause)
        {
            Root = root;
            _screen = new ScreenView(root);
            _resume = resume;
            _pause = pause;
        }

        public VisualElement Root { get; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        public Focusable DefaultFocus => _resume;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Show(Focusable focus) => _screen.Show(focus ?? DefaultFocus);

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back()
        {
            _pause.Close();
            return UiBack.Handled;
        }

        public void OnClosed()
        {
        }
    }
}
