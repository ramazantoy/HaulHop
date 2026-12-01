using System;
using System.Collections.Generic;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Intro;
using NUnit.Framework;

namespace HaulHop.Tests.Intro
{
    public sealed class IntroFlowTests
    {
        private FakeVideo _video;
        private FakeBoot _boot;
        private FakeSceneLoader _scenes;
        private IntroFlow _flow;

        [SetUp]
        public void SetUpFlow()
        {
            _video = new FakeVideo();
            _boot = new FakeBoot();
            _scenes = new FakeSceneLoader();
            _flow = new IntroFlow(_video, _boot, _scenes);
        }

        [Test]
        public void SilentVideo_PlaysWhileTheBootRuns_AndTheMenuWaitsForBoth()
        {
            var running = _flow.StartAsync(CancellationToken.None);
            _video.Prepared.TrySetResult(true);
            Assert.IsTrue(_video.Started, "A silent video does not wait for the boot.");

            _video.Finished.TrySetResult();
            CollectionAssert.IsEmpty(_scenes.Loads, "The boot is still running.");

            _boot.Ready.TrySetResult();
            CollectionAssert.AreEqual(new[] { "MenuState Menu" }, _scenes.Loads);
            Assert.AreEqual(UniTaskStatus.Succeeded, running.Status);
        }

        [Test]
        public void VideoWithSound_WaitsForTheBoot_SoTheSavedVolumesApply()
        {
            _video.HasAudio = true;
            var running = _flow.StartAsync(CancellationToken.None);
            _video.Prepared.TrySetResult(true);
            Assert.IsFalse(_video.Started, "The saved volumes are not applied yet.");

            _boot.Ready.TrySetResult();
            Assert.IsTrue(_video.Started);
            CollectionAssert.IsEmpty(_scenes.Loads, "The video is still playing.");

            _video.Finished.TrySetResult();
            CollectionAssert.AreEqual(new[] { "MenuState Menu" }, _scenes.Loads);
            Assert.AreEqual(UniTaskStatus.Succeeded, running.Status);
        }

        [Test]
        public void VideoThatDoesNotPrepare_IsSkipped()
        {
            var running = _flow.StartAsync(CancellationToken.None);
            _video.Prepared.TrySetResult(false);

            _boot.Ready.TrySetResult();

            Assert.IsFalse(_video.Started);
            CollectionAssert.AreEqual(new[] { "MenuState Menu" }, _scenes.Loads);
            Assert.AreEqual(UniTaskStatus.Succeeded, running.Status);
        }

        [Test]
        public void FailedBoot_StaysInTheIntro()
        {
            var running = _flow.StartAsync(CancellationToken.None);
            _video.Prepared.TrySetResult(true);
            _video.Finished.TrySetResult();

            _boot.Ready.TrySetException(new InvalidOperationException("A boot step failed."));

            CollectionAssert.IsEmpty(_scenes.Loads);
            Assert.AreEqual(UniTaskStatus.Succeeded, running.Status, "The failure is AppBoot's to log, not the intro's.");
        }

        [Test]
        public void Cancelled_EndsCancelled_WithoutOpeningTheMenu()
        {
            using var stop = new CancellationTokenSource();
            var running = _flow.StartAsync(stop.Token);

            stop.Cancel(); // Play stopped, or the app quit, during the intro.

            Assert.AreEqual(UniTaskStatus.Canceled, running.Status, "The cancellation is not swallowed.");
            CollectionAssert.IsEmpty(_scenes.Loads);
        }

        private sealed class FakeVideo : IIntroVideo
        {
            public readonly UniTaskCompletionSource<bool> Prepared = new UniTaskCompletionSource<bool>();
            public readonly UniTaskCompletionSource Finished = new UniTaskCompletionSource();

            public bool HasAudio { get; set; }
            public bool Started { get; private set; }

            public UniTask<bool> Prepare(CancellationToken cancellation) => Prepared.Task.AttachExternalCancellation(cancellation);

            public UniTask Play(CancellationToken cancellation)
            {
                Started = true;
                return Finished.Task.AttachExternalCancellation(cancellation);
            }
        }

        private sealed class FakeBoot : IAppBoot
        {
            public readonly UniTaskCompletionSource Ready = new UniTaskCompletionSource();

            public bool IsReady => Ready.Task.Status == UniTaskStatus.Succeeded;

            public UniTask WaitReady(CancellationToken cancellation) => Ready.Task.AttachExternalCancellation(cancellation);
        }

        private sealed class FakeSceneLoader : ISceneLoader
        {
            public readonly List<string> Loads = new List<string>();

            public string Current => string.Empty;
            public bool IsLoading => false;

            public UniTask Load(string scene) => Record(scene);

            public UniTask Load<TState>(string scene) where TState : IGameState => Record($"{typeof(TState).Name} {scene}");

            public UniTask LoadAdditive(string scene) => Record(scene);

            public UniTask UnloadAdditive(string scene) => Record(scene);

            private UniTask Record(string load)
            {
                Loads.Add(load);
                return UniTask.CompletedTask;
            }
        }
    }
}
