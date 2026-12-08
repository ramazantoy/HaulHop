using System;

namespace HaulHop.Loading
{
    /// <summary>
    /// The game's hold on the loading screen: the scene loader uncovers the new scene as soon as it is loaded, but a scene that is
    /// still waiting for something (the host, the world) keeps the curtain down and says what it waits for.
    /// </summary>
    public interface ILoadingCurtain
    {
        /// <summary>
        /// Keeps the screen covered until the handle is disposed, then uncovers it. Take it while the scene is being built, before the
        /// loader uncovers it; a hold taken later has nothing to keep.
        /// </summary>
        IDisposable Hold();

        /// <summary>The stage text (an entry of the UI string table) and the progress from 0 to 1 it stands for.</summary>
        void SetStage(string textKey, float progress);
    }
}
