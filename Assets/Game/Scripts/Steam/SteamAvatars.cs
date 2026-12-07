using HaulHop.Platform;
using Steamworks;

namespace HaulHop.Steam
{
    /// <summary>Steam avatars of any player (the local one, a lobby member, a friend) as the motorless <see cref="PlayerAvatar"/>.</summary>
    internal static class SteamAvatars
    {
        private const int NoImage = 0;
        private const int ImagePending = -1;

        /// <summary>
        /// The avatar Steam has now, or null when the player has none or Steam has not loaded it yet; asking starts the load and
        /// <c>AvatarImageLoaded_t</c> follows, so callers read again then.
        /// </summary>
        public static PlayerAvatar Read(CSteamID steamId)
        {
            var image = SteamFriends.GetLargeFriendAvatar(steamId);
            if (image == NoImage || image == ImagePending)
                return null;
            if (!SteamUtils.GetImageSize(image, out var width, out var height) || width == 0 || height == 0)
                return null;
            var rgba = new byte[width * height * 4];
            return SteamUtils.GetImageRGBA(image, rgba, rgba.Length) ? new PlayerAvatar((int)width, (int)height, rgba) : null;
        }
    }
}
