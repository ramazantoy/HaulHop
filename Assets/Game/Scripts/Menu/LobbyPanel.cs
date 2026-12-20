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
    /// The co-op lobby: the two players' cards (picture, name, ready, vehicle), the vehicle buttons on the player's own card, Start
    /// for the host and Ready for the guest, Invite and Leave. Opening it creates a lobby unless one exists (an accepted invite opens it already joined). It also follows the lobby
    /// while closed: an invite accepted in the menu opens it, and a guest whose host has started the game connects to it.
    /// </summary>
    internal sealed class LobbyPanel : IUiPanel, IStartable, IDisposable
    {
        private const string CARD_EMPTY = "lobby-card--empty";
        private const string CARD_READY = "lobby-card--ready";
        private const string ICON_TRUCK = "lobby-card__vehicle-icon--truck";
        private const string ICON_NONE = "lobby-card__vehicle-icon--none";
        private const string PICKS_HIDDEN = "lobby-card__picks--hidden";
        private const string PICK_CHOSEN = "lobby-pick--chosen";
        private const string FRESH_HIDDEN = "lobby-fresh--hidden";

        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK),
        };

        private readonly UIDocument _document;
        private readonly ILobby _lobby;
        private readonly CoopSession _coop;
        private readonly ISceneLoader _scenes;
        private readonly UiStack _stack;
        private readonly FriendsPanel _friends;
        private readonly ISubscriber<LobbyChanged> _lobbyChanged;
        private readonly ICoopCampaign _campaign;

        private ScreenView _screen;
        private Card _host;
        private Card _guest;
        private Label _status;
        private Button _primary;
        private Button _invite;
        private Button _leave;
        private Button _fresh;
        private IDisposable _subscription;
        private bool _starting;

        public LobbyPanel(UIDocument document, ILobby lobby, CoopSession coop, ISceneLoader scenes, UiStack stack, FriendsPanel friends,
            ISubscriber<LobbyChanged> lobbyChanged, ICoopCampaign campaign)
        {
            _campaign = campaign;
            _document = document;
            _lobby = lobby;
            _coop = coop;
            _scenes = scenes;
            _stack = stack;
            _friends = friends;
            _lobbyChanged = lobbyChanged;
        }

        public VisualElement Root { get; private set; }

        public UiPanelKind Kind => UiPanelKind.Screen;

        /// <summary>The vehicle buttons while the player has none (picking comes first), then the main button, then Leave.</summary>
        public Focusable DefaultFocus
        {
            get
            {
                var picks = LocalCard;
                if (picks != null && picks.PicksVisible && LocalVehicle == LobbyVehicle.None)
                    return picks.FirstPick;
                return _primary.enabledSelf ? _primary : _leave;
            }
        }

        private bool LocalIsOwner => _lobby.IsOwner || !_lobby.StoreAvailable;

        private Card LocalCard => LocalIsOwner ? _host : _guest;

        private LobbyVehicle LocalVehicle
        {
            get
            {
                var members = _lobby.Members;
                var index = LocalIsOwner ? 0 : 1;
                return members.Count > index ? members[index].Vehicle : LobbyVehicle.None;
            }
        }

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Start()
        {
            var root = _document.rootVisualElement;
            Root = root.Require<VisualElement>(MenuElements.LOBBY_SCREEN);
            _screen = new ScreenView(Root);
            _host = new Card(root.Require<VisualElement>(MenuElements.LOBBY_HOST_CARD), OnPick);
            _guest = new Card(root.Require<VisualElement>(MenuElements.LOBBY_GUEST_CARD), OnPick);
            _status = root.Require<Label>(MenuElements.LOBBY_STATUS);
            _primary = root.Require<Button>(MenuElements.LOBBY_PRIMARY_BUTTON);
            _invite = root.Require<Button>(MenuElements.LOBBY_INVITE_BUTTON);
            _leave = root.Require<Button>(MenuElements.LOBBY_LEAVE_BUTTON);
            _fresh = root.Require<Button>(MenuElements.LOBBY_FRESH_BUTTON);
            _fresh.clicked += OnFresh;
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

        public void OnClosed()
        {
            _lobby.Leave();
            // Nothing of a session may outlive the lobby it was started from.
            _coop.End();
        }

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
            _fresh.clicked -= OnFresh;
        }

        private void OnLobbyChanged()
        {
            if (_starting || _screen == null)
                return;
            // An invite accepted while the menu is up: show the lobby it led to.
            if (_lobby.State != LobbyState.None && _stack.Top != this && _stack.Top != _friends)
                _stack.Push(this);
            // The owner keeps a vehicle both asked for: the guest lets go (and is no longer ready with it).
            if (_lobby.State == LobbyState.InLobby && VehiclePickRules.GuestMustYield(_lobby.Members, _lobby.IsOwner))
            {
                if (IsLocalReady(_lobby.Members))
                    _lobby.SetReady(false);
                _lobby.SetVehicle(LobbyVehicle.None);
                return;
            }

            Refresh();
            if (IsGuestWithRunningGame())
                Begin(() => _coop.Join(JoinTransport(), _lobby.ServerAddress));
        }

        private void Refresh()
        {
            if (_screen == null)
                return;
            var focusBefore = DefaultFocus;
            var members = _lobby.Members;
            var owner = LocalIsOwner;
            _host.Show(members.Count > 0 ? members[0] : null, owner, members, owner);
            _guest.Show(members.Count > 1 ? members[1] : null, !owner, members, owner);
            var inLobby = _lobby.State == LobbyState.InLobby;
            var vehicle = LocalVehicle;
            var status = StatusText(inLobby, owner, vehicle);
            var hasProgress = _campaign.HasProgress;
            _status.text = CampaignChoice.ShowProgress(owner, hasProgress, inLobby)
                ? CampaignChoice.WithProgress(status, UiText.Get(UiText.LOBBY_PROGRESS), _campaign.Station)
                : status;
            _fresh.EnableInClassList(FRESH_HIDDEN, !CampaignChoice.ShowFresh(owner, hasProgress));
            _invite.SetEnabled(inLobby && _lobby.StoreAvailable && _lobby.IsOwner);
            if (owner)
            {
                _primary.text = UiText.Get(UiText.LOBBY_START);
                _primary.SetEnabled(inLobby && LobbyRules.CanStart(members, true));
            }
            else
            {
                var ready = IsLocalReady(members);
                _primary.text = UiText.Get(ready ? UiText.LOBBY_UNSET_READY : UiText.LOBBY_SET_READY);
                // Ready says "I have my vehicle": without one there is nothing to be ready with (but ready can always be taken back).
                _primary.SetEnabled(inLobby && (ready || vehicle != LobbyVehicle.None));
            }

            // The lobby was still being made when the panel opened, so the focus went to Leave: move it to where it belongs now.
            var focusAfter = DefaultFocus;
            if (focusBefore == _leave && focusAfter != _leave && _screen.IsOpen && _leave.focusController?.focusedElement == _leave)
                focusAfter.Focus();
        }

        private string StatusText(bool inLobby, bool owner, LobbyVehicle vehicle)
        {
            if (!_lobby.StoreAvailable && !inLobby)
                return UiText.Get(UiText.LOBBY_NO_STEAM);
            if (!inLobby)
                return UiText.Get(UiText.LOBBY_CONNECTING);
            if (vehicle == LobbyVehicle.None)
                return UiText.Get(UiText.LOBBY_PICK_VEHICLE);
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
                    Begin(() => _coop.Host(_lobby.StoreAvailable ? NetTransportKind.Steam : NetTransportKind.Kcp,
                        SeatRules.Of(_lobby.Members[0].Vehicle)));
                return;
            }

            _lobby.SetReady(!IsLocalReady(_lobby.Members));
        }

        /// <summary>A vehicle button: pick it, or let go of it when it is the one held.</summary>
        private void OnPick(LobbyVehicle vehicle)
        {
            if (_starting || _lobby.State != LobbyState.InLobby)
                return;
            if (vehicle == LocalVehicle)
                vehicle = LobbyVehicle.None;
            if (VehiclePickRules.CanPick(_lobby.Members, LocalIsOwner, vehicle))
                _lobby.SetVehicle(vehicle);
        }

        /// <summary>Drops the saved run: the next start begins at the start square.</summary>
        private void OnFresh()
        {
            if (_starting)
                return;
            _campaign.Reset();
            _campaign.Save();
            Refresh();
            // The button hid itself while it held the focus.
            if (_screen.IsOpen)
                DefaultFocus.Focus();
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
            _scenes.Load<PlayingState>(Scenes.Gameplay).Forget();
        }

        /// <summary>One member's card: picture, name, a badge for host or ready, the vehicle, and on the player's own card the buttons that pick it.</summary>
        private sealed class Card : IDisposable
        {
            private readonly VisualElement _root;
            private readonly AvatarView _avatar;
            private readonly Label _name;
            private readonly Label _badge;
            private readonly VisualElement _icon;
            private readonly Label _vehicleName;
            private readonly VisualElement _picks;
            private readonly Button _truck;
            private readonly Button _buggy;
            private readonly Action<LobbyVehicle> _picked;

            public Card(VisualElement root, Action<LobbyVehicle> picked)
            {
                _root = root;
                _picked = picked;
                _avatar = new AvatarView(root.Require<Image>(MenuElements.LOBBY_CARD_AVATAR));
                _name = root.Require<Label>(MenuElements.LOBBY_CARD_NAME);
                _badge = root.Require<Label>(MenuElements.LOBBY_CARD_BADGE);
                _icon = root.Require<VisualElement>(MenuElements.LOBBY_CARD_VEHICLE_ICON);
                _vehicleName = root.Require<Label>(MenuElements.LOBBY_CARD_VEHICLE_NAME);
                _picks = root.Require<VisualElement>(MenuElements.LOBBY_CARD_PICKS);
                _truck = root.Require<Button>(MenuElements.LOBBY_PICK_TRUCK);
                _buggy = root.Require<Button>(MenuElements.LOBBY_PICK_BUGGY);
                _truck.clicked += PickTruck;
                _buggy.clicked += PickBuggy;
            }

            public bool PicksVisible => !_picks.ClassListContains(PICKS_HIDDEN);

            public Focusable FirstPick => _truck.enabledSelf ? _truck : _buggy;

            /// <param name="local">This card is the player's own: its vehicle buttons show.</param>
            /// <param name="members">Both members, for which vehicle is already taken.</param>
            /// <param name="localIsOwner">The local player is the lobby owner.</param>
            public void Show(LobbyMember member, bool local, IReadOnlyList<LobbyMember> members, bool localIsOwner)
            {
                _root.EnableInClassList(CARD_EMPTY, member == null);
                _root.EnableInClassList(CARD_READY, member != null && (member.Ready || member.IsOwner));
                _avatar.Show(member?.Avatar);
                _name.text = member == null ? UiText.Get(UiText.LOBBY_EMPTY_CARD) : member.Name;
                _badge.text = member == null
                    ? string.Empty
                    : UiText.Get(member.IsOwner ? UiText.LOBBY_HOST_BADGE : member.Ready ? UiText.LOBBY_READY_BADGE : UiText.LOBBY_NOT_READY_BADGE);

                var vehicle = member?.Vehicle ?? LobbyVehicle.None;
                _icon.EnableInClassList(ICON_TRUCK, vehicle == LobbyVehicle.Truck);
                _icon.EnableInClassList(ICON_NONE, vehicle == LobbyVehicle.None);
                _vehicleName.text = member == null ? string.Empty
                    : UiText.Get(vehicle == LobbyVehicle.Truck ? UiText.LOBBY_VEHICLE_TRUCK
                        : vehicle == LobbyVehicle.Buggy ? UiText.LOBBY_VEHICLE_BUGGY : UiText.LOBBY_VEHICLE_NONE);

                _picks.EnableInClassList(PICKS_HIDDEN, !local || member == null);
                ShowPick(_truck, LobbyVehicle.Truck, vehicle, members, localIsOwner);
                ShowPick(_buggy, LobbyVehicle.Buggy, vehicle, members, localIsOwner);
            }

            public void Dispose()
            {
                _avatar.Dispose();
                _truck.clicked -= PickTruck;
                _buggy.clicked -= PickBuggy;
            }

            private static void ShowPick(Button button, LobbyVehicle offered, LobbyVehicle held, IReadOnlyList<LobbyMember> members,
                bool localIsOwner)
            {
                button.EnableInClassList(PICK_CHOSEN, held == offered);
                // Held by the friend: not offered. Holding it yourself stays enabled (it lets go).
                button.SetEnabled(held == offered || VehiclePickRules.CanPick(members, localIsOwner, offered));
            }

            private void PickTruck() => _picked(LobbyVehicle.Truck);

            private void PickBuggy() => _picked(LobbyVehicle.Buggy);
        }
    }
}
