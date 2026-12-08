using AF.Core;
using AF.Input;
using HaulHop.UI;
using MessagePipe;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>The menu scene's scope: one UI Toolkit document (Menu.uxml) driven by plain C# presenters.</summary>
    public sealed class MenuScope : SceneScope
    {
        [SerializeField, Required, Tooltip("The menu's UI document (Assets/Game/UI/Menu/Menu.uxml).")]
        private UIDocument _document;

        [SerializeField, Required, Tooltip("Shown on the credits screen as it is (Assets/Game/Credits.txt).")]
        private TextAsset _credits;

        [SerializeField, Required, Tooltip("How the credits roll (Assets/Game/UI/Menu/CreditsConfig.asset).")]
        private CreditsConfig _creditsConfig;

        [SerializeField, Required, Tooltip("The settings screen's numbers (Assets/Game/UI/Menu/SettingsConfig.asset).")]
        private SettingsConfig _settingsConfig;

        [SerializeField, Required, Tooltip("The pictures of the button hints (Assets/Game/UI/Prompts/PromptIcons.asset).")]
        private PromptIcons _promptIcons;

        [SerializeField, Required, Tooltip("The menu's music and interface sounds (Assets/Game/Audio/MenuAudio.asset).")]
        private MenuAudioConfig _audio;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_document);
            builder.RegisterInstance(_audio);
            builder.RegisterInstance(_creditsConfig);
            builder.RegisterInstance(_settingsConfig);
            // Disposed with the scope, which releases the UI input mode it holds.
            builder.Register(resolver => new UiStack(() => _document.rootVisualElement.panel?.focusController.focusedElement,
                resolver.Resolve<IInputModeService>(), InputModes.Menu), Lifetime.Singleton);
            builder.RegisterEntryPoint<UiStackHost>();
            builder.RegisterInstance(_promptIcons);
            builder.RegisterEntryPoint<UiPromptBar>();
            builder.RegisterEntryPoint<MenuMusic>();
            builder.RegisterEntryPoint<MenuSoundsPresenter>();
            builder.RegisterEntryPoint<SettingsPresenter>().AsSelf();
            builder.RegisterEntryPoint<CreditsPresenter>().WithParameter(_credits).AsSelf();
            builder.RegisterEntryPoint<FriendsPanel>().AsSelf();
            builder.RegisterEntryPoint<LobbyPanel>().AsSelf();
            builder.RegisterEntryPoint<CoopLeakCheck>();
            builder.RegisterEntryPoint<MenuPresenter>();
        }
    }
}
