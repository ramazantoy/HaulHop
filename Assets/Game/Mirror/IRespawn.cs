using UnityEngine;

namespace HaulHop.Network
{
    /// <summary>Where a vehicle goes back to, and when: the host asks it for each vehicle every tick.</summary>
    internal interface IRespawn
    {
        /// <summary>The vehicle is here now: a course notes how far it has come.</summary>
        void Watch(Seat seat, Vector3 position);

        /// <summary>The vehicle is lost and has to go back.</summary>
        bool Fallen(Seat seat, Vector3 position);

        /// <summary>Where to put the vehicle down, or null for where the scene started it.</summary>
        Pose? PutBackAt(Seat seat);
    }
}
