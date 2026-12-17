using System;
using AF.Core;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.UI;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Pause
{
    /// <summary>
    /// Opens the "connection lost" dialog when the link to the other player is over. An open pause menu is closed first (closing
    /// takes a state change, and its end would clear the stack again), then the dialog is the only thing on the stack.
    /// </summary>
    internal sealed class LinkLostPresenter : IStartable, ITickable, IDisposable
    {
        private const string DIM_HIDDEN = "pause-dim--hidden";
        private const string TEXT_HIDDEN = "link-text--hidden";

        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private readonly ILinkSource _link;
        private readonly ICoopPause _pause;
        private readonly CoopExit _exit;
        private VisualElement _dim;
        private VisualElement _lostText;
        private VisualElement _failedText;
        private Button _menu;
        private LinkLostPanel _panel;
        private bool _shown;

        public LinkLostPresenter(UIDocument document, UiStack stack, ILinkSource link, ICoopPause pause, CoopExit exit)
        {
            _document = document;
            _stack = stack;
            _link = link;
            _pause = pause;
            _exit = exit;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _dim = root.Require<VisualElement>(PauseElements.DIM);
            _lostText = root.Require<VisualElement>(PauseElements.LINK_LOST_TEXT);
            _failedText = root.Require<VisualElement>(PauseElements.LINK_FAILED_TEXT);
            _menu = root.Require<Button>(PauseElements.LINK_MENU);
            _panel = new LinkLostPanel(root.Require<VisualElement>(PauseElements.LINK_PROMPT), _menu);
            _menu.clicked += OnMenu;
        }

        public void Tick()
        {
            var state = _link.Link;
            if (_shown || (state != LinkState.Lost && state != LinkState.Failed))
                return;
            if (_pause.IsOpen)
            {
                _pause.Close();
                return;
            }

            // The pause menu is still being taken down.
            if (_stack.Count > 0)
                return;
            _shown = true;
            Log.Info($"Net: the link is {state}; showing the dialog");
            _lostText.EnableInClassList(TEXT_HIDDEN, state == LinkState.Failed);
            _failedText.EnableInClassList(TEXT_HIDDEN, state == LinkState.Lost);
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
