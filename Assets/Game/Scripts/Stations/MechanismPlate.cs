using AF.Core;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>The look of a plate: it sinks and lights up while it works.</summary>
    public sealed class MechanismPlate : MonoBehaviour, ISwitchView
    {
        private static readonly int _baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField, Required, Tooltip("The plate's disk.")]
        private Renderer _disk;

        [SerializeField, Tooltip("How far the disk sinks while it works (m).")]
        private float _sink = 0.04f;

        [SerializeField, Tooltip("The colour of the disk while it works.")]
        private Color _onColor = new Color(0.55f, 1f, 0.45f);

        private MaterialPropertyBlock _block;
        private float _restY;
        private bool _shown;
        private bool _on;

        internal void Configure(Renderer disk)
        {
            _disk = disk;
        }

        /// <summary>Shows the plate as working or not; does nothing if it already shows so.</summary>
        public void Show(bool on)
        {
            if (_shown && _on == on) return;
            if (!_shown) _restY = _disk.transform.localPosition.y;
            _shown = true;
            _on = on;
            var disk = _disk.transform;
            disk.localPosition = new Vector3(disk.localPosition.x, _restY - (on ? _sink : 0f), disk.localPosition.z);
            if (_block == null) _block = new MaterialPropertyBlock();
            if (on)
            {
                _block.SetColor(_baseColor, _onColor);
                _disk.SetPropertyBlock(_block);
            }
            else
            {
                _disk.SetPropertyBlock(null);
            }
        }
    }
}
