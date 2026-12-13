using AF.Core;
using UnityEngine;

namespace HaulHop.Stations
{
    /// <summary>The look of a lever: the arm swings to one side or the other and the disk it stands on lights up while it is pulled.</summary>
    public sealed class MechanismLever : MonoBehaviour, ISwitchView
    {
        private static readonly int _baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField, Required, Tooltip("The disk the lever stands on.")]
        private Renderer _disk;

        [SerializeField, Required, Tooltip("The arm, which turns about its own X axis.")]
        private Transform _arm;

        [SerializeField, Tooltip("The colour of the disk while the lever is pulled.")]
        private Color _onColor = new Color(0.55f, 1f, 0.45f);

        private MaterialPropertyBlock _block;
        private float _angle = float.NaN;
        private float _swing;
        private float _speed;
        private bool _on;

        /// <summary>The angle the arm swings to each side (degrees) and the seconds a swing takes.</summary>
        public void Setup(float angle, float swingSeconds)
        {
            _swing = angle;
            _speed = angle * 2f / Mathf.Max(0.05f, swingSeconds);
            if (float.IsNaN(_angle)) Apply(-_swing);
        }

        internal void Configure(Renderer disk, Transform arm)
        {
            _disk = disk;
            _arm = arm;
        }

        public bool On => _on;

        public void Show(bool on)
        {
            if (!float.IsNaN(_angle) && _on == on) return;
            _on = on;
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
            if (float.IsNaN(_angle)) Apply(on ? _swing : -_swing);
        }

        private void Update()
        {
            if (float.IsNaN(_angle)) return;
            var target = _on ? _swing : -_swing;
            if (!Mathf.Approximately(_angle, target)) Apply(Mathf.MoveTowards(_angle, target, _speed * Time.deltaTime));
        }

        private void Apply(float angle)
        {
            _angle = angle;
            _arm.localRotation = Quaternion.Euler(angle, 0f, 0f);
        }
    }
}
