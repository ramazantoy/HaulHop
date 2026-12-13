using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>A plate that works a mechanism: where it lies, how far it reaches and whose it is.</summary>
    public readonly struct SwitchSpec
    {
        public SwitchSpec(int station, int link, Vector3 position, float radius, bool truck, bool latching = false)
        {
            Latching = latching;
            Station = station;
            Link = link;
            Position = position;
            Radius = radius;
            Truck = truck;
        }

        public int Station { get; }

        /// <summary>The mechanism it works: the movers of the same station with the same link.</summary>
        public int Link { get; }

        /// <summary>The middle of the plate's top (world).</summary>
        public Vector3 Position { get; }

        public float Radius { get; }

        /// <summary>True when only the truck counts on this plate, false when only the buggy does.</summary>
        public bool Truck { get; }

        /// <summary>A lever: it changes over each time the vehicle comes onto it, instead of working while the vehicle stands on it.</summary>
        public bool Latching { get; }
    }
}
