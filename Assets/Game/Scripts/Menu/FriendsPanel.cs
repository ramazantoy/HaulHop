using System;
using System.Collections.Generic;
using HaulHop.Platform;
using HaulHop.UI;
using MessagePipe;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The friends who are online, over the lobby: Invite a friend, or Join one who is already in a lobby of this game. The
    /// Steam overlay is not available when the game is started directly, so the game lists the friends itself.
    /// </summary>
    internal sealed class FriendsPanel : IUiPanel, IStartable, IDisposable
    {
        private const string ROW = "friend-row";

        private static readonly UiPrompt[] _prompts =
        {
            new UiPrompt(UiActions.SUBMIT, UiActions.PROMPT_SELECT),
            new UiPrompt(UiActions.CANCEL, UiActions.PROMPT_BACK),
        };

        private readonly UIDocument _document;
        private readonly ILobby _lobby;
        private readonly UiStack _stack;
        private readonly ISubscriber<LobbyChanged> _lobbyChanged;
        private readonly List<AvatarView> _avatars = new List<AvatarView>();
        private readonly HashSet<ulong> _invited = new HashSet<ulong>();

        private ScreenView _screen;
        private VisualElement _list;
        private Label _empty;
        private Button _close;
        private IDisposable _subscription;
        private bool _open;

        public FriendsPanel(UIDocument document, ILobby lobby, UiStack stack, ISubscriber<LobbyChanged> lobbyChanged)
        {
            _document = document;
            _lobby = lobby;
            _stack = stack;
            _lobbyChanged = lobbyChanged;
        }

        public VisualElement Root { get; private set; }

        public UiPanelKind Kind => UiPanelKind.Modal;

        public Focusable DefaultFocus => _list.childCount > 0 ? _list[0] : _close;

        public IReadOnlyList<UiPrompt> Prompts => _prompts;

        public void Start()
        {
            var root = _document.rootVisualElement;
            Root = root.Require<VisualElement>(MenuElements.FRIENDS_PROMPT);
            _screen = new ScreenView(Root);
            _list = root.Require<VisualElement>(MenuElements.FRIENDS_LIST);
            _empty = root.Require<Label>(MenuElements.FRIENDS_EMPTY);
            _close = root.Require<Button>(MenuElements.FRIENDS_CLOSE_BUTTON);
            _close.clicked += OnClose;
            _subscription = _lobbyChanged.Subscribe(_ =>
            {
                if (_open)
                    Rebuild();
            });
        }

        public void Show(Focusable focus)
        {
            _open = true;
            _lobby.RefreshFriends();
            Rebuild();
            _screen.Show(focus ?? DefaultFocus);
        }

        public void Hide()
        {
            _open = false;
            _screen.Hide();
        }

        public void SetInteractable(bool interactable) => Root.SetEnabled(interactable);

        public UiBack Back() => UiBack.Pop;

        public void OnClosed() => ClearRows();

        public void Dispose()
        {
            _subscription?.Dispose();
            ClearRows();
            if (_close != null)
                _close.clicked -= OnClose;
        }

        private void OnClose() => _stack.Pop();

        private void Rebuild()
        {
            ClearRows();
            var friends = _lobby.Friends;
            _empty.EnableInClassList("friends-empty--hidden", friends.Count > 0);
            foreach (var friend in friends)
                _list.Add(BuildRow(friend));
        }

        private VisualElement BuildRow(LobbyFriend friend)
        {
            var row = new Button { name = "friend-" + friend.Id };
            row.AddToClassList(ROW);
            row.AddToClassList("brush-a");
            var avatar = new Image();
            avatar.AddToClassList("avatar");
            avatar.AddToClassList("avatar--m");
            avatar.AddToClassList("friend-row__avatar");
            avatar.pickingMode = PickingMode.Ignore;
            var avatarView = new AvatarView(avatar);
            avatarView.Show(friend.Avatar);
            _avatars.Add(avatarView);
            var name = new Label(friend.Name);
            name.AddToClassList("friend-row__name");
            name.pickingMode = PickingMode.Ignore;
            var invited = _invited.Contains(friend.Id);
            var action = new Label(UiText.Get(friend.CanJoin ? UiText.FRIENDS_JOIN : invited ? UiText.FRIENDS_INVITED : UiText.FRIENDS_INVITE));
            action.AddToClassList("friend-row__action");
            action.pickingMode = PickingMode.Ignore;
            row.Add(avatar);
            row.Add(name);
            row.Add(action);
            row.clicked += () => OnRow(friend);
            return row;
        }

        private void OnRow(LobbyFriend friend)
        {
            if (friend.CanJoin)
            {
                // The lobby this menu made on opening is dropped for the friend's.
                _lobby.Leave();
                _lobby.Join(friend.JoinableLobby);
                _stack.Pop();
                return;
            }

            _invited.Add(friend.Id);
            _lobby.Invite(friend.Id);
            Rebuild();
        }

        private void ClearRows()
        {
            foreach (var avatar in _avatars)
                avatar.Dispose();
            _avatars.Clear();
            _list?.Clear();
        }
    }
}
