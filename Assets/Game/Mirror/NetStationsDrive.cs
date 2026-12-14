using AF.Core;
using HaulHop.Stations;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Network
{
    /// <summary>Works the mechanisms on the host with the physics step and hands the result to the network; a client shows it every frame.</summary>
    internal sealed class NetStationsDrive : IFixedTickable, ITickable
    {
        private readonly NetStations _net;
        private readonly StationsDrive _drive;
        private readonly IGameClock _clock;

        public NetStationsDrive(NetStations net, StationsDrive drive, IGameClock clock)
        {
            _net = net;
            _drive = drive;
            _clock = clock;
            _net.Bind(drive.Lifts);
        }

        public void FixedTick()
        {
            if (!_net.Hosting) return;
            _drive.Step(_clock.Time, Time.fixedDeltaTime);
            _net.Publish(_drive.Data);
        }

        public void Tick()
        {
            if (!_net.Viewing) return;
            _drive.View(_net.State, Time.deltaTime);
        }
    }
}
