using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>One piece of cargo as <see cref="CargoYard"/> handles it, on the machine that simulates it.</summary>
    public interface ICargo
    {
        Vector3 Position { get; }

        /// <summary>Puts the cargo at this pose, at rest, for both players.</summary>
        void PutAt(Pose pose);
    }
}
