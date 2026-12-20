using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>One piece of cargo as <see cref="CargoYard"/> handles it, on the machine that simulates it.</summary>
    public interface ICargo
    {
        Pose Pose { get; }

        /// <summary>A plank, which a seat takes; a crate has no seat.</summary>
        bool IsPlank { get; }

        /// <summary>The crane's magnet has it.</summary>
        bool Held { get; }

        /// <summary>Puts the cargo at this pose, at rest, for both players.</summary>
        void PutAt(Pose pose);

        /// <summary>Takes the cargo out of the physics for good and moves it here, on its way into a seat.</summary>
        void Slide(Pose pose);

        /// <summary>Sets the cargo down in its seat: solid again, and never moving or held after this.</summary>
        void Lock(Pose pose);
    }
}
