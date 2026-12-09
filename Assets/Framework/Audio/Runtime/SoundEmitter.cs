using UnityEngine;

namespace AF.Audio
{
    /// <summary>
    /// A looping sound that lives at a place, and that holds a real voice only while the listener is within range and a voice is
    /// free. Volume, pitch and position are the emitter's own, so they are right the moment a voice is given. A default emitter is
    /// dead; once an emitter ends it stays dead, so holding it is safe.
    /// </summary>
    public readonly struct SoundEmitter
    {
        private readonly Emitter _emitter;

        internal SoundEmitter(Emitter emitter) => _emitter = emitter;

        /// <summary>True until the emitter is stopped, its target is destroyed, or its scope ends.</summary>
        public bool IsAlive => _emitter != null && _emitter.Alive;

        /// <summary>True while it holds a voice, that is, while it can be heard.</summary>
        public bool IsAudible => IsAlive && _emitter.Audible;

        /// <summary>Sets the volume (clamped to 0..1, on top of the cue's mixer group); the cue's volume until it is set.</summary>
        public void SetVolume(float volume)
        {
            if (IsAlive)
                _emitter.SetVolume(volume);
        }

        /// <summary>Sets the pitch (clamped to -3..3); a pitch picked from the cue's range until it is set.</summary>
        public void SetPitch(float pitch)
        {
            if (IsAlive)
                _emitter.SetPitch(pitch);
        }

        /// <summary>Moves a fixed emitter. An emitter attached to a transform follows it instead.</summary>
        public void SetPosition(Vector3 position)
        {
            if (IsAlive)
                _emitter.Position = position;
        }

        /// <summary>Ends the emitter, fading its voice out over <paramref name="fadeSeconds"/> if it holds one.</summary>
        public void Stop(float fadeSeconds = 0f)
        {
            if (_emitter != null)
                _emitter.Stop(fadeSeconds);
        }
    }
}
