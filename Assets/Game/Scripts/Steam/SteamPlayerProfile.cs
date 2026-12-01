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
    /// The Steam persona name. Read once the boot is done (the Steam backend starts the API in the first boot step), then
    /// followed through <c>PersonaStateChange_t</c>, whose callbacks the backend pumps. With Steam not started (the Editor
    /// without Steam, a refused launch) it stays without a name.
    /// </summary>
    public sealed class SteamPlayerProfile : IPlayerProfile, IAsyncStartable, IDisposable
    {
        private readonly IAppBoot _boot;
        private readonly IPublisher<PlayerProfileChanged> _changed;
        private Callback<PersonaStateChange_t> _personaChanged;
        private ulong _steamId;

        public SteamPlayerProfile(IAppBoot boot, IPublisher<PlayerProfileChanged> changed)
        {
            _boot = boot;
            _changed = changed;
        }

        public string DisplayName { get; private set; } = string.Empty;

        public bool HasName => DisplayName.Length > 0;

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
                _steamId = SteamUser.GetSteamID().m_SteamID;
                SetName(SteamFriends.GetPersonaName());
            }
            catch (InvalidOperationException)
            {
                // Steamworks.NET throws while the API is not started.
                Log.Info("Steam profile: Steam is not running, no name.");
                return;
            }

            _personaChanged = Callback<PersonaStateChange_t>.Create(OnPersonaStateChange);
        }

        public void Dispose()
        {
            // Managed only: unregisters from Steamworks.NET's dispatcher, no Steam call (the API may be shut down by now).
            _personaChanged?.Dispose();
            _personaChanged = null;
        }

        private void OnPersonaStateChange(PersonaStateChange_t change)
        {
            if (change.m_ulSteamID != _steamId || (change.m_nChangeFlags & EPersonaChange.k_EPersonaChangeName) == 0)
                return;
            SetName(SteamFriends.GetPersonaName());
        }

        private void SetName(string name)
        {
            name ??= string.Empty;
            if (name == DisplayName)
                return;
            DisplayName = name;
            _changed.Publish(new PlayerProfileChanged(name));
        }
    }
}
