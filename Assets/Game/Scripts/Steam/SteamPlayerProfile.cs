using System;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Platform;
using MessagePipe;
using Steamworks;
using VContainer.Unity;

namespace HaulHop.Steam
{
    /// <summary>
    /// The Steam persona name and avatar. Read once the boot is done (the Steam backend starts the API in the first boot step),
    /// then followed through <c>PersonaStateChange_t</c>, whose callbacks the backend pumps. Steam may not have the image yet:
    /// the request then returns -1 and <c>AvatarImageLoaded_t</c> delivers it. With Steam not started (the Editor without Steam,
    /// a refused launch) it stays without a name and picture.
    /// </summary>
    public sealed class SteamPlayerProfile : IPlayerProfile, IAsyncStartable, IDisposable
    {
        private const int NoImage = 0;
        private const int ImagePending = -1;

        private readonly IAppBoot _boot;
        private readonly IPublisher<PlayerProfileChanged> _changed;
        private Callback<PersonaStateChange_t> _personaChanged;
        private Callback<AvatarImageLoaded_t> _avatarLoaded;
        private CSteamID _steamId;

        public SteamPlayerProfile(IAppBoot boot, IPublisher<PlayerProfileChanged> changed)
        {
            _boot = boot;
            _changed = changed;
        }

        public string DisplayName { get; private set; } = string.Empty;

        public bool HasName => DisplayName.Length > 0;

        public PlayerAvatar Avatar { get; private set; }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _boot.WaitReady(cancellation);
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                // AppBoot has logged the failed step; no name then.
                return;
            }

            try
            {
                _steamId = SteamUser.GetSteamID();
                // Callbacks first: the avatar read below may have to wait for AvatarImageLoaded_t.
                _personaChanged = Callback<PersonaStateChange_t>.Create(OnPersonaStateChange);
                _avatarLoaded = Callback<AvatarImageLoaded_t>.Create(OnAvatarLoaded);
                Refresh(readName: true);
            }
            catch (InvalidOperationException)
            {
                // Steamworks.NET throws while the API is not started.
                Log.Info("Steam profile: Steam is not running, no name.");
                Dispose();
            }
        }

        public void Dispose()
        {
            // Managed only: unregisters from Steamworks.NET's dispatcher, no Steam call (the API may be shut down by now).
            _personaChanged?.Dispose();
            _personaChanged = null;
            _avatarLoaded?.Dispose();
            _avatarLoaded = null;
        }

        private void OnPersonaStateChange(PersonaStateChange_t change)
        {
            if (change.m_ulSteamID != _steamId.m_SteamID)
                return;
            var nameChanged = (change.m_nChangeFlags & EPersonaChange.k_EPersonaChangeName) != 0;
            var avatarChanged = (change.m_nChangeFlags & EPersonaChange.k_EPersonaChangeAvatar) != 0;
            if (nameChanged || avatarChanged)
                Refresh(nameChanged);
        }

        private void OnAvatarLoaded(AvatarImageLoaded_t loaded)
        {
            if (loaded.m_steamID != _steamId)
                return;
            Refresh(readName: false);
        }

        private void Refresh(bool readName)
        {
            var name = readName ? SteamFriends.GetPersonaName() ?? string.Empty : DisplayName;
            var avatar = ReadAvatar();
            var changed = name != DisplayName || avatar != null;
            DisplayName = name;
            if (avatar != null)
                Avatar = avatar;
            if (changed)
                _changed.Publish(new PlayerProfileChanged(name));
        }

        /// <summary>The avatar Steam has now, or null when it has none or has not loaded it yet (the callback comes back here).</summary>
        private PlayerAvatar ReadAvatar()
        {
            var image = SteamFriends.GetLargeFriendAvatar(_steamId);
            if (image == NoImage || image == ImagePending)
                return null;
            if (!SteamUtils.GetImageSize(image, out var width, out var height) || width == 0 || height == 0)
                return null;
            var rgba = new byte[width * height * 4];
            return SteamUtils.GetImageRGBA(image, rgba, rgba.Length) ? new PlayerAvatar((int)width, (int)height, rgba) : null;
        }
    }
}
