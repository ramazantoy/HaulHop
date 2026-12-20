using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>The test ground: a vehicle that drops below the ground goes back to where the scene started it.</summary>
    internal sealed class SpawnRespawn : IRespawn
    {
        /// <summary>A vehicle below this height has fallen off the test ground (m).</summary>
        private const float FallHeight = -20f;

        public int StationsCleared => 0;

        public void Resume(int station)
        {
        }

        public void Watch(Seat seat, Vector3 position)
        {
        }

        public bool Fallen(Seat seat, Vector3 position) => position.y < FallHeight;

        public Pose? PutBackAt(Seat seat) => null;
    }
}
