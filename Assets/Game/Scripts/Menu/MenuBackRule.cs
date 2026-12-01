namespace HaulHop.Menu
{
    internal enum MenuBack
    {
        CloseQuitPrompt,
        ClosePanel,
        OpenQuitPrompt,
    }

    /// <summary>What Back (Esc, the gamepad's east button) does in the main menu: close what is on top, else ask to quit.</summary>
    internal static class MenuBackRule
    {
        public static MenuBack Decide(bool quitPromptOpen, bool panelOpen)
        {
            if (quitPromptOpen)
                return MenuBack.CloseQuitPrompt;
            return panelOpen ? MenuBack.ClosePanel : MenuBack.OpenQuitPrompt;
        }
    }
}
