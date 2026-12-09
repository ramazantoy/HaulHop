using System;
using UnityEngine;

namespace AF.Audio
{
    /// <summary>
    /// Owns the emitters made through it and ends them when disposed. Registered in the root as Scoped, like <see cref="ScopeSounds"/>;
    /// the voices are shared and handed out by the root's <see cref="EmitterRunner"/>.
    /// </summary>
    internal sealed class SoundEmitters : ISoundEmitters, IDisposable
    {
        private readonly EmitterRunner _runner;
        private bool _disposed;

        public SoundEmitters(EmitterRunner runner) => _runner = runner;

        public SoundEmitter Attach(SoundCue cue, Transform target)
        {
            ThrowIfDisposed();
            if (target == null)
                throw new ArgumentNullException(nameof(target));
            return new SoundEmitter(_runner.Add(cue, target, target.position, this));
        }

        public SoundEmitter At(SoundCue cue, Vector3 position)
        {
            ThrowIfDisposed();
            return new SoundEmitter(_runner.Add(cue, null, position, this));
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            _runner.StopOwned(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ISoundEmitters), "The scope that made this instance is gone.");
        }
    }
}
