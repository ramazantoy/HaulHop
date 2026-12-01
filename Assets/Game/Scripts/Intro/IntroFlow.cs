using System;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace HaulHop.Intro
{
    /// <summary>
    /// Plays the splash video while the boot steps run, then opens the menu once both are done. A silent video starts as soon
    /// as it is prepared; one with sound waits for the boot first, which applies the saved volumes. A video that cannot be
    /// prepared is skipped. If a boot step fails, the game stays in the intro (AppBoot has logged it).
    /// </summary>
    internal sealed class IntroFlow : IAsyncStartable
    {
        private readonly IIntroVideo _video;
        private readonly IAppBoot _boot;
        private readonly ISceneLoader _scenes;

        public IntroFlow(IIntroVideo video, IAppBoot boot, ISceneLoader scenes)
        {
            _video = video;
            _boot = boot;
            _scenes = scenes;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await UniTask.WhenAll(ShowVideo(cancellation), _boot.WaitReady(cancellation));
            }
            catch (Exception exception) when (!(exception is OperationCanceledException))
            {
                // AppBoot has already logged the failed step.
                return;
            }

            await _scenes.Load<MenuState>(Scenes.Menu);
        }

        private async UniTask ShowVideo(CancellationToken cancellation)
        {
            if (!await _video.Prepare(cancellation))
                return;
            if (_video.HasAudio)
                await _boot.WaitReady(cancellation);
            await _video.Play(cancellation);
        }
    }
}
