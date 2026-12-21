using AF.Core;
using HaulHop.Crane;
using HaulHop.Menu;
using HaulHop.Pause;
using HaulHop.UI;
using HaulHop.Vehicles;
using MessagePipe;
using Mirror;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// The network trial's scope: a small test ground where one player drives the truck and works its crane and another
    /// drives the buggy, in two windows. The course's scope builds on this one.
    /// </summary>
    public class NetLabScope : SceneScope
    {
        [SerializeField, Required, Tooltip("The scene's camera.")]
        private Camera _camera;

        [SerializeField, Required, Tooltip("How the chase camera follows.")]
        private ChaseCameraConfig _chaseCamera;

        [SerializeField, Required, Tooltip("The trial's numbers.")]
        private NetLabConfig _config;

        [SerializeField, Required, Tooltip("Mirror's manager.")]
        private NetLabNetworkManager _manager;

        [SerializeField, Required, Tooltip("The transport that adds delay on purpose.")]
        private LatencySimulation _latency;

        [SerializeField, Required, Tooltip("What the players share.")]
        private NetRoom _room;

        [SerializeField, Required, Tooltip("The crane truck on the network.")]
        private NetVehicle _truck;

        [SerializeField, Required, Tooltip("The buggy on the network.")]
        private NetVehicle _buggy;

        [SerializeField, Required, Tooltip("The truck's crane on the network.")]
        private NetCrane _crane;

        [SerializeField, Required, Tooltip("The debug display.")]
        private UIDocument _hud;

        [SerializeField, Required, Tooltip("The controls of the player's vehicle (Assets/Game/UI/Hints/ControlHints.uxml).")]
        private UIDocument _hints;

        [SerializeField, Required, Tooltip("The pictures of the control hints (Assets/Game/UI/Prompts/PromptIcons.asset).")]
        private PromptIcons _promptIcons;

        [SerializeField, Required, Tooltip("The pause menu's document (Assets/Game/UI/Pause/Pause.uxml).")]
        private UIDocument _pauseDocument;

        [SerializeField, Required, Tooltip("The settings screen's numbers (Assets/Game/UI/Menu/SettingsConfig.asset).")]
        private SettingsConfig _settingsConfig;

        [SerializeField, Required, Tooltip("The interface sounds of the pause menu, the menu's own (Assets/Game/Audio/MenuAudio.asset).")]
        private MenuAudioConfig _menuAudio;

        protected override void ConfigureScene(IContainerBuilder builder, MessagePipeOptions messagePipe)
        {
            builder.RegisterComponent(_camera);
            builder.RegisterComponent(_hud);
            builder.RegisterComponent(_manager);
            builder.RegisterComponent(_latency);
            builder.RegisterComponent(_room);
            builder.RegisterInstance(_chaseCamera);
            builder.RegisterInstance(_config);
            builder.RegisterInstance(new NetRig(_truck, _buggy, _crane));
            builder.RegisterInstance(new VehicleRoster(_truck.Body, _buggy.Body));
            builder.RegisterComponent(_crane.Crane);
            builder.Register<IVehicleInput, VehicleInputReader>(Lifetime.Singleton);
            builder.Register<ICraneInput, CraneInputReader>(Lifetime.Singleton);
            builder.Register<NetHostDrive>(Lifetime.Singleton);
            builder.Register<NetClientDrive>(Lifetime.Singleton);
            builder.RegisterEntryPoint<ChaseCamera>().AsSelf();
            // The drive listens before the session starts the network.
            builder.RegisterEntryPoint<NetLabDrive>().AsSelf().As<ISeatSource>().As<IRoomPhaseSource>().As<IRunTimeSource>().As<IPartnerPauseSource>().As<IPartnerPresence>().As<ILinkSource>().As<IPingSource>();
            builder.RegisterInstance(_promptIcons);
            builder.RegisterEntryPoint<ControlHints>().WithParameter(_hints);
            builder.RegisterEntryPoint<WaitingNotice>().WithParameter(_hints);
            builder.RegisterEntryPoint<PartnerPausedNotice>().WithParameter(_hints);
            builder.RegisterEntryPoint<LinkStallNotice>().WithParameter(_hints);
            builder.RegisterEntryPoint<RunTimerNotice>().WithParameter(_hints);
            builder.RegisterEntryPoint<PingNotice>().WithParameter(_hints);
            builder.RegisterEntryPoint<NetSession>().AsSelf().As<ICoopNetwork>();
            builder.RegisterEntryPoint<NetLoadingStages>();
            builder.Register<CoopPause>(Lifetime.Singleton).As<ICoopPause>();
            builder.RegisterEntryPoint<OverlayPauseRoute>();
            PauseInstaller.Register(builder, _pauseDocument, _settingsConfig, _menuAudio);
            // The one way back to the menu.
            builder.Register<CoopExit>(Lifetime.Singleton);
            // The debug display is for the Editor and Development builds; a Release build never builds it and its document stays off.
            if (DebugDisplay.Enabled) builder.RegisterEntryPoint<NetLabHud>();
            else _hud.gameObject.SetActive(false);
            builder.RegisterEntryPoint<VehicleFx>();
            builder.RegisterEntryPoint<CraneFx>();
            RegisterWorld(builder);
        }

        /// <summary>What belongs to the ground the players are on: here the test ground, where a fallen vehicle goes back to its start.</summary>
        protected virtual void RegisterWorld(IContainerBuilder builder)
        {
            builder.Register<IRespawn, SpawnRespawn>(Lifetime.Singleton);
            builder.Register<IHudLines, NoHudLines>(Lifetime.Singleton);
            builder.Register<IFinishLine, NoFinishLine>(Lifetime.Singleton);
        }
    }
}
