using System.Collections.Generic;
using AF.Audio;
using AF.Core;
using UnityEngine;
using VContainer.Unity;

namespace HaulHop.Vehicles
{
    /// <summary>
    /// Gives every vehicle of the scene its sounds and effects, and each frame hands them the vehicle's feel. A vehicle without a
    /// <see cref="VehicleFxView"/> stays silent. The emitters end with the scene's scope.
    /// </summary>
    internal sealed class VehicleFx : IStartable, ITickable
    {
        private readonly VehicleRoster _vehicles;
        private readonly ISoundEmitters _emitters;
        private readonly ISounds _sounds;
        private readonly IPools _pools;
        private readonly List<Rig> _rigs = new List<Rig>();

        public VehicleFx(VehicleRoster vehicles, ISoundEmitters emitters, ISounds sounds, IPools pools)
        {
            _vehicles = vehicles;
            _emitters = emitters;
            _sounds = sounds;
            _pools = pools;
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
                var feel = rig.Vehicle.Feel;
                rig.Loops.Tick(feel, deltaTime);
                rig.OneShots.Tick(feel);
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
