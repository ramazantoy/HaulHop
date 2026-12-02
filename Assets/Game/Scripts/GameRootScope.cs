using AF.Audio;
using AF.Core;
using AF.Input;
using AF.Localization;
using AF.Platform;
using AF.Save;
using AF.Settings;
using MessagePipe;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using VContainer;
using VContainer.Unity;
using HaulHop.Loading;
using HaulHop.Platform;
#if STORE_STEAM
using AF.Platform.Steam;
using HaulHop.Steam;
#elif STORE_EPIC
using AF.Platform.Epic;
#endif

namespace HaulHop
{
    /// <summary>
    /// The game's project-wide composition root. It sits on the root scope prefab that VContainerSettings points to.
    /// Register game-wide services and the message types they own here.
    /// </summary>
    public sealed class GameRootScope : RootScope
    {
        [SerializeField, FormerlySerializedAs("inputActions"), Required, Tooltip("The game's actions asset. The UI input module of the EventSystem below uses the same one.")]
        private InputActionAsset _inputActions;

        [SerializeField, Required, Tooltip("The game's mixer. Its groups and volume parameters are listed in AudioChannels.")]
        private AudioMixer _audioMixer;

        [SerializeField, Required, Tooltip("The curtain shown while scenes change; a child of this prefab.")]
        private LoadingScreen _loadingScreen;

        protected override void ConfigureGame(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_loadingScreen).As<ILoadingScreen>();

            // First: a store's launch check is the first boot step, so a refused launch quits before anything loads. The Mock
            // in the Editor and in builds without a store; a store build (AF/Build/Steam, AF/Build/Epic) passes its store's
            // backend under its STORE_ define and refuses any other. The backends compile only with their store's SDK
            // package installed (Platform.md, "Store backends").
            var platform = new PlatformOptions();
#if STORE_STEAM
            // Spacewar, Valve's test app: the game is not released on any store, so the Steam build is a development build.
            builder.UsePlatform(messagePipe, platform, new SteamPlatform(new SteamOptions { AppId = SteamPlatform.SpacewarAppId }));
            builder.RegisterEntryPoint<SteamPlayerProfile>().As<IPlayerProfile>();
            builder.RegisterEntryPoint<SteamInputRawPadSuppressor>();
#elif STORE_EPIC
            // Its identity is in the EOS plugin's configuration (Tools > EOS Plugin > EOS Configuration).
            builder.UsePlatform(messagePipe, platform, new EpicPlatform());
            builder.Register<LocalPlayerProfile>(Lifetime.Singleton).As<IPlayerProfile>(); // Epic's own profile is milestone E1.
#else
            builder.UsePlatform(messagePipe, platform);
            builder.Register<LocalPlayerProfile>(Lifetime.Singleton).As<IPlayerProfile>();
#endif
            builder.RegisterMessageBroker<PlayerProfileChanged>(messagePipe);
            // Its boot step loads the global and device data; the settings are applied as they load.
            builder.UseSave();
            builder.UseInput(_inputActions, messagePipe, InputModes.CreateOptions());
            builder.UseAudio(_audioMixer, messagePipe, AudioChannels.CreateOptions());
            // After UseSave: its boot step applies the saved language and waits for its tables.
            builder.UseLocalization(messagePipe);
            // After UseSave, UseAudio and UseInput: display settings, and saving the channel volumes.
            builder.UseSettings(messagePipe);
        }
    }
}
