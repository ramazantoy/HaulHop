using System;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.Menu
{
    /// <summary>The credits screen: the text of Assets/Game/Credits.txt (licenses and attributions), not translated.</summary>
    internal sealed class CreditsPresenter : IMenuPanel, IStartable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly TextAsset _credits;
        private ScreenView _screen;
        private Button _back;

        public CreditsPresenter(UIDocument document, TextAsset credits)
        {
            _document = document;
            _credits = credits;
        }

        public event Action Closed;

        public bool IsOpen => _screen?.IsOpen ?? false;

        public void Start()
        {
            var root = _document.rootVisualElement;
            _screen = new ScreenView(root.Require<VisualElement>(MenuElements.CREDITS_SCREEN));
            root.Require<Label>(MenuElements.CREDITS_TEXT).text = _credits.text;
            _back = root.Require<Button>(MenuElements.CREDITS_BACK_BUTTON);
            _back.clicked += Close;
        }

        public void Open() => _screen.Show(_back);

        public void Close()
        {
            if (!IsOpen)
                return;
            _screen.Hide();
            Closed?.Invoke();
        }

        public void Dispose()
        {
            if (_back != null)
                _back.clicked -= Close;
        }
    }
}
