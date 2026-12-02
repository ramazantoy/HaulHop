using System;
using System.Collections.Generic;
using AF.Input;
using UnityEngine.UIElements;

namespace HaulHop.UI
{
    /// <summary>
    /// The open screens and dialogs, newest on top. Only the top one takes input. Pushing remembers where the focus was and
    /// hides (<see cref="UiPanelKind.Screen"/>) or disables (<see cref="UiPanelKind.Modal"/>) the panel below; popping brings
    /// that panel back with the focus where it was. While anything is open the stack holds the UI input mode.
    /// </summary>
    internal sealed class UiStack : IDisposable
    {
        private readonly List<Entry> _entries = new List<Entry>();
        private readonly Func<Focusable> _currentFocus;
        private readonly IInputModeService _input;
        private readonly InputMode _mode;
        private IDisposable _inputHandle;

        /// <param name="currentFocus">What is focused now (the document panel's focus controller).</param>
        /// <param name="mode">The input mode held while a panel is open.</param>
        public UiStack(Func<Focusable> currentFocus, IInputModeService input, InputMode mode)
        {
            _currentFocus = currentFocus;
            _input = input;
            _mode = mode;
        }

        /// <summary>Raised after a push or a pop, once the new top is shown.</summary>
        public event Action Changed;

        public int Count => _entries.Count;

        public IUiPanel Top => _entries.Count > 0 ? _entries[_entries.Count - 1].Panel : null;

        public void Push(IUiPanel panel)
        {
            if (panel == null)
                throw new ArgumentNullException(nameof(panel));
            if (_entries.Exists(entry => entry.Panel == panel))
                throw new InvalidOperationException("The panel is already open.");

            if (_entries.Count == 0)
                _inputHandle = _input.Request(_mode);
            else
            {
                var below = _entries[_entries.Count - 1];
                below.Remembered = _currentFocus();
                if (panel.Kind == UiPanelKind.Modal)
                    below.Panel.SetInteractable(false);
                else
                    below.Panel.Hide();
            }

            _entries.Add(new Entry(panel));
            panel.Show(null);
            Changed?.Invoke();
        }

        /// <summary>Closes the top panel; false when none is open.</summary>
        public bool Pop()
        {
            if (_entries.Count == 0)
                return false;

            var top = _entries[_entries.Count - 1];
            _entries.RemoveAt(_entries.Count - 1);
            top.Panel.Hide();

            if (_entries.Count > 0)
            {
                var below = _entries[_entries.Count - 1];
                if (top.Panel.Kind == UiPanelKind.Modal)
                    below.Panel.SetInteractable(true);
                below.Panel.Show(FocusRules.Restore(below.Remembered, below.Panel.Root, below.Panel.DefaultFocus));
            }
            else
                ReleaseInput();

            top.Panel.OnClosed();
            Changed?.Invoke();
            return true;
        }

        /// <summary>
        /// Back (Escape, the gamepad's east button): the top panel decides. The panel at the bottom is never popped by it; Back on
        /// the main menu means "ask to quit", which that panel does itself.
        /// </summary>
        public void Back()
        {
            if (_entries.Count == 0)
                return;
            if (Top.Back() == UiBack.Pop && _entries.Count > 1)
                Pop();
        }

        public void Dispose()
        {
            _entries.Clear();
            ReleaseInput();
        }

        private void ReleaseInput()
        {
            _inputHandle?.Dispose();
            _inputHandle = null;
        }

        private sealed class Entry
        {
            public Entry(IUiPanel panel) => Panel = panel;

            public IUiPanel Panel { get; }

            /// <summary>The focus when a panel was pushed over this one.</summary>
            public Focusable Remembered { get; set; }
        }
    }
}
