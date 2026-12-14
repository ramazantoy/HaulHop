using AF.Core;
using UnityEngine;

namespace HaulHop.Cargo
{
    /// <summary>The frame that shows where a plank goes: gone once one lies there, lit while letting go would put one there.</summary>
    public sealed class PlankSeatView : MonoBehaviour
    {
        private static readonly int _baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField, Required, Tooltip("The frame's pieces.")]
        private Renderer[] _frame = new Renderer[0];

        private MaterialPropertyBlock _block;
        private Color _color;
        private bool _shown = true;

        internal void Configure(Renderer[] frame) => _frame = frame;

        public void Show(bool visible, Color color)
        {
            if (_block != null && visible == _shown && color == _color) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            _shown = visible;
            _color = color;
            _block.SetColor(_baseColor, color);
            foreach (var piece in _frame)
            {
                piece.enabled = visible;
                piece.SetPropertyBlock(_block);
            }
        }
    }
}
