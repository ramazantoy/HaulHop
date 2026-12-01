using System;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Video;

namespace HaulHop.Intro
{
    /// <summary>
    /// Plays the splash on the camera's far plane. The VideoPlayer has Play On Awake off: <see cref="IntroFlow"/> starts it.
    /// It is prepared first (opening the decoder can stall the first frames for seconds), then plays for its own length on
    /// unscaled time; no player event is listened to. Its sound goes through an AudioSource on the Music mixer group, so the
    /// player's volume settings apply. A video that does not prepare in time is given up on, so the game never stays black.
    /// </summary>
    public sealed class IntroVideoView : MonoBehaviour, IIntroVideo
    {
        private const float PrepareTimeoutSeconds = 6f;

        [SerializeField, Required] private VideoPlayer _player;

        bool IIntroVideo.HasAudio => _player.clip != null && _player.clip.audioTrackCount > 0;

        async UniTask<bool> IIntroVideo.Prepare(CancellationToken cancellation)
        {
            if (_player.isPrepared)
                return true;

            _player.Prepare();
            if (await WaitUntilPrepared(cancellation))
                return true;

            Log.Warning($"Intro video was not prepared within {PrepareTimeoutSeconds:0.#} s; skipping it.", this);
            return false;
        }

        async UniTask IIntroVideo.Play(CancellationToken cancellation)
        {
            _player.Play();
            if (_player.clip != null)
                await UniTask.Delay(TimeSpan.FromSeconds(_player.clip.length), DelayType.UnscaledDeltaTime, cancellationToken: cancellation);
        }

        /// <summary>True when the player got ready before the limit ran out.</summary>
        private async UniTask<bool> WaitUntilPrepared(CancellationToken cancellation)
        {
            using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            var winner = await UniTask.WhenAny(
                UniTask.WaitUntil(() => _player.isPrepared, cancellationToken: stop.Token),
                UniTask.Delay(TimeSpan.FromSeconds(PrepareTimeoutSeconds), DelayType.UnscaledDeltaTime, cancellationToken: stop.Token));
            stop.Cancel();
            return winner == 0;
        }
    }
}
