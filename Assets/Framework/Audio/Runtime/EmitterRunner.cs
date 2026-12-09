using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace AF.Audio
{
    /// <summary>
    /// Hands the voices out to the emitters of every scope each frame: an emitter within its cue's max distance of the listener
    /// is a candidate (<see cref="AudibleRange"/>), the nearest ones up to <see cref="AudioOptions.MaxEmitterVoices"/> get a
    /// voice (<see cref="EmitterBudget"/>), the rest give theirs back. Voices change a few per frame, never all at once.
    /// </summary>
    internal sealed class EmitterRunner : IPostLateTickable, IDisposable
    {
        private readonly VoicePlayer _player;
        private readonly Func<Vector3> _listenerPosition;
        private readonly int _maxVoices;
        private readonly float _hysteresis;
        private readonly float _fadeSeconds;
        private readonly int _changesPerFrame;
        private readonly List<Emitter> _emitters = new List<Emitter>();
        private readonly int[] _picked;
        private float[] _keys = new float[8];
        private bool[] _chosen = new bool[8];

        [Inject]
        public EmitterRunner(VoicePlayer player, ListenerFollower listener, AudioOptions options)
            : this(player, () => listener.Position, options)
        {
        }

        // Tests pass their own listener position.
        internal EmitterRunner(VoicePlayer player, Func<Vector3> listenerPosition, AudioOptions options)
        {
            _player = player;
            _listenerPosition = listenerPosition;
            _maxVoices = Math.Max(0, options.MaxEmitterVoices);
            _hysteresis = Math.Max(0f, options.EmitterHysteresis);
            _fadeSeconds = Math.Max(0f, options.EmitterFadeSeconds);
            _changesPerFrame = Math.Max(1, options.EmitterChangesPerFrame);
            _picked = new int[_maxVoices];
        }

        /// <summary>Emitters that hold a voice now.</summary>
        public int AudibleCount
        {
            get
            {
                var count = 0;
                foreach (var emitter in _emitters)
                {
                    if (emitter.Alive && emitter.Audible)
                        count++;
                }
                return count;
            }
        }

        public Emitter Add(SoundCue cue, Transform target, Vector3 position, object owner)
        {
            if (cue == null)
                throw new ArgumentNullException(nameof(cue));
            if (!cue.Loop)
                throw new ArgumentException($"The sound cue {cue.name} does not loop: an emitter plays a loop. Play a one-shot with ISounds.PlayAt.", nameof(cue));
            var emitter = new Emitter(cue, target, position, owner);
            _emitters.Add(emitter);
            return emitter;
        }

        /// <summary>Ends at once every emitter <paramref name="owner"/> made, and the voices they held.</summary>
        public void StopOwned(object owner)
        {
            for (var i = _emitters.Count - 1; i >= 0; i--)
            {
                if (_emitters[i].Owner != owner)
                    continue;
                _emitters[i].Stop(0f);
                _emitters.RemoveAt(i);
            }
            _player.StopOwned(owner);
        }

        public void PostLateTick()
        {
            if (_emitters.Count == 0)
                return;

            // Drop the ended ones, follow the targets.
            for (var i = _emitters.Count - 1; i >= 0; i--)
            {
                var emitter = _emitters[i];
                if (emitter.Alive && emitter.HasTarget && emitter.Target == null)
                    emitter.Stop(0f);
                if (!emitter.Alive)
                {
                    _emitters.RemoveAt(i);
                    continue;
                }
                if (emitter.HasTarget)
                    emitter.Position = emitter.Target.position;
                emitter.MoveVoice();
            }

            var count = _emitters.Count;
            EnsureCapacity(count);
            var listener = _listenerPosition();
            for (var i = 0; i < count; i++)
            {
                var emitter = _emitters[i];
                var audible = emitter.Audible;
                var distance = Vector3.Distance(listener, emitter.Position);
                if (!AudibleRange.Next(audible, distance, emitter.Cue.MaxDistance, _hysteresis))
                    _keys[i] = float.PositiveInfinity;
                else
                    // One that already has a voice keeps it against an equally near newcomer.
                    _keys[i] = audible ? distance - _hysteresis : distance;
            }

            var pickedCount = EmitterBudget.Pick(_keys, count, _maxVoices, _picked);
            Array.Clear(_chosen, 0, count);
            for (var p = 0; p < pickedCount; p++)
                _chosen[_picked[p]] = true;

            // Giving back first frees voices for the newcomers; what the changes of this frame leave over waits for the next.
            var changes = 0;
            var voices = 0;
            for (var i = 0; i < count; i++)
            {
                var emitter = _emitters[i];
                if (!emitter.Audible)
                    continue;
                if (!_chosen[i] && changes < _changesPerFrame)
                {
                    emitter.StopVoice(_fadeSeconds);
                    changes++;
                    continue;
                }
                voices++;
            }
            for (var p = 0; p < pickedCount && changes < _changesPerFrame && voices < _maxVoices; p++)
            {
                var emitter = _emitters[_picked[p]];
                if (emitter.Audible)
                    continue;
                changes++;
                if (Acquire(emitter))
                    voices++;
            }
        }

        // The pools went with the root; so did the voices.
        public void Dispose() => _emitters.Clear();

        private bool Acquire(Emitter emitter)
        {
            var voice = _player.Play(emitter.Cue, emitter.Position, emitter.Owner);
            if (!voice.IsPlaying)
                return false;
            emitter.StartVoice(voice);
            // Not every engine of a kind in step, and not always from the first sample.
            var source = emitter.Voice.Source;
            if (source.clip != null && source.clip.length > 0f)
                source.time = Random.value * source.clip.length;
            return true;
        }

        private void EnsureCapacity(int count)
        {
            if (_keys.Length >= count)
                return;
            var size = Math.Max(count, _keys.Length * 2);
            _keys = new float[size];
            _chosen = new bool[size];
        }
    }
}
