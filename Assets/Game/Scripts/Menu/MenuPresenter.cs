using System;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;
using HaulHop.UI;
using MessagePipe;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The main menu: Play, Settings, Credits and Quit, the player's store name and picture in the corner and the version. The
    /// screens it opens (settings, credits) and the quit confirmation are panels on the <see cref="UiStack"/>; this is the bottom one.
    /// </summary>
    internal sealed class MenuPresenter : IStartable, IDisposable
    {
        private const string PROFILE_HIDDEN = "profile--hidden";
        private const string PROFILE_NO_AVATAR = "profile--no-avatar";

        private readonly UIDocument _document;
        private readonly ISceneLoader _scenes;
        private readonly IPlayerProfile _profile;
        private readonly SettingsPresenter _settings;
        private readonly CreditsPresenter _credits;
        private readonly UiStack _stack;
        private readonly IDisposable _profileSubscription;

        private VisualElement _root;
        private MainMenuPanel _main;
        private QuitPromptPanel _quitPrompt;
        private VisualElement _mainButtons;
        private Button _play;
        private Button _settingsButton;
        private Button _creditsButton;
        private Button _quit;
        private Button _quitYes;
        private Button _quitNo;
        private VisualElement _profileBadge;
        private Label _profileName;
        private Image _profileAvatar;
        private Texture2D _avatarTexture;
        private PlayerAvatar _shownAvatar;
        private bool _loading;

        public MenuPresenter(UIDocument document, ISceneLoader scenes, IPlayerProfile profile, SettingsPresenter settings,
            CreditsPresenter credits, UiStack stack, ISubscriber<PlayerProfileChanged> profileChanged)
        {
            _document = document;
            _scenes = scenes;
            _profile = profile;
            _settings = settings;
            _credits = credits;
            _stack = stack;
            _profileSubscription = profileChanged.Subscribe(_ => ShowProfile());
        }

        public void Start()
        {
            _root = _document.rootVisualElement;
            _mainButtons = _root.Require<VisualElement>(MenuElements.MAIN_BUTTONS);
            _play = _root.Require<Button>(MenuElements.PLAY_BUTTON);
            _settingsButton = _root.Require<Button>(MenuElements.SETTINGS_BUTTON);
            _creditsButton = _root.Require<Button>(MenuElements.CREDITS_BUTTON);
            _quit = _root.Require<Button>(MenuElements.QUIT_BUTTON);
            _quitYes = _root.Require<Button>(MenuElements.QUIT_YES_BUTTON);
            _quitNo = _root.Require<Button>(MenuElements.QUIT_NO_BUTTON);
            _quitPrompt = new QuitPromptPanel(_root.Require<VisualElement>(MenuElements.QUIT_PROMPT), _quitNo);
            _main = new MainMenuPanel(_root.Require<VisualElement>(MenuElements.MAIN_SCREEN), _mainButtons, _play, _stack, _quitPrompt);
            _profileBadge = _root.Require<VisualElement>(MenuElements.PROFILE);
            _profileName = _root.Require<Label>(MenuElements.PROFILE_NAME);
            _profileAvatar = _root.Require<Image>(MenuElements.PROFILE_AVATAR);
            _root.Require<Label>(MenuElements.VERSION).text = $"v{Application.version}";

            _play.clicked += OnPlay;
            _settingsButton.clicked += OnSettings;
            _creditsButton.clicked += OnCredits;
            _quit.clicked += OpenQuitPrompt;
            _quitYes.clicked += Quit;
            _quitNo.clicked += CloseQuitPrompt;
            HoverFocus.Attach(_root);

            ShowProfile();
            _stack.Push(_main);
        }

        public void Dispose()
        {
            _profileSubscription.Dispose();
            DestroyAvatarTexture();
            if (_root == null)
                return;
            _play.clicked -= OnPlay;
            _settingsButton.clicked -= OnSettings;
            _creditsButton.clicked -= OnCredits;
            _quit.clicked -= OpenQuitPrompt;
            _quitYes.clicked -= Quit;
            _quitNo.clicked -= CloseQuitPrompt;
            HoverFocus.Detach(_root);
        }

        private void ShowProfile()
        {
            if (_profileName == null)
                return;
            _profileName.text = _profile.DisplayName;
            _profileBadge.EnableInClassList(PROFILE_HIDDEN, !_profile.HasName);
            ShowAvatar(_profile.Avatar);
        }

        private void ShowAvatar(PlayerAvatar avatar)
        {
            _profileBadge.EnableInClassList(PROFILE_NO_AVATAR, avatar == null);
            if (ReferenceEquals(avatar, _shownAvatar))
                return;
            _shownAvatar = avatar;
            DestroyAvatarTexture();
            if (avatar == null)
                return;
            _avatarTexture = new Texture2D(avatar.Width, avatar.Height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            _avatarTexture.LoadRawTextureData(avatar.ToBottomUp());
            _avatarTexture.Apply();
            _profileAvatar.image = _avatarTexture;
        }

        private void DestroyAvatarTexture()
        {
            if (_profileAvatar != null)
                _profileAvatar.image = null;
            if (_avatarTexture != null)
                UnityEngine.Object.Destroy(_avatarTexture);
            _avatarTexture = null;
        }

        private void OnPlay()
        {
            if (_loading)
                return;
            _loading = true;
            _main.Loading = true;
            _mainButtons.SetEnabled(false);
            // This scene is replaced; nothing here is touched after the load.
            _scenes.Load<PlayingState>(Scenes.Gameplay).Forget();
        }

        private void OnSettings() => _stack.Push(_settings);

        private void OnCredits() => _stack.Push(_credits);

        private void OpenQuitPrompt() => _stack.Push(_quitPrompt);

        private void CloseQuitPrompt() => _stack.Pop();

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
