using System;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.UI;
using UnityEngine.InputSystem;
using AF.Input;
using MessagePipe;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Pause
{
    /// <summary>Opens the pause menu on the stack when the pause opens and clears it when the pause closes.</summary>
    internal sealed class PausePresenter : IStartable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private readonly ICoopPause _pause;
        private readonly SettingsPresenter _settings;
        private readonly CoopExit _exit;
        private readonly InputAction _resumeAction;
        private IDisposable _resumeSubscription;
        private const string DIM_HIDDEN = "pause-dim--hidden";

        private VisualElement _root;
        private VisualElement _dim;
        private PausePanel _panel;
        private QuitPromptPanel _leavePrompt;
        private Button _resume;
        private Button _openSettings;
        private Button _leave;
        private Button _leaveYes;
        private Button _leaveNo;

        public PausePresenter(UIDocument document, UiStack stack, ICoopPause pause, SettingsPresenter settings, CoopExit exit, InputActionAsset actions)
        {
            _resumeAction = actions.FindAction(UiActions.RESUME, throwIfNotFound: true);
            _document = document;
            _stack = stack;
            _pause = pause;
            _settings = settings;
            _exit = exit;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _root = root;
            _dim = root.Require<VisualElement>(PauseElements.DIM);
            _resume = root.Require<Button>(PauseElements.RESUME);
            _openSettings = root.Require<Button>(PauseElements.SETTINGS);
            _leave = root.Require<Button>(PauseElements.MENU);
            _leaveYes = root.Require<Button>(PauseElements.LEAVE_YES);
            _leaveNo = root.Require<Button>(PauseElements.LEAVE_NO);
            _panel = new PausePanel(root.Require<VisualElement>(PauseElements.PANEL), _resume, _pause);
            _leavePrompt = new QuitPromptPanel(root.Require<VisualElement>(PauseElements.LEAVE_PROMPT), _leaveNo);
            _resume.clicked += OnResume;
            _openSettings.clicked += OnSettings;
            _leave.clicked += OnLeave;
            _leaveYes.clicked += OnLeaveYes;
            _leaveNo.clicked += OnLeaveNo;
            // One highlight for the mouse and the gamepad, as in the menu.
            HoverFocus.Attach(root);
            _pause.Changed += OnPauseChanged;
            // The gamepad's Start opened the pause; it closes it too (Back is B).
            _resumeSubscription = _resumeAction.Subscribe(_ => _pause.Close());
        }

        public void Dispose()
        {
            _pause.Changed -= OnPauseChanged;
            _resumeSubscription?.Dispose();
            // The document may be gone with the scene; the root element we kept is still ours to release.
            if (_root != null)
                HoverFocus.Detach(_root);
            if (_resume == null)
                return;
            _resume.clicked -= OnResume;
            _openSettings.clicked -= OnSettings;
            _leave.clicked -= OnLeave;
            _leaveYes.clicked -= OnLeaveYes;
            _leaveNo.clicked -= OnLeaveNo;
        }

        private void OnPauseChanged(bool open)
        {
            // The wash stays for the whole pause, under the settings screen too (a screen replaces the panel below it).
            _dim.EnableInClassList(DIM_HIDDEN, !open);
            if (open)
            {
                if (_stack.Count == 0)
                    _stack.Push(_panel);
                return;
            }

            while (_stack.Pop())
            {
            }
        }

        private void OnResume() => _pause.Close();

        private void OnSettings() => _stack.Push(_settings);

        private void OnLeave() => _stack.Push(_leavePrompt);

        private void OnLeaveYes() => _exit.ToMenu();

        private void OnLeaveNo() => _stack.Pop();
    }
}
