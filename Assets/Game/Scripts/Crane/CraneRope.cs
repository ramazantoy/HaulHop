using AF.Core;
using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>Draws the cable from the boom's tip to the magnet: sagging and swinging when slack, straight when taut.</summary>
    public sealed class CraneRope : MonoBehaviour
    {
        /// <summary>A middle that jumps this far in a frame was placed, not swung (m).</summary>
        private const float Jump = 3f;

        [SerializeField, Required, Tooltip("The crane whose cable this is.")]
        private TruckCrane _crane;

        [SerializeField, Required, Tooltip("The line that draws it.")]
        private LineRenderer _line;

        private RopeSway _sway;
        private Vector3[] _points;
        private Vector3 _lastMiddle;

        private void Start()
        {
            var config = _crane.Config;
            _sway = new RopeSway(config.SwayStiffness, config.SwayDamping, config.SwayTautReturn);
            _points = new Vector3[config.RopePoints];
            _line.useWorldSpace = true;
            _line.widthMultiplier = config.RopeWidth;
            _line.positionCount = _points.Length;
        }

        private void LateUpdate()
        {
            var config = _crane.Config;
            var from = _crane.Tip.position;
            var to = _crane.Magnet.transform.position;
            var span = Vector3.Distance(from, to);
            var spare = Mathf.Max(0f, RopeShape.Spare(from, to, _crane.State.CableLength) - config.RopeTolerance);
            var slack = Mathf.Clamp01(spare / config.RopeFullSlack);

            var middle = (from + to) * 0.5f;
            if ((middle - _lastMiddle).sqrMagnitude > Jump * Jump) _sway.Reset();
            _lastMiddle = middle;
            var sway = _sway.Step(middle, slack, config.SwayLimit, Time.deltaTime);

            // The swing fades out with the last of the slack, so a rope pulling tight does not snap straight.
            RopeShape.Fill(from, to, span + spare, _crane.transform.right, sway * Mathf.Clamp01(slack * 4f), _points);
            _line.SetPositions(_points);
        }
    }
}
