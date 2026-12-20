using System.Collections.Generic;
using AF.Core;
using HaulHop.Cargo;
using HaulHop.Course;
using HaulHop.Vehicles;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>
    /// Works the course's seesaws on the host, once per physics step: a crate that lies on a board's high end for a moment tips it,
    /// and as it starts to tip the buggy on its low end is given the velocity that carries it to the landing point of the station.
    /// A client does none of this: the board's transform is sent with the vehicles, and the buggy flies with the host's velocity.
    /// </summary>
    public sealed class CatapultDrive
    {
        private readonly StationsConfig _config;
        private readonly VehicleBody _buggy;
        private readonly IReadOnlyList<CargoBody> _cargo;
        private readonly MechanismSeesaw[] _boards;
        private readonly Vector3[] _targets;
        private readonly SeesawRule[] _rules;
        private readonly LaunchLog _log = new LaunchLog();
        private Vector3 _guideVelocity;
        private int _guideSteps;
        private int _guideLeft;

        public CatapultDrive(CourseRoot course, VehicleBody buggy, IReadOnlyList<CargoBody> cargo, StationsConfig config)
        {
            _config = config;
            _buggy = buggy;
            _cargo = cargo;

            var boards = new List<MechanismSeesaw>();
            var targets = new List<Vector3>();
            var markers = course.GetComponentsInChildren<CourseMarker>(true);
            foreach (var marker in markers)
            {
                if (marker.Kind != MarkerKind.Seesaw || marker.Link == CourseMarkerData.NoLink) continue;
                if (!marker.TryGetComponent(out MechanismSeesaw board))
                {
                    Log.Error($"The course's seesaw in station {marker.Station} has no MechanismSeesaw: rebuild the course.");
                    continue;
                }
                if (!TryFindTarget(markers, marker.Station, out var target))
                {
                    Log.Error($"The course's seesaw in station {marker.Station} has no landing point (a LaunchTarget marker).");
                    continue;
                }
                boards.Add(board);
                targets.Add(target);
            }
            _boards = boards.ToArray();
            _targets = targets.ToArray();
            _rules = new SeesawRule[_boards.Length];
        }

        /// <summary>The seesaws in the order of the course's markers, which both machines share.</summary>
        public IReadOnlyList<MechanismSeesaw> Boards => _boards;

        /// <summary>What became of the last launch.</summary>
        public LaunchLog Launches => _log;

        /// <summary>On the host, once per physics step.</summary>
        public void Step(float deltaTime)
        {
            Guide(deltaTime);
            for (var i = 0; i < _boards.Length; i++)
            {
                var launched = _rules[i].Step(CrateOnHighEnd(_boards[i]), deltaTime, _config.CrateSettleSeconds, _config.SeesawHoldSeconds,
                    _config.FlipSeconds, _config.SeesawReturnSeconds);
                // The buggy is thrown before the board moves under it, so that the board does not push it first.
                if (launched) Throw(_boards[i], _targets[i]);
                _boards[i].SetTip(_rules[i].Tip);
            }
            _log.Observe(_buggy.transform.position, _buggy.Telemetry.GroundedWheels > 0, deltaTime);
        }

        private bool CrateOnHighEnd(MechanismSeesaw board)
        {
            foreach (var piece in _cargo)
            {
                if (piece.Kind != CargoKind.Crate || piece.Held) continue;
                if (SeesawZones.OnHighEnd(board.ToBoard(piece.Body.position), board.Size, _config.CrateZoneLength, _config.ZoneHeight)) return true;
            }
            return false;
        }

        private void Throw(MechanismSeesaw board, Vector3 target)
        {
            if (_buggy.Carried || _buggy.IsProxy) return;
            var body = _buggy.Body;
            if (!SeesawZones.OnLowEnd(board.ToBoard(body.position), board.Size, _config.SeatLength, _config.ZoneHeight)) return;
            var velocity = LaunchRule.Velocity(body.position, target, _config.LaunchApex, Physics.gravity.magnitude, Time.fixedDeltaTime);
            _guideVelocity = velocity * _config.LaunchScale;
            _guideSteps = 0;
            _guideLeft = Mathf.CeilToInt(_config.LaunchGuideSeconds / Time.fixedDeltaTime);
            body.linearVelocity = _guideVelocity;
            body.angularVelocity = Vector3.zero;
            _log.Begin(body.position);
        }

        /// <summary>
        /// The board rising under the buggy would knock it about and take speed off it, a little differently from every spot it can
        /// be thrown from. For a moment after the launch it flies the calculated path, as gravity alone would carry it, and no spin.
        /// </summary>
        private void Guide(float deltaTime)
        {
            if (_guideLeft <= 0) return;
            _guideLeft--;
            _guideSteps++;
            if (_buggy.Carried || _buggy.IsProxy) return;
            var body = _buggy.Body;
            body.linearVelocity = _guideVelocity + Physics.gravity * (_guideSteps * deltaTime);
            body.angularVelocity = Vector3.zero;
        }

        private static bool TryFindTarget(CourseMarker[] markers, int station, out Vector3 target)
        {
            foreach (var marker in markers)
            {
                if (marker.Kind != MarkerKind.LaunchTarget || marker.Station != station) continue;
                target = marker.transform.position;
                return true;
            }
            target = default;
            return false;
        }
    }
}
