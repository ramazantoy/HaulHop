using System;
using AF.Audio;
using AF.Core;
using MessagePipe;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>
    /// The menu's looping track: it starts with the menu and fades out under the loading screen when the menu is left. The
    /// next scene plays its own music, if it has any.
    /// </summary>
    internal sealed class MenuMusic : IStartable, IDisposable
    {
        private readonly IMusic _music;
        private readonly MenuAudioConfig _config;
        private readonly IDisposable _subscription;

        public MenuMusic(IMusic music, MenuAudioConfig config, ISubscriber<SceneLoadingChanged> loadingChanged)
        {
            _music = music;
            _config = config;
            // On the load rather than on dispose: when the app quits, the music may be gone before this scene's scope.
            _subscription = loadingChanged.Subscribe(change =>
            {
                if (change.IsLoading)
                    _music.Stop(_config.MusicFadeOut);
            });
        }

        public void Start() => _music.Play(_config.Music, _config.MusicFadeIn);

        public void Dispose() => _subscription.Dispose();
    }
}
