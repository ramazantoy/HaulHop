using System;
using AF.Core;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.Platform;
using HaulHop.UI;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Pause
{
    /// <summary>
    /// Opens the "your partner left" dialog on the host when the other player drops out: invite them again, or go to the menu.
    /// An open pause menu is closed first (closing takes a state change, and its end would clear the stack again). When the
    /// partner comes back the dialog closes by itself. The partner is remembered from the lobby while they are in it, since
    /// they leave the lobby when they leave the game.
    /// </summary>
    internal sealed class PartnerLeftPresenter : IStartable, ITickable, IDisposable
    {
        private const string DIM_HIDDEN = "pause-dim--hidden";
        private const string STATUS_HIDDEN = "link-text--hidden";

        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private readonly IPartnerPresence _partner;
        private readonly ICoopPause _pause;
        private readonly CoopExit _exit;
        private readonly ILobby _lobby;
        private VisualElement _dim;
        private Label _name;
        private Label _status;
        private Button _invite;
        private Button _menu;
        private PartnerLeftPanel _panel;
        private ulong _partnerId;
        private string _partnerName = string.Empty;
        private bool _shown;

        public PartnerLeftPresenter(UIDocument document, UiStack stack, IPartnerPresence partner, ICoopPause pause, CoopExit exit, ILobby lobby)
        {
            _document = document;
            _stack = stack;
            _partner = partner;
            _pause = pause;
            _exit = exit;
            _lobby = lobby;
        }

        public void Start()
        {
            var root = _document.rootVisualElement;
            _dim = root.Require<VisualElement>(PauseElements.DIM);
            _name = root.Require<Label>(PauseElements.PARTNER_NAME);
            _status = root.Require<Label>(PauseElements.PARTNER_STATUS);
            _invite = root.Require<Button>(PauseElements.PARTNER_INVITE);
            _menu = root.Require<Button>(PauseElements.PARTNER_MENU);
            _panel = new PartnerLeftPanel(root.Require<VisualElement>(PauseElements.PARTNER_PROMPT), _invite, _menu);
            _invite.clicked += OnInvite;
            _menu.clicked += OnMenu;
        }

        public void Tick()
        {
            Remember();
            if (_partner.PartnerGone)
                Open();
            else if (_shown)
                Close();
        }

        public void Dispose()
        {
            if (_invite != null)
                _invite.clicked -= OnInvite;
            if (_menu != null)
                _menu.clicked -= OnMenu;
        }

        /// <summary>While the other player is in the lobby, note who they are: that is who "invite again" goes to.</summary>
        private void Remember()
        {
            if (_lobby.State != LobbyState.InLobby || !_lobby.IsOwner)
                return;
            foreach (var member in _lobby.Members)
            {
                if (member.IsOwner)
                    continue;
                _partnerId = member.Id;
                _partnerName = member.Name;
                return;
            }
        }

        private void Open()
        {
            if (_shown)
                return;
            if (_pause.IsOpen)
            {
                _pause.Close();
                return;
            }

            // The pause menu (or another dialog) is still being taken down.
            if (_stack.Count > 0)
                return;
            _shown = true;
            Log.Info($"Net: the partner left; showing the dialog (known partner {_partnerId})");
            _name.text = _partnerName;
            _name.EnableInClassList(STATUS_HIDDEN, string.IsNullOrEmpty(_partnerName));
            _status.AddToClassList(STATUS_HIDDEN);
            _invite.SetEnabled(_partnerId != 0 && _lobby.StoreAvailable && _lobby.State == LobbyState.InLobby);
            _dim.RemoveFromClassList(DIM_HIDDEN);
            _stack.Push(_panel);
        }

        private void Close()
        {
            _shown = false;
            Log.Info("Net: the partner is back; closing the dialog");
            if (_stack.Top == _panel)
                _stack.Pop();
            _dim.AddToClassList(DIM_HIDDEN);
        }

        private void OnInvite()
        {
            if (_partnerId == 0)
                return;
            _lobby.Invite(_partnerId);
            _status.RemoveFromClassList(STATUS_HIDDEN);
        }

        private void OnMenu() => _exit.ToMenu();
    }
}
