using UnityEngine;

namespace AF.Audio
{
    /// <summary>
    /// Looping sounds that follow a transform or stay in a place, such as an engine or an ambience. Unlike <see cref="ISounds"/>,
    /// which plays one sound on one voice, an emitter is a logical source: it holds a voice only while the listener is within
    /// the cue's max distance (plus a margin) and the voices the options allow are not all taken by nearer emitters, so a
    /// scene can have many. Resolved per scope: the emitters made through a scene's instance end with that scene.
    /// </summary>
    public interface ISoundEmitters
    {
        /// <summary>An emitter that follows <paramref name="target"/>; it ends when the target is destroyed. The cue must loop.</summary>
        SoundEmitter Attach(SoundCue cue, Transform target);

        /// <summary>An emitter at <paramref name="position"/>; <see cref="SoundEmitter.SetPosition"/> moves it. The cue must loop.</summary>
        SoundEmitter At(SoundCue cue, Vector3 position);
    }
}
