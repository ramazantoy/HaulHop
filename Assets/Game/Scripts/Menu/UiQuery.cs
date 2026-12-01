using System;
using UnityEngine.UIElements;

namespace HaulHop.Menu
{
    internal static class UiQuery
    {
        /// <summary>The named element, or an exception naming what is missing (a renamed element would otherwise be a null later).</summary>
        public static T Require<T>(this VisualElement root, string name) where T : VisualElement =>
            root.Q<T>(name) ?? throw new InvalidOperationException($"The UI has no {typeof(T).Name} named '{name}'.");
    }
}
