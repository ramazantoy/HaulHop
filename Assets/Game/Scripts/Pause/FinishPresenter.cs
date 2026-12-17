using System;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.UI;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Pause
{
    /// <summary>
    /// Opens the result when the course is finished: the time, and the way back to the menu. An open pause menu is closed first
    /// (closing takes a state change, and its end would clear the stack again), then the result is the only thing on the stack.
    /// A link lost after the finish shows nothing more: the result already has its way out.
    /// </summary>
    internal sealed class FinishPresenter : IStartable, ITickable, IDisposable
    {
        private const string DIM_HIDDEN = "pause-dim--hidden";

        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private readonly IRoomPhaseSource _room;
        private readonly IRunTimeSource _time;
        private readonly ICoopPause _pause;
        private readonly CoopExit _exit;
        private VisualElement _dim;
        private Label _timeText;
        private Button _menu;
        private FinishPanel _panel;
        private bool _shown;

        public FinishPresenter(UIDocument document, UiStack stack, IRoomPhaseSource room, IRunTimeSource time, ICoopPause pause, CoopExit exit)
        {
            _document = document;
            _stack = stack;
            _room = room;
            _time = time;
            _pause = pause;
            _exit = exit;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _dim = root.Require<VisualElement>(PauseElements.DIM);
            _timeText = root.Require<Label>(PauseElements.FINISH_TIME);
            _menu = root.Require<Button>(PauseElements.FINISH_MENU);
            _panel = new FinishPanel(root.Require<VisualElement>(PauseElements.FINISH_PROMPT), _menu);
            _menu.clicked += OnMenu;
        }

        public void Tick()
        {
            if (_shown || _room.Phase != RoomPhase.Finished)
                return;
            if (_pause.IsOpen)
            {
                _pause.Close();
                return;
            }

            // The pause menu (or the link dialog) is still being taken down.
            if (_stack.Count > 0)
                return;
            _shown = true;
            _timeText.text = string.Format(UiText.Get(UiText.FINISH_TIME), RunTimeFormat.Of(_time.Elapsed));
            _dim.RemoveFromClassList(DIM_HIDDEN);
            _stack.Push(_panel);
        }

        public void Dispose()
        {
            if (_menu != null)
                _menu.clicked -= OnMenu;
        }

        private void OnMenu() => _exit.ToMenu();
    }
}
