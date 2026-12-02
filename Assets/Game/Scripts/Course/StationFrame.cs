using UnityEngine;

namespace HaulHop.Course
{
    /// <summary>Where a station sits in the world: its entry point and heading.</summary>
    public readonly struct StationFrame
    {
        public StationFrame(int index, StationKind kind, string nameKey, Vector3 entry, float yaw, float length)
        {
            Index = index;
            Kind = kind;
            NameKey = nameKey;
            Entry = entry;
            Yaw = yaw;
            Length = length;
        }

        public int Index { get; }
        public StationKind Kind { get; }
        public string NameKey { get; }

        /// <summary>World position of the middle of the road at the station's entry, on the floor.</summary>
        public Vector3 Entry { get; }

        /// <summary>Heading in degrees around Y (0 = +Z, positive turns right).</summary>
        public float Yaw { get; }

        public float Length { get; }
    }
}
