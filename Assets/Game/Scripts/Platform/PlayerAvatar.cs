using System;

namespace HaulHop.Platform
{
    /// <summary>
    /// The player's profile picture as raw RGBA bytes, first row on top (how stores hand images out). Kept free of engine types so
    /// the platform assembly stays SDK- and engine-free; the view turns it into a texture.
    /// </summary>
    public sealed class PlayerAvatar
    {
        private const int BytesPerPixel = 4;

        private readonly byte[] _rgba;

        public PlayerAvatar(int width, int height, byte[] rgba)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "An avatar needs a positive size.");
            if (rgba == null || rgba.Length != width * height * BytesPerPixel)
                throw new ArgumentException("The pixel data does not match width x height x 4.", nameof(rgba));
            Width = width;
            Height = height;
            _rgba = rgba;
        }

        public int Width { get; }

        public int Height { get; }

        /// <summary>A copy with the rows in the opposite order: the layout a texture wants (first row at the bottom).</summary>
        public byte[] ToBottomUp()
        {
            var rowLength = Width * BytesPerPixel;
            var flipped = new byte[_rgba.Length];
            for (var row = 0; row < Height; row++)
                Buffer.BlockCopy(_rgba, row * rowLength, flipped, (Height - 1 - row) * rowLength, rowLength);
            return flipped;
        }
    }
}
