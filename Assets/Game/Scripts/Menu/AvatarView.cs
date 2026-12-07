using System;
using HaulHop.Platform;
using UnityEngine;
using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    /// <summary>
    /// Shows a <see cref="PlayerAvatar"/> (raw RGBA, no engine types) in an <see cref="Image"/>: builds the texture, replaces it
    /// when the picture changes and destroys it with the view. A picture that is the same object as the shown one costs nothing.
    /// </summary>
    internal sealed class AvatarView : IDisposable
    {
        private readonly Image _image;
        private Texture2D _texture;
        private PlayerAvatar _shown;

        public AvatarView(Image image) => _image = image;

        public bool HasAvatar => _shown != null;

        public void Show(PlayerAvatar avatar)
        {
            if (ReferenceEquals(avatar, _shown))
                return;
            _shown = avatar;
            Release();
            if (avatar == null)
                return;
            _texture = new Texture2D(avatar.Width, avatar.Height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            _texture.LoadRawTextureData(avatar.ToBottomUp());
            _texture.Apply();
            _image.image = _texture;
        }

        public void Dispose()
        {
            _shown = null;
            Release();
        }

        private void Release()
        {
            _image.image = null;
            if (_texture != null)
                UnityEngine.Object.Destroy(_texture);
            _texture = null;
        }
    }
}
