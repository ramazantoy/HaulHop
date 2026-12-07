using System;
using System.Collections.Generic;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Network;
using HaulHop.Platform;
using HaulHop.UI;
using MessagePipe;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The co-op lobby: the two players' cards (picture, name, ready), Start for the host and Ready for the guest, Invite and
    /// Leave. Opening it creates a lobby unless one exists (an accepted invite opens it already joined). It also follows the lobby
    /// while closed: an invite accepted in the menu opens it, and a guest whose host has started the game connects to it.
    /// </summary>
    internal sealed class LobbyPanel : IUiPanel, IStartable, IDisposable
    {
        private const string CARD_EMPTY = "lobby-card--empty";
        private const string CARD_READY = "lobby-card--ready";

        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK),
        };

        private readonly UIDocument _document;
        private readonly ILobby _lobby;
        private readonly NetLaunch _launch;
        private readonly ISceneLoader _scenes;
        private readonly UiStack _stack;
        private readonly FriendsPanel _friends;
        private readonly ISubscriber<LobbyChanged> _lobbyChanged;

        private ScreenView _screen;
        private Card _host;
        private Card _guest;
        private Label _status;
        private Button _primary;
        private Button _invite;
        private Button _leave;
        private IDisposable _subscription;
        private bool _starting;

        public LobbyPanel(UIDocument document, ILobby lobby, NetLaunch launch, ISceneLoader scenes, UiStack stack, FriendsPanel friends,
            ISubscriber<LobbyChanged> lobbyChanged)
        {
            _document = document;
            _lobby = lobby;
            _launch = launch;
            _scenes = scenes;
            _stack = stack;
            _friends = friends;
            _lobbyChanged = lobbyChanged;
        }

        public VisualElement Root { get; private set; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        public Focusable DefaultFocus => _primary.enabledSelf ? _primary : _leave;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Start()
        {
            var root = _document.rootVisualElement;
            Root = root.Require<VisualElement>(MenuElements.LOBBY_SCREEN);
            _screen = new ScreenView(Root);
            _host = new Card(root.Require<VisualElement>(MenuElements.LOBBY_HOST_CARD));
            _guest = new Card(root.Require<VisualElement>(MenuElements.LOBBY_GUEST_CARD));
            _status = root.Require<Label>(MenuElements.LOBBY_STATUS);
            _primary = root.Require<Button>(MenuElements.LOBBY_PRIMARY_BUTTON);
            _invite = root.Require<Button>(MenuElements.LOBBY_INVITE_BUTTON);
            _leave = root.Require<Button>(MenuElements.LOBBY_LEAVE_BUTTON);
            _primary.clicked += OnPrimary;
            _invite.clicked += OnInvite;
            _leave.clicked += OnLeave;
            _subscription = _lobbyChanged.Subscribe(_ => OnLobbyChanged());
        }

        public void Show(Focusable focus)
        {
            if (_lobby.State == LobbyState.None)
                _lobby.Create();
            Refresh();
            _screen.Show(focus ?? DefaultFocus);
        }

        public void Hide() => _screen.Hide();

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable && !_starting);

        public UiBack Back() => UiBack.Pop;

        public void OnClosed() => _lobby.Leave();

        public void Dispose()
        {
            _subscription?.Dispose();
            _host?.Dispose();
            _guest?.Dispose();
            if (_primary == null)
                return;
            _primary.clicked -= OnPrimary;
            _invite.clicked -= OnInvite;
            _leave.clicked -= OnLeave;
        }

        private void OnLobbyChanged()
        {
            if (_starting || _screen == null)
                return;
            // An invite accepted while the menu is up: show the lobby it led to.
            if (_lobby.State != LobbyState.None && _stack.Top != this && _stack.Top != _friends)
                _stack.Push(this);
            Refresh();
            if (IsGuestWithRunningGame())
                Begin(() => _launch.Join(JoinTransport(), _lobby.ServerAddress));
        }

        private void Refresh()
        {
            if (_screen == null)
                return;
            var members = _lobby.Members;
            _host.Show(members.Count > 0 ? members[0] : null);
            _guest.Show(members.Count > 1 ? members[1] : null);
            var owner = _lobby.IsOwner || !_lobby.StoreAvailable;
            var inLobby = _lobby.State == LobbyState.InLobby;
            _status.text = StatusText(inLobby, owner);
            _invite.SetEnabled(inLobby && _lobby.StoreAvailable && _lobby.IsOwner);
            var primaryWasEnabled = _primary.enabledSelf;
            if (owner)
            {
                _primary.text = UiText.Get(UiText.LOBBY_START);
                _primary.SetEnabled(inLobby && LobbyRules.CanStart(members, true));
            }
            else
            {
                var ready = IsLocalReady(members);
                _primary.text = UiText.Get(ready ? UiText.LOBBY_UNSET_READY : UiText.LOBBY_SET_READY);
                _primary.SetEnabled(inLobby);
            }

            // The lobby was still being made when the panel opened, so the focus went to Leave: move it to the main button.
            if (!primaryWasEnabled && _primary.enabledSelf && _screen.IsOpen && _leave.focusController?.focusedElement == _leave)
                _primary.Focus();
        }

        private string StatusText(bool inLobby, bool owner)
        {
            if (!_lobby.StoreAvailable)
                return UiText.Get(UiText.LOBBY_NO_STEAM);
            if (!inLobby)
                return UiText.Get(UiText.LOBBY_CONNECTING);
            if (!owner)
                return UiText.Get(UiText.LOBBY_WAITING_HOST);
            return UiText.Get(_lobby.Members.Count < 2 ? UiText.LOBBY_EMPTY_CARD : UiText.LOBBY_WAITING_READY);
        }

        private bool IsLocalReady(IReadOnlyList<LobbyMember> members)
        {
            // The guest is the second member; the lobby has no "me" of its own.
            return members.Count > 1 && members[1].Ready;
        }

        private bool IsGuestWithRunningGame() =>
            _lobby.State == LobbyState.InLobby && !_lobby.IsOwner && _lobby.StoreAvailable && !string.IsNullOrEmpty(_lobby.ServerAddress);

        private NetTransportKind JoinTransport() => NetTransportKind.Steam;

        private void OnPrimary()
        {
            if (_starting)
                return;
            if (_lobby.IsOwner || !_lobby.StoreAvailable)
            {
                if (LobbyRules.CanStart(_lobby.Members, true))
                    Begin(() => _launch.Host(_lobby.StoreAvailable ? NetTransportKind.Steam : NetTransportKind.Kcp));
                return;
            }

            _lobby.SetReady(!IsLocalReady(_lobby.Members));
        }

        private void OnInvite() => _stack.Push(_friends);

        private void OnLeave() => _stack.Pop();

        /// <summary>Asks the network scene to host or join and loads it; this scene is replaced, so nothing here is touched after.</summary>
        private void Begin(Action configure)
        {
            if (_starting)
                return;
            _starting = true;
            Root.SetEnabled(false);
            configure();
            _scenes.Load<PlayingState>(Scenes.NetLab).Forget();
        }

        /// <summary>One member's card: picture, name, and a badge for host or ready.</summary>
        private sealed class Card : IDisposable
        {
            private readonly VisualElement _root;
            private readonly AvatarView _avatar;
            private readonly Label _name;
            private readonly Label _badge;

            public Card(VisualElement root)
            {
                _root = root;
                _avatar = new AvatarView(root.Require<Image>(MenuElements.LOBBY_CARD_AVATAR));
                _name = root.Require<Label>(MenuElements.LOBBY_CARD_NAME);
                _badge = root.Require<Label>(MenuElements.LOBBY_CARD_BADGE);
            }

            public void Show(LobbyMember member)
            {
                _root.EnableInClassList(CARD_EMPTY, member == null);
                _root.EnableInClassList(CARD_READY, member != null && (member.Ready || member.IsOwner));
                _avatar.Show(member?.Avatar);
                _name.text = member == null ? UiText.Get(UiText.LOBBY_EMPTY_CARD) : member.Name;
                _badge.text = member == null
                    ? string.Empty
                    : UiText.Get(member.IsOwner ? UiText.LOBBY_HOST_BADGE : member.Ready ? UiText.LOBBY_READY_BADGE : UiText.LOBBY_NOT_READY_BADGE);
            }

            public void Dispose() => _avatar.Dispose();
        }
    }
}
