using System;
using AF.Core;
using HaulHop.Cargo;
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

        [SerializeField, Tooltip("The cargo this body belongs to. Empty for a vehicle.")]
        private CargoBody _cargo;

        public Rigidbody Body => _body;

        /// <summary>Cargo, not a vehicle: the magnet keeps it level while it holds it.</summary>
        public bool IsCargo => _cargo != null;

        /// <summary>A plank: it has a front and a back, and the magnet lines it up with the truck.</summary>
        public bool IsPlank => _cargo != null && _cargo.Kind == CargoKind.Plank;

        /// <summary>Whether the magnet may take hold: not of a plank that has gone into its seat.</summary>
        public bool CanHold => _cargo == null || !_cargo.Seated;

        /// <summary>The magnet has taken hold; <paramref name="movedAway"/> is called if the body is placed elsewhere.</summary>
        public void Hold(Action movedAway)
        {
            if (_vehicle != null)
            {
                _vehicle.Carried = true;
                _vehicle.Placed += movedAway;
            }
            else if (_cargo != null)
            {
                _cargo.Held = true;
                _cargo.Placed += movedAway;
            }
        }

        public void LetGo(Action movedAway)
        {
            if (_vehicle != null)
            {
                _vehicle.Carried = false;
                _vehicle.Placed -= movedAway;
            }
            else if (_cargo != null)
            {
                _cargo.Held = false;
                _cargo.Placed -= movedAway;
            }
        }
    }
}
