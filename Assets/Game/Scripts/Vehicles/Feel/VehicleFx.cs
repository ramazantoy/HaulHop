using System.Collections.Generic;
using AF.Audio;
using AF.Core;
using HaulHop.Network;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Gives every vehicle of the scene its sounds and effects, and each frame hands them the vehicle's feel. A vehicle without a
    /// <see cref="VehicleFxView"/> stays silent. The emitters end with the scene's scope. A vehicle shown from another machine goes by
    /// the link to it (<see cref="FeelStaleRule"/>); one that is switched off makes no sound.
    /// </summary>
    public sealed class VehicleFx : IStartable, ITickable
    {
        private readonly VehicleRoster _vehicles;
        private readonly ISoundEmitters _emitters;
        private readonly ISounds _sounds;
        private readonly IPools _pools;
        private readonly ILinkSource _link;
        private readonly List<Rig> _rigs = new List<Rig>();

        public VehicleFx(VehicleRoster vehicles, ISoundEmitters emitters, ISounds sounds, IPools pools, ILinkSource link)
        {
            _vehicles = vehicles;
            _emitters = emitters;
            _sounds = sounds;
            _pools = pools;
            _link = link;
        }

        public void Start()
        {
            foreach (var vehicle in _vehicles.All)
            {
                var view = vehicle.GetComponent<VehicleFxView>();
                if (view == null)
                {
                    Log.Warning($"{vehicle.name} has no VehicleFxView: it makes no sound.", vehicle);
                    continue;
                }
                _rigs.Add(new Rig(vehicle, new VehicleLoops(view.Config, _emitters, vehicle.transform), new VehicleOneShots(view, _sounds, _pools),
                    new VehicleParticles(view)));
            }
        }

        public void Tick()
        {
            var deltaTime = Time.deltaTime;
            foreach (var rig in _rigs)
            {
                // A vehicle that is switched off (the network wakes its scene objects only when it spawns them) has not even built its
                // wheels: it has no feel to read, and its loops fade out.
                if (!rig.Vehicle.isActiveAndEnabled)
                {
                    rig.Loops.Tick(default, deltaTime, false);
                    continue;
                }
                var raw = rig.Vehicle.Feel;
                var link = rig.Vehicle.IsProxy ? _link.Link : LinkState.Ok;
                var feel = FeelStaleRule.Apply(link, raw);
                var audible = !FeelStaleRule.Silences(link);
                // Events that passed while the link was bad are not played late.
                if (link != LinkState.Ok) rig.OneShots.Absorb(raw);
                else rig.OneShots.Tick(feel);
                rig.Loops.Tick(feel, deltaTime, audible);
                rig.Particles.Tick(feel);
            }
        }

        private readonly struct Rig
        {
            public readonly VehicleBody Vehicle;
            public readonly VehicleLoops Loops;
            public readonly VehicleOneShots OneShots;
            public readonly VehicleParticles Particles;

            public Rig(VehicleBody vehicle, VehicleLoops loops, VehicleOneShots oneShots, VehicleParticles particles)
            {
                Vehicle = vehicle;
                Loops = loops;
                OneShots = oneShots;
                Particles = particles;
            }
        }
    }
}
