using System;
using UnityEngine;

namespace HaulHop.Vehicles
{
    /// <summary>Where one wheel sits on the body and what it does.</summary>
    [Serializable]
    public struct WheelSpot
    {
        [Tooltip("The top of the suspension in body space: the wheel centre when the suspension is fully compressed.")]
        public Vector3 Position;

        [Tooltip("The wheel turns with the steering.")]
        public bool Steers;

        [Tooltip("The engine drives this wheel.")]
        public bool Driven;

        [Tooltip("The handbrake locks this wheel.")]
        public bool Handbrake;

        public WheelSpot(Vector3 position, bool steers, bool driven, bool handbrake)
        {
            Position = position;
            Steers = steers;
            Driven = driven;
            Handbrake = handbrake;
        }
    }
}
