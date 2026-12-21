using HaulHop.Menu;
using HaulHop.UI;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Pause
{
    /// <summary>
    /// Registers the pause menu of a co-op scene: its own UI stack and document (Pause.uxml), the settings screen inside it, and
    /// the button hints. The scope must have registered <c>ICoopPause</c>, <c>ILinkSource</c>, <c>IRoomPhaseSource</c>, <c>IRunTimeSource</c>, <c>CoopExit</c> and the <c>PromptIcons</c>.
    /// </summary>
    public static class PauseInstaller
    {
        public static void Register(IContainerBuilder builder, UIDocument document, SettingsConfig settingsConfig, MenuAudioConfig audio)
        {
            builder.RegisterInstance(settingsConfig);
            builder.RegisterInstance(audio);
            // Disposed with the scope, which releases the UI input mode it holds.
            builder.Register(resolver => new UiStack(() => document.rootVisualElement.panel?.focusController.focusedElement,
                resolver.Resolve<AF.Input.IInputModeService>(), InputModes.Paused), Lifetime.Singleton);
            builder.RegisterEntryPoint<UiStackHost>().WithParameter(document);
            builder.RegisterEntryPoint<UiPromptBar>().WithParameter(document);
            // The same sounds as the menu: focus moved, pressed, back.
            builder.RegisterEntryPoint<MenuSoundsPresenter>().WithParameter(document);
            builder.RegisterEntryPoint<SettingsPresenter>().AsSelf().WithParameter(document);
            builder.RegisterEntryPoint<PausePresenter>().WithParameter(document);
            builder.RegisterEntryPoint<LinkLostPresenter>().WithParameter(document);
            builder.RegisterEntryPoint<FinishPresenter>().WithParameter(document);
            builder.RegisterEntryPoint<PartnerLeftPresenter>().WithParameter(document);
        }
    }
}
