using System;
using System.Collections.Generic;
using AF.Core;
using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>
    /// Looks after the course's cargo: gives each piece its home by number, brings back what has fallen off the course and takes
    /// what is let go of near a free seat into it.
    /// </summary>
    public sealed class CargoYard
    {
        private const int NoSeat = -1;

        /// <summary>How fast a sliding plank turns to its seat's heading (degrees per second).</summary>
        private const float TurnSpeed = 90f;

        private readonly IReadOnlyList<Pose> _homes;
        private readonly IReadOnlyList<Pose> _seats;
        private readonly IReadOnlyList<ICargo> _cargo;
        private readonly float _fallDepth;
        private readonly SeatCapture _capture;
        private readonly float _slideSpeed;
        private readonly int _count;
        private readonly int[] _seatOf;
        private readonly Pose[] _sliding;
        private readonly bool[] _locked;

        public CargoYard(IReadOnlyList<Pose> homes, IReadOnlyList<Pose> seats, IReadOnlyList<ICargo> cargo, float fallDepth,
            SeatCapture capture, float slideSpeed)
        {
            _homes = homes;
            _seats = seats;
            _cargo = cargo;
            _fallDepth = fallDepth;
            _capture = capture;
            _slideSpeed = slideSpeed;
            _count = Math.Min(homes.Count, cargo.Count);
            _seatOf = new int[_count];
            _sliding = new Pose[_count];
            _locked = new bool[_count];
            for (var i = 0; i < _count; i++) _seatOf[i] = NoSeat;
            if (homes.Count != cargo.Count)
            {
                Log.Error($"The course has {homes.Count} plank homes and the scene {cargo.Count} planks: run the scene setup.");
            }
        }

        public void PutAllHome()
        {
            for (var i = 0; i < _count; i++) _cargo[i].PutAt(_homes[i]);
        }

        /// <summary>Once per physics step.</summary>
        public void Step(float deltaTime)
        {
            for (var i = 0; i < _count; i++)
            {
                if (_locked[i]) continue;
                if (_seatOf[i] != NoSeat)
                {
                    Slide(i, deltaTime);
                    continue;
                }
                var piece = _cargo[i];
                if (Fallen(piece.Pose.position, _homes[i].position, _fallDepth)) piece.PutAt(_homes[i]);
                else if (piece.IsPlank && !piece.Held) Take(i);
            }
        }

        /// <summary>Whether cargo at this position has dropped too far below its home to be fetched.</summary>
        public static bool Fallen(Vector3 position, Vector3 home, float fallDepth) => position.y < home.y - fallDepth;

        /// <summary>Gives the piece the nearest free seat that captures it, if any.</summary>
        private void Take(int piece)
        {
            var pose = _cargo[piece].Pose;
            var best = NoSeat;
            var nearest = float.MaxValue;
            for (var s = 0; s < _seats.Count; s++)
            {
                if (Array.IndexOf(_seatOf, s) >= 0 || !PlankSeatRule.Captures(pose, _seats[s], _capture)) continue;
                var distance = (pose.position - _seats[s].position).sqrMagnitude;
                if (distance >= nearest) continue;
                best = s;
                nearest = distance;
            }
            if (best == NoSeat) return;
            _seatOf[piece] = best;
            _sliding[piece] = pose;
        }

        private void Slide(int piece, float deltaTime)
        {
            var seat = _seats[_seatOf[piece]];
            var from = _sliding[piece];
            var heading = PlankSeatRule.Settled(from.rotation, seat.rotation);
            var to = new Pose(Vector3.MoveTowards(from.position, seat.position, _slideSpeed * deltaTime),
                Quaternion.RotateTowards(from.rotation, heading, TurnSpeed * deltaTime));
            _sliding[piece] = to;
            if (to.position == seat.position && Quaternion.Angle(to.rotation, heading) < 0.1f)
            {
                _locked[piece] = true;
                _cargo[piece].Lock(new Pose(seat.position, heading));
            }
            else _cargo[piece].Slide(to);
        }
    }
}
