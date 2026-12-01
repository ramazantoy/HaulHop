using AF.Core;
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

        [SerializeField, Required, Tooltip("The menu's music and interface sounds (Assets/Game/Audio/MenuAudio.asset).")]
        private MenuAudioConfig _audio;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_document);
            builder.RegisterInstance(_audio);
            builder.RegisterInstance(_creditsConfig);
            builder.RegisterEntryPoint<MenuMusic>();
            builder.RegisterEntryPoint<MenuSoundsPresenter>();
            builder.RegisterEntryPoint<SettingsPresenter>().AsSelf();
            builder.RegisterEntryPoint<CreditsPresenter>().WithParameter(_credits).AsSelf();
            builder.RegisterEntryPoint<MenuPresenter>();
        }
    }
}
