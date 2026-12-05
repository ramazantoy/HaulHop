using AF.Core;
using UnityEngine;

namespace HaulHop.Crane
{
    /// <summary>
    /// A ring on whatever lies below the magnet, shown while the crane is in use, to aim with. Its colour says whether the
    /// magnet is off, on, or holding a load.
    /// </summary>
    public sealed class MagnetDropMarker : MonoBehaviour
    {
        /// <summary>Cable this far beyond reeled in counts as in use (m).</summary>
        private const float PaidOut = 0.1f;

        /// <summary>The ring floats this far off the surface (m).</summary>
        private const float Lift = 0.05f;

        [SerializeField, Required, Tooltip("The crane whose magnet is aimed.")]
        private TruckCrane _crane;

        [SerializeField, Required, Tooltip("The line that draws the ring.")]
        private LineRenderer _line;

        private static readonly int _baseColor = Shader.PropertyToID("_BaseColor");

        private readonly RaycastHit[] _hits = new RaycastHit[16];
        private Vector3[] _points;
        private MaterialPropertyBlock _tint;

        private void Start()
        {
            var config = _crane.Config;
            _tint = new MaterialPropertyBlock();
            _points = new Vector3[config.MarkerPoints];
            _line.useWorldSpace = true;
            _line.loop = true;
            _line.widthMultiplier = config.MarkerWidth;
            _line.positionCount = _points.Length;
        }

        private void LateUpdate()
        {
            var state = _crane.State;
            var inUse = state.MagnetOn || state.CableLength > _crane.Config.Limits.MinCable + PaidOut;
            var found = false;
            var ground = default(RaycastHit);
            if (inUse) found = Below(out ground);
            _line.enabled = found;
            if (!found) return;
            Draw(ground);
            Tint(state.MagnetOn);
        }

        private void Tint(bool magnetOn)
        {
            var config = _crane.Config;
            var colour = _crane.Load != null ? config.MarkerHolding : magnetOn ? config.MarkerOn : config.MarkerOff;
            _tint.SetColor(_baseColor, colour);
            _line.SetPropertyBlock(_tint);
        }

        /// <summary>The first surface under the magnet that is not the crane's own truck, magnet or load.</summary>
        private bool Below(out RaycastHit ground)
        {
            var count = Physics.RaycastNonAlloc(_crane.MagnetFace, Vector3.down, _hits, _crane.Config.MarkerRange, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
            ground = default;
            var found = false;
            for (var i = 0; i < count; i++)
            {
                var body = _hits[i].rigidbody;
                if (body != null && (body == _crane.Truck || body == _crane.Magnet)) continue;
                if (body != null && _crane.Load != null && body == _crane.Load.Body) continue;
                if (found && _hits[i].distance >= ground.distance) continue;
                ground = _hits[i];
                found = true;
            }
            return found;
        }

        private void Draw(in RaycastHit ground)
        {
            var turn = Quaternion.FromToRotation(Vector3.up, ground.normal);
            var centre = ground.point + ground.normal * Lift;
            var radius = _crane.Config.MarkerRadius;
            for (var i = 0; i < _points.Length; i++)
            {
                var angle = i * Mathf.PI * 2f / _points.Length;
                _points[i] = centre + turn * new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            }
            _line.SetPositions(_points);
        }
    }
}
