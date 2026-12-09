using UnityEngine;

namespace AF.Audio
{
    /// <summary>
    /// The state of one <see cref="SoundEmitter"/>: where it is, how it should sound, and the voice it holds while it is audible.
    /// The <see cref="EmitterRunner"/> hands voices out and takes them back.
    /// </summary>
    internal sealed class Emitter
    {
        private SoundHandle _voice;

        public Emitter(SoundCue cue, Transform target, Vector3 position, object owner)
        {
            Cue = cue;
            Target = target;
            HasTarget = target != null;
            Position = position;
            Owner = owner;
            Volume = cue.Volume;
            Pitch = cue.PickPitch();
            Alive = true;
        }

        public SoundCue Cue { get; }
        public Transform Target { get; }
        public bool HasTarget { get; }
        public object Owner { get; }
        public Vector3 Position { get; set; }
        public float Volume { get; private set; }
        public float Pitch { get; private set; }
        public bool Alive { get; private set; }

        /// <summary>True while it holds a voice that is still playing.</summary>
        public bool Audible => _voice.IsPlaying;

        public SoundVoice Voice => _voice.Voice;

        public void SetVolume(float volume)
        {
            Volume = Mathf.Clamp01(volume);
            _voice.SetVolume(Volume);
        }

        public void SetPitch(float pitch)
        {
            Pitch = Mathf.Clamp(pitch, -3f, 3f);
            _voice.SetPitch(Pitch);
        }

        /// <summary>Takes a playing voice and gives it the emitter's current volume and pitch.</summary>
        public void StartVoice(SoundHandle voice)
        {
            _voice = voice;
            voice.SetPitch(Pitch);
            voice.SetVolume(Volume);
        }

        public void StopVoice(float fadeSeconds)
        {
            _voice.Stop(fadeSeconds);
            _voice = default;
        }

        public void MoveVoice()
        {
            if (Audible)
                _voice.Voice.transform.position = Position;
        }

        /// <summary>Ends the emitter for good; its voice, if any, fades out.</summary>
        public void Stop(float fadeSeconds)
        {
            if (!Alive)
                return;
            Alive = false;
            StopVoice(fadeSeconds);
        }
    }
}
