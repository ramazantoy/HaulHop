using System;
using AF.Core;
using AF.Input;
using HaulHop.Vehicles;
using MessagePipe;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>
    /// Drives the network trial as host or client: Backspace puts the player's vehicle back,
    /// Esc leaves the session for the menu, and the camera follows whichever vehicle the player sits in.
    /// </summary>
    internal sealed class NetLabDrive : IStartable, ITickable, IDisposable, HaulHop.UI.ISeatSource, HaulHop.UI.IRoomPhaseSource, HaulHop.UI.IRunTimeSource, HaulHop.UI.IPartnerPauseSource, HaulHop.UI.IPartnerPresence, ILinkSource, IPingSource
    {
        private const string RESET_VEHICLE = "Gameplay/ResetVehicle";
        private const string PAUSE = "Gameplay/Pause";

        private readonly NetSession _session;
        private readonly CoopExit _exit;
        private readonly NetHostDrive _host;
        private readonly NetClientDrive _client;
        private readonly NetRoom _room;
        private readonly NetRig _rig;
        private readonly ChaseCamera _chase;
        private readonly IInputModeService _modes;
        private readonly InputAction _resetVehicle;
        private readonly InputAction _pause;
        private readonly ICoopPause _coopPause;
        private readonly NetLabNetworkManager _manager;
        private readonly LinkWatch _watch;
        private readonly PartnerWatch _partnerWatch = new PartnerWatch();
        private VehicleBody _followed;
        private IDisposable _subscriptions;
        private IDisposable _mode;

        public NetLabDrive(NetSession session, CoopExit exit, NetHostDrive host, NetClientDrive client, NetRoom room, NetRig rig,
            ChaseCamera chase, InputActionAsset actions, IInputModeService modes, ICoopPause coopPause, NetLabNetworkManager manager, NetLabConfig config)
        {
            _session = session;
            _exit = exit;
            _host = host;
            _client = client;
            _room = room;
            _rig = rig;
            _chase = chase;
            _modes = modes;
            _coopPause = coopPause;
            _manager = manager;
            _watch = new LinkWatch(config.StallSeconds);
            _resetVehicle = actions.FindAction(RESET_VEHICLE, throwIfNotFound: true);
            _pause = actions.FindAction(PAUSE, throwIfNotFound: true);
        }

        /// <summary>The vehicle this player sits in; <see cref="Seat.None"/> until connected.</summary>
        public Seat Seat => _session.Hosting ? _host.Seat : _client.Connected ? _room.Seating.Client : Seat.None;

        /// <summary>The host decides; the client reads what it published. Waiting until connected.</summary>
        public RoomPhase Phase => _session.Hosting ? _host.Phase : _client.Connected ? _room.Phase : RoomPhase.Waiting;

        /// <summary>The run's time so far (s): the host's own clock, or what the host published.</summary>
        public float Elapsed => _session.Hosting ? _host.Elapsed : _client.Connected ? _room.Elapsed : 0f;

        /// <summary>The other player has their pause open.</summary>
        public bool PartnerPaused => _session.Hosting ? _room.ClientPaused : _client.Connected && _room.HostPaused;

        /// <summary>The host's other player was here and has left (the course not finished).</summary>
        public bool PartnerGone => _partnerWatch.Gone;

        /// <summary>The connection to the other player: a short silence is a stall, the transport giving up is the end.</summary>
        public LinkState Link => _watch.State;

        /// <summary>The other player is connected: the client for the host, the host for the client.</summary>
        public bool Linked => _session.Started && (_session.Hosting ? _manager.RemoteConnection != null : NetworkClient.isConnected);

        /// <summary>Mirror's own ping and pong smoothed over about five seconds: the host reads its client's, the client its own.</summary>
        public double RttSeconds
        {
            get
            {
                if (!Linked) return 0.0;
                if (!_session.Hosting) return NetworkTime.rtt;
                var remote = _manager.RemoteConnection;
                return remote != null ? remote.rtt : 0.0;
            }
        }

        public void Start()
        {
            if (_session.Hosting) _host.Start();
            _mode = _modes.Request(InputModes.Drive);
            var bag = DisposableBag.CreateBuilder();
            _resetVehicle.Subscribe(_ => Reset()).AddTo(bag);
            // Esc opens the pause; with it open the UI map is on and Back (the pause panel) closes it.
            _pause.Subscribe(_ => OnPause()).AddTo(bag);
            _coopPause.Changed += OnPauseChanged;
            _subscriptions = bag.Build();
        }

        public void Tick()
        {
            if (_session.Hosting) _host.Tick();
            else _client.Tick();
            WatchLink();
            _partnerWatch.Update(_session.Hosting, Linked, Phase == RoomPhase.Finished);
            Follow();
        }

        public void Dispose()
        {
            _coopPause.Changed -= OnPauseChanged;
            _subscriptions?.Dispose();
            _mode?.Dispose();
        }

        /// <summary>Mirror's own clock stamps each message from the other side, so the silence is read from the same clock.</summary>
        private void WatchLink()
        {
            if (!_session.Started) return;
            if (_session.Hosting)
            {
                // The host never loses its link: no connection is the waiting room, and a dropped one is the client leaving.
                var remote = _manager.RemoteConnection;
                _watch.Update(true, remote != null, remote != null ? Time.time - remote.lastMessageTime : 0f);
                return;
            }

            var connection = NetworkClient.connection;
            _watch.Update(NetworkClient.active, NetworkClient.isConnected, connection != null ? Time.time - connection.lastMessageTime : 0f);
        }

        /// <summary>Gives up on a join that is linked but never got its world: the network stops and the dialog says it could not connect.</summary>
        public void GiveUp()
        {
            Log.Warning("Net: the host's world did not arrive in time; giving up the join.");
            _watch.Abandon();
            _session.Stop();
        }

        private void OnPause()
        {
            // The connection is over: the dialog owns the screen, a pause menu would sit under it.
            if (_watch.State == LinkState.Lost || _watch.State == LinkState.Failed)
                return;

            // The finish dialog owns the screen: its one way out is the menu.
            if (Phase == RoomPhase.Finished)
                return;

            // Still behind the loading curtain: Esc backs out of joining instead of opening a menu nobody can see.
            if (!_session.Hosting && !_client.Connected)
            {
                _exit.ToMenu();
                return;
            }

            _coopPause.Open();
        }

        /// <summary>The drive mode is this player's request only while playing; with the pause open the state's own mode (menus) rules.</summary>
        private void OnPauseChanged(bool open)
        {
            _mode?.Dispose();
            _mode = open ? null : _modes.Request(InputModes.Drive);
        }

        private void Follow()
        {
            var seat = Seat;
            if (seat == Seat.None) return;
            var vehicle = _rig.Of(seat).Body;
            // A vehicle sleeps until the network has spawned it.
            if (vehicle == _followed || !vehicle.gameObject.activeInHierarchy) return;
            _followed = vehicle;
            _chase.Follow(vehicle);
        }

        private void Reset()
        {
            if (_session.Hosting) _host.Reset();
            else _client.Reset();
        }
    }
}
