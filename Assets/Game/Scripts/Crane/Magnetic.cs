using System;
using AF.Core;
using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>A body the crane's magnet can hold. A vehicle is told while it is carried.</summary>
    public sealed class Magnetic : MonoBehaviour
    {
        [SerializeField, Required, Tooltip("The body the magnet holds.")]
        private Rigidbody _body;

        [SerializeField, Tooltip("The vehicle this body belongs to. Empty for cargo.")]
        private VehicleBody _vehicle;

        public Rigidbody Body => _body;

        /// <summary>The magnet has taken hold; <paramref name="movedAway"/> is called if the body is placed elsewhere.</summary>
        public void Hold(Action movedAway)
        {
            if (_vehicle == null) return;
            _vehicle.Carried = true;
            _vehicle.Placed += movedAway;
        }

        public void LetGo(Action movedAway)
        {
            if (_vehicle == null) return;
            _vehicle.Carried = false;
            _vehicle.Placed -= movedAway;
        }
    }
}
