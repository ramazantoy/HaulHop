using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>A part that moves when a switch says so: a gate in the first milestone, an elevator later.</summary>
    public readonly struct MoverSpec
    {
        public MoverSpec(int station, int link, Vector3 position, float yaw, Vector3 size, bool elevator = false)
        {
            Elevator = elevator;
            Station = station;
            Link = link;
            Position = position;
            Yaw = yaw;
            Size = size;
        }

        public int Station { get; }

        public int Link { get; }

        /// <summary>The middle of its foot where it stands shut (world).</summary>
        public Vector3 Position { get; }

        /// <summary>Heading in degrees around Y; the way the station faces.</summary>
        public float Yaw { get; }

        /// <summary>Width, height and thickness of the leaf along its own axes.</summary>
        public Vector3 Size { get; }

        /// <summary>A platform that carries a vehicle up, not a gate that lets it through.</summary>
        public bool Elevator { get; }
    }
}
