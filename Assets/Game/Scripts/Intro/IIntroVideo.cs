using System.Threading;
using Cysharp.Threading.Tasks;

namespace HaulHop.Intro
{
    /// <summary>The intro's splash video as <see cref="IntroFlow"/> drives it.</summary>
    internal interface IIntroVideo
    {
        /// <summary>True when the video has a sound track: it must then wait for the saved volumes before it plays.</summary>
        bool HasAudio { get; }

        /// <summary>Opens the decoder. False when the video could not be prepared in time; it is then skipped.</summary>
        UniTask<bool> Prepare(CancellationToken cancellation);

        /// <summary>Plays the prepared video and completes when its length has passed.</summary>
        UniTask Play(CancellationToken cancellation);
    }
}
