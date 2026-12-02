using System.Collections.Generic;
using UnityEngine.UIElements;

namespace HaulHop.UI
{
    /// <summary>How a panel sits on the one below it in the <see cref="UiStack"/>.</summary>
    internal enum UiPanelKind
    {
        /// <summary>Replaces the panel below: that one is hidden while this one is open (settings, credits, a lobby).</summary>
        Screen,

        /// <summary>Opens over the panel below, which stays visible but takes no input (a confirmation, a pause menu).</summary>
        Modal,
    }

    /// <summary>What a panel does when Back is pressed on it.</summary>
    internal enum UiBack
    {
        /// <summary>The panel is done: the stack closes it.</summary>
        Pop,

        /// <summary>The panel dealt with it itself (it pushed something, or Back means nothing here); the stack does nothing.</summary>
        Handled,
    }

    /// <summary>One screen or dialog the <see cref="UiStack"/> opens and closes. The panel shows and hides itself; the stack decides when.</summary>
    internal interface IUiPanel
    {
        /// <summary>The element that holds the panel; focus inside it belongs to the panel.</summary>
        VisualElement Root { get; }

        UiPanelKind Kind { get; }

        /// <summary>Where the focus starts when the panel opens, and where it returns when what it remembered is gone.</summary>
        Focusable DefaultFocus { get; }

        /// <summary>What the panel's buttons do, for the prompt bar.</summary>
        IReadOnlyList<UiPrompt> Prompts { get; }

        /// <param name="focus">Focused once the panel is visible; null for <see cref="DefaultFocus"/>.</param>
        void Show(Focusable focus);

        void Hide();

        /// <summary>False while a <see cref="UiPanelKind.Modal"/> panel is open on top of this one.</summary>
        void SetInteractable(bool interactable);

        UiBack Back();

        /// <summary>Called after the panel was removed from the stack and hidden.</summary>
        void OnClosed();
    }
}
