using System;
using System.Collections.Generic;
using AF.Core;
using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>Gives each piece of cargo its home by number and brings back what has fallen off the course.</summary>
    public sealed class CargoYard
    {
        private readonly IReadOnlyList<Pose> _homes;
        private readonly IReadOnlyList<ICargo> _cargo;
        private readonly float _fallDepth;
        private readonly int _count;

        public CargoYard(IReadOnlyList<Pose> homes, IReadOnlyList<ICargo> cargo, float fallDepth)
        {
            _homes = homes;
            _cargo = cargo;
            _fallDepth = fallDepth;
            _count = Math.Min(homes.Count, cargo.Count);
            if (homes.Count != cargo.Count)
            {
                Log.Error($"The course has {homes.Count} plank homes and the scene {cargo.Count} planks: run the scene setup.");
            }
        }

        public void PutAllHome()
        {
            for (var i = 0; i < _count; i++) _cargo[i].PutAt(_homes[i]);
        }

        /// <summary>Once per physics step.</summary>
        public void Step()
        {
            for (var i = 0; i < _count; i++)
            {
                if (Fallen(_cargo[i].Position, _homes[i].position, _fallDepth)) _cargo[i].PutAt(_homes[i]);
            }
        }

        /// <summary>Whether cargo at this position has dropped too far below its home to be fetched.</summary>
        public static bool Fallen(Vector3 position, Vector3 home, float fallDepth) => position.y < home.y - fallDepth;
    }
}
