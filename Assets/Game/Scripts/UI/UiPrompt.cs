namespace HaulHop.UI
{
    /// <summary>One entry of the prompt bar: the input action (or two that belong together) and what it does on the open panel.</summary>
    internal readonly struct UiPrompt
    {
        /// <param name="actionPath">"Map/Action" in Controls.inputactions (<see cref="UiActions"/>).</param>
        /// <param name="labelKey">Entry of the UI string table.</param>
        /// <param name="secondActionPath">A paired action shown next to the first (previous and next tab); null for none.</param>
        /// <param name="onKeyboard">Shown to a keyboard and mouse player too. Select and Back are obvious there, so they are not;
        /// a shortcut the keyboard player would not guess (Q and E for the tabs) is.</param>
        public UiPrompt(string actionPath, string labelKey, string secondActionPath = null, bool onKeyboard = false)
        {
            ActionPath = actionPath;
            LabelKey = labelKey;
            SecondActionPath = secondActionPath;
            OnKeyboard = onKeyboard;
        }

        public string ActionPath { get; }

        public string LabelKey { get; }

        public string SecondActionPath { get; }

        public bool OnKeyboard { get; }
    }

    /// <summary>The input actions the menus use, as "Map/Action" paths in Controls.inputactions, and the prompt labels.</summary>
    internal static class UiActions
    {
        public const string SUBMIT = "UI/Submit";
        public const string CANCEL = "UI/Cancel";
        public const string TAB_PREVIOUS = "UI/TabPrevious";
        public const string TAB_NEXT = "UI/TabNext";
        public const string DEFAULTS = "UI/Defaults";
        public const string RESUME = "UI/Resume";

        public const string PROMPT_SELECT = "prompt.select";
        public const string PROMPT_BACK = "prompt.back";
        public const string PROMPT_RESUME = "prompt.resume";
        public const string PROMPT_TAB = "prompt.tab";
        public const string PROMPT_DEFAULTS = "prompt.defaults";
    }
}
