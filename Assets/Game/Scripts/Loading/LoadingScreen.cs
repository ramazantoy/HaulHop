using System;
using System.Threading;
using AF.Core;
using Cysharp.Threading.Tasks;
using HaulHop.Menu;
using UnityEngine;
using UnityEngine.UIElements;

namespace HaulHop.Loading
{
    /// <summary>
    /// The curtain the scene loader draws while it replaces scenes. It sits under the root scope prefab with its own UI
    /// document above the others. It fades through USS classes ("loading--hidden", "loading--gone"), on the panel's own
    /// time, so a paused game does not stall it.
    /// </summary>
    public sealed class LoadingScreen : MonoBehaviour, ILoadingScreen, ILoadingCurtain
    {
        private const string ROOT_CLASS = "loading-root";
        private const string HIDDEN = "loading--hidden";
        private const string GONE = "loading--gone";

        /// <summary>The fade's length in Loading.uss (.loading transition-duration).</summary>
        private const float FadeSeconds = 0.25f;

        [SerializeField, Required] private UIDocument _document;

        private VisualElement _screen;
        private ProgressBar _progress;
        private Label _stage;
        private int _holds;
        private bool _hideDeferred;

        // Counts Show and Hide calls: a wait that a newer call overtook must not touch the screen again.
        private int _version;

        public async UniTask Show(CancellationToken cancellation)
        {
            Bind();
            var version = ++_version;
            _hideDeferred = false;
            _stage.text = string.Empty;
            _screen.RemoveFromClassList(GONE);
            // A frame later: the transition does not run on an element that was out of the layout in the same frame.
            await UniTask.NextFrame(cancellation);
            if (version != _version)
                return;
            _screen.RemoveFromClassList(HIDDEN);
            await Fade(cancellation);
        }

        public void SetProgress(float progress)
        {
            Bind();
            _progress.value = progress;
        }

        public IDisposable Hold()
        {
            _holds++;
            return new Handle(this);
        }

        public void SetStage(string textKey, float progress)
        {
            Bind();
            _stage.text = UiText.Get(textKey);
            _progress.value = progress;
        }

        public async UniTask Hide(CancellationToken cancellation)
        {
            Bind();
            // Someone is still waiting for something: the curtain stays, and goes when the last hold is let go.
            if (_holds > 0)
            {
                _hideDeferred = true;
                return;
            }

            await Uncover(cancellation);
        }

        private void Release()
        {
            if (--_holds > 0 || !_hideDeferred)
                return;
            _hideDeferred = false;
            Uncover(destroyCancellationToken).Forget();
        }

        private async UniTask Uncover(CancellationToken cancellation)
        {
            var version = ++_version;
            _screen.AddToClassList(HIDDEN);
            await Fade(cancellation);
            if (version == _version)
                _screen.AddToClassList(GONE);
        }

        private static UniTask Fade(CancellationToken cancellation) =>
            UniTask.Delay(TimeSpan.FromSeconds(FadeSeconds), DelayType.UnscaledDeltaTime, cancellationToken: cancellation);

        private void Bind()
        {
            if (_screen != null)
                return;
            var root = _document.rootVisualElement;
            // Out of the layout flow and not clickable itself: only the screen inside it blocks the pointer while shown.
            root.AddToClassList(ROOT_CLASS);
            root.pickingMode = PickingMode.Ignore;
            _screen = root.Q(LoadingElements.SCREEN);
            _progress = root.Q<ProgressBar>(LoadingElements.PROGRESS);
            _stage = root.Q<Label>(LoadingElements.STAGE);
        }

        private void Start() => Bind();

        private sealed class Handle : IDisposable
        {
            private LoadingScreen _owner;

            public Handle(LoadingScreen owner) => _owner = owner;

            public void Dispose()
            {
                var owner = _owner;
                _owner = null;
                if (owner != null)
                    owner.Release();
            }
        }
    }
}
