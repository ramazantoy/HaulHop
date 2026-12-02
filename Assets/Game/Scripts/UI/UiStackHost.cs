using System;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace HaulHop.UI
{
    /// <summary>
    /// Connects a UI Toolkit document to its <see cref="UiStack"/>: Back (Escape, the gamepad's east button) goes to the stack,
    /// and a navigation key that finds nothing focused, or the focus on a hidden screen, first moves the focus to the open panel.
    /// </summary>
    internal sealed class UiStackHost : IStartable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly UiStack _stack;
        private VisualElement _root;
        private VisualElement _tree;

        public UiStackHost(UIDocument document, UiStack stack)
        {
            _document = document;
            _stack = stack;
        }

        public void Start()
        {
            _root = _document.rootVisualElement;
            // The panel's own root: with nothing focused the events start there, above the document.
            _tree = _root.panel.visualTree;
            _tree.RegisterCallback<NavigationMoveEvent>(OnMove, TrickleDown.TrickleDown);
            _tree.RegisterCallback<NavigationCancelEvent>(OnCancel);
        }

        public void Dispose()
        {
            if (_tree == null)
                return;
            _tree.UnregisterCallback<NavigationMoveEvent>(OnMove, TrickleDown.TrickleDown);
            _tree.UnregisterCallback<NavigationCancelEvent>(OnCancel);
        }

        private void OnMove(NavigationMoveEvent move)
        {
            var top = _stack.Top;
            if (top == null || !FocusRules.NeedsTakeover(_tree.panel?.focusController.focusedElement, top.Root, _root))
                return;

            // The key only brings the focus to the panel; the next one moves it.
            top.DefaultFocus?.Focus();
            move.StopPropagation();
            move.PreventDefault();
        }

        private void OnCancel(NavigationCancelEvent cancel)
        {
            // A popup (a dropdown's list) sits outside the document: Back closes it, not the screen under it.
            if (cancel.target is VisualElement target && target != _tree && !FocusRules.IsInside(_root, target))
                return;
            _stack.Back();
        }
    }
}
