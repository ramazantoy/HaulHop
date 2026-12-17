using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>The end of the course: two plates, one for each vehicle. Where there is no course (the test ground) nothing ends.</summary>
    public interface IFinishLine
    {
        /// <summary>The plates that have a vehicle on them, as bits (1 the truck's, 2 the buggy's); what the client is told to show.</summary>
        byte Plates { get; }

        /// <summary>On the host, every frame while the room runs: true once both vehicles have stood on their plates long enough.</summary>
        bool Step(Vector3 truck, Vector3 buggy, float deltaSeconds);

        /// <summary>Shows the plates as the host reports them.</summary>
        void Show(byte plates);
    }

    /// <summary>A ground without a finish.</summary>
    public sealed class NoFinishLine : IFinishLine
    {
        public byte Plates => 0;

        public bool Step(Vector3 truck, Vector3 buggy, float deltaSeconds) => false;

        public void Show(byte plates)
        {
        }
    }
}
