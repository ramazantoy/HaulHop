using System;
using AF.Core;
using NUnit.Framework;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace AF.Audio.Tests
{
    public class EmittersTests
    {
        private IObjectResolver _container;
        private Pools _pools;
        private AudioRig _rig;
        private VoicePlayer _player;
        private EmitterRunner _runner;
        private AudioClip _clip;
        private SoundCue _loop;
        private Vector3 _listener;
        private AudioOptions _options;

        [SetUp]
        public void SetUp()
        {
            _container = new ContainerBuilder().Build();
            _pools = new Pools(_container);
            _rig = new AudioRig((Transform)null);
            _options = new AudioOptions { PrewarmVoices = 2, MaxEmitterVoices = 2, EmitterHysteresis = 5f, EmitterFadeSeconds = 0f, EmitterChangesPerFrame = 8 };
            _player = new VoicePlayer(_pools, _rig, _options, () => false);
            _runner = NewRunner(_options);
            _clip = AudioClip.Create("Tone", 4410, 1, 44100, false);
            _loop = SoundCue.Create(null, loop: true, clips: _clip).With3D(1f, 30f, 0.5f);
            _listener = Vector3.zero;
        }

        [TearDown]
        public void TearDown()
        {
            _runner.Dispose();
            _player.Dispose();
            _pools.Dispose();
            _rig.Dispose();
            _container.Dispose();
            Object.DestroyImmediate(_loop);
            Object.DestroyImmediate(_clip);
        }

        private EmitterRunner NewRunner(AudioOptions options) => new EmitterRunner(_player, () => _listener, options);

        [Test]
        public void EmitterInRange_GetsAVoice_SetUpFromTheCueAndTheEmitter()
        {
            var emitters = new SoundEmitters(_runner);
            var emitter = emitters.At(_loop, new Vector3(0f, 0f, 10f));
            emitter.SetVolume(0.4f);
            emitter.SetPitch(1.7f);

            _runner.PostLateTick();

            Assert.IsTrue(emitter.IsAlive);
            Assert.IsTrue(emitter.IsAudible);
            var source = FindVoice(new Vector3(0f, 0f, 10f)).Source;
            Assert.AreSame(_clip, source.clip);
            Assert.IsTrue(source.loop);
            Assert.AreEqual(1f, source.spatialBlend);
            Assert.AreEqual(30f, source.maxDistance);
            Assert.AreEqual(0.5f, source.dopplerLevel, 0.0001f);
            Assert.AreEqual(0.4f, source.volume, 0.0001f, "The values set before it was audible are applied when it starts.");
            Assert.AreEqual(1.7f, source.pitch, 0.0001f);
        }

        [Test]
        public void EmitterOutOfRange_HoldsNoVoice_UntilTheListenerComesNear()
        {
            var emitter = new SoundEmitters(_runner).At(_loop, new Vector3(0f, 0f, 50f));

            _runner.PostLateTick();
            Assert.IsTrue(emitter.IsAlive);
            Assert.IsFalse(emitter.IsAudible);
            Assert.AreEqual(0, _player.Count, "No voice is used for what cannot be heard.");

            _listener = new Vector3(0f, 0f, 25f);
            _runner.PostLateTick();
            Assert.IsTrue(emitter.IsAudible);
        }

        [Test]
        public void OnTheEdge_TheVoiceIsKeptThroughTheMargin_AndGivenBackBeyondIt()
        {
            var emitter = new SoundEmitters(_runner).At(_loop, new Vector3(0f, 0f, 29f));
            _runner.PostLateTick();
            Assert.IsTrue(emitter.IsAudible);

            _listener = new Vector3(0f, 0f, -4f); // 33 m: past the range, inside the margin
            _runner.PostLateTick();
            Assert.IsTrue(emitter.IsAudible);

            _listener = new Vector3(0f, 0f, -7f); // 36 m
            _runner.PostLateTick();
            Assert.IsFalse(emitter.IsAudible);
            Assert.IsTrue(emitter.IsAlive, "Out of range is not the end of the emitter.");
            Assert.AreEqual(0, _player.Count);

            _listener = new Vector3(0f, 0f, -4f); // 33 m again: a voice is not given back for the margin
            _runner.PostLateTick();
            Assert.IsFalse(emitter.IsAudible);
        }

        [Test]
        public void MoreEmittersThanVoices_TheNearestOnesGetThem()
        {
            var emitters = new SoundEmitters(_runner);
            var near = emitters.At(_loop, new Vector3(0f, 0f, 5f));
            var far = emitters.At(_loop, new Vector3(0f, 0f, 20f));
            var middle = emitters.At(_loop, new Vector3(0f, 0f, 10f));

            _runner.PostLateTick();

            Assert.IsTrue(near.IsAudible);
            Assert.IsTrue(middle.IsAudible);
            Assert.IsFalse(far.IsAudible);
            Assert.AreEqual(2, _runner.AudibleCount);
        }

        [Test]
        public void ANearerEmitter_TakesAVoiceFromAFartherOne_ButOnlyAClearlyNearerOne()
        {
            var emitters = new SoundEmitters(_runner);
            var first = emitters.At(_loop, new Vector3(0f, 0f, 10f));
            var second = emitters.At(_loop, new Vector3(0f, 0f, 12f));
            _runner.PostLateTick();
            var slightlyNearer = emitters.At(_loop, new Vector3(0f, 0f, 11f));
            _runner.PostLateTick();
            Assert.IsFalse(slightlyNearer.IsAudible, "A voice in use is kept against a newcomer that is only a little nearer.");
            Assert.IsTrue(second.IsAudible);

            var nearer = emitters.At(_loop, new Vector3(0f, 0f, 3f));
            _runner.PostLateTick();

            Assert.IsTrue(nearer.IsAudible);
            Assert.IsTrue(first.IsAudible);
            Assert.IsFalse(second.IsAudible, "The farthest holder gave its voice back.");
            Assert.IsFalse(slightlyNearer.IsAudible);
            Assert.AreEqual(2, _runner.AudibleCount);
        }

        [Test]
        public void VoicesChangeAFewPerFrame_NeverAboveTheLimit()
        {
            _options.EmitterChangesPerFrame = 1;
            _options.MaxEmitterVoices = 3;
            _runner.Dispose();
            _runner = NewRunner(_options);
            var emitters = new SoundEmitters(_runner);
            for (var i = 0; i < 3; i++)
                emitters.At(_loop, new Vector3(0f, 0f, 2f + i));

            _runner.PostLateTick();
            Assert.AreEqual(1, _runner.AudibleCount);
            _runner.PostLateTick();
            Assert.AreEqual(2, _runner.AudibleCount);
            _runner.PostLateTick();
            Assert.AreEqual(3, _runner.AudibleCount);
            _runner.PostLateTick();
            Assert.AreEqual(3, _runner.AudibleCount);
        }

        [Test]
        public void AttachedEmitter_FollowsItsTarget_AndEndsWhenItIsDestroyed()
        {
            var target = new GameObject("Engine").transform;
            target.position = new Vector3(3f, 0f, 4f);
            try
            {
                var emitter = new SoundEmitters(_runner).Attach(_loop, target);
                _runner.PostLateTick();
                Assert.AreEqual(new Vector3(3f, 0f, 4f), FindVoice(target.position).transform.position);

                target.position = new Vector3(7f, 1f, 2f);
                _runner.PostLateTick();
                Assert.AreEqual(new Vector3(7f, 1f, 2f), FindVoice(target.position).transform.position);

                Object.DestroyImmediate(target.gameObject);
                _runner.PostLateTick();

                Assert.IsFalse(emitter.IsAlive);
                Assert.IsFalse(emitter.IsAudible);
                Assert.AreEqual(0, _player.Count);
            }
            finally
            {
                if (target != null)
                    Object.DestroyImmediate(target.gameObject);
            }
        }

        [Test]
        public void SetPosition_MovesAFixedEmitter()
        {
            var emitter = new SoundEmitters(_runner).At(_loop, new Vector3(0f, 0f, 5f));
            _runner.PostLateTick();

            emitter.SetPosition(new Vector3(0f, 0f, 8f));
            _runner.PostLateTick();

            Assert.AreEqual(new Vector3(0f, 0f, 8f), FindVoice(new Vector3(0f, 0f, 8f)).transform.position);
        }

        [Test]
        public void VolumeAndPitch_AreWrittenToTheVoiceOnceAudible_Clamped()
        {
            var emitter = new SoundEmitters(_runner).At(_loop, new Vector3(0f, 0f, 5f));
            _runner.PostLateTick();
            var source = FindVoice(new Vector3(0f, 0f, 5f)).Source;

            emitter.SetVolume(2f);
            emitter.SetPitch(10f);

            Assert.AreEqual(1f, source.volume, 0.0001f);
            Assert.AreEqual(3f, source.pitch, 0.0001f);
        }

        [Test]
        public void Stop_EndsTheEmitterAndGivesBackItsVoice()
        {
            var emitters = new SoundEmitters(_runner);
            var emitter = emitters.At(_loop, new Vector3(0f, 0f, 5f));
            _runner.PostLateTick();

            emitter.Stop();
            _runner.PostLateTick();

            Assert.IsFalse(emitter.IsAlive);
            Assert.IsFalse(emitter.IsAudible);
            Assert.AreEqual(0, _player.Count);
            Assert.DoesNotThrow(() => emitter.SetVolume(0.5f));
            Assert.DoesNotThrow(() => emitter.Stop());
            Assert.DoesNotThrow(() => default(SoundEmitter).Stop());
            Assert.IsFalse(default(SoundEmitter).IsAlive);
        }

        [Test]
        public void EndingTheScope_EndsItsEmittersAndTheirVoices_OnlyThose()
        {
            var scene = new SoundEmitters(_runner);
            var root = new SoundEmitters(_runner);
            var mine = scene.At(_loop, new Vector3(0f, 0f, 5f));
            var kept = root.At(_loop, new Vector3(0f, 0f, 6f));
            _runner.PostLateTick();
            Assert.AreEqual(2, _player.Count);

            scene.Dispose();

            Assert.IsFalse(mine.IsAlive);
            Assert.IsTrue(kept.IsAlive);
            Assert.IsTrue(kept.IsAudible);
            Assert.AreEqual(1, _player.Count);
            Assert.Throws<ObjectDisposedException>(() => scene.At(_loop, Vector3.zero));
        }

        [Test]
        public void EndingTheScope_AlsoCutsAVoiceThatIsStillFadingOut()
        {
            _options.EmitterFadeSeconds = 5f;
            _runner.Dispose();
            _runner = NewRunner(_options);
            var scene = new SoundEmitters(_runner);
            scene.At(_loop, new Vector3(0f, 0f, 5f));
            _runner.PostLateTick();
            _listener = new Vector3(0f, 0f, -40f);
            _runner.PostLateTick();
            Assert.AreEqual(1, _player.Count, "Out of range: the voice is fading out, not yet back in the pool.");

            scene.Dispose();

            Assert.AreEqual(0, _player.Count);
        }

        [Test]
        public void ACueThatDoesNotLoop_IsRefused()
        {
            var shot = SoundCue.Create(null, clips: _clip);
            try
            {
                Assert.Throws<ArgumentException>(() => new SoundEmitters(_runner).At(shot, Vector3.zero));
                Assert.Throws<ArgumentNullException>(() => new SoundEmitters(_runner).At(null, Vector3.zero));
                Assert.Throws<ArgumentNullException>(() => new SoundEmitters(_runner).Attach(_loop, null));
            }
            finally
            {
                Object.DestroyImmediate(shot);
            }
        }

        // The voice in use at a place: playing voices sit active under the rig, waiting ones are inactive.
        private SoundVoice FindVoice(Vector3 position)
        {
            foreach (var voice in _rig.Root.GetComponentsInChildren<SoundVoice>())
            {
                if (voice.gameObject.activeInHierarchy && (voice.transform.position - position).sqrMagnitude < 0.0001f)
                    return voice;
            }
            Assert.Fail($"No playing voice at {position}.");
            return null;
        }
    }
}
