using AF.Core;
using AF.Input;

namespace HaulHop
{
    /// <summary>
    /// The game's input modes: which action maps of Controls.inputactions are enabled together. Add a mode here and request it
    /// from IInputModeService; give every game state the game adds a mode in CreateOptions.
    /// </summary>
    public static class InputModes
    {
        /// <summary>The menus: the UI map, the cursor free (hidden while the gamepad is in use).</summary>
        public static readonly InputMode Menu = new InputMode("menu", CursorState.Free, "UI");

        /// <summary>The game is paused: the pause menu uses the UI map like the menus do.</summary>
        public static readonly InputMode Paused = new InputMode("paused", CursorState.Free, "UI");

        /// <summary>Driving. No UI map: the stick and A must not move a focus nobody sees. A HUD that takes input adds "UI" here.</summary>
        public static readonly InputMode Gameplay = new InputMode("gameplay", CursorState.Free, "Gameplay");

        /// <summary>Flying the free camera through the course: the Gameplay map, the cursor locked so the mouse can look around.</summary>
        public static readonly InputMode Fly = new InputMode("fly", CursorState.Locked, "Gameplay");

        /// <summary>Driving with the chase camera: the Gameplay map, the cursor locked so the mouse can look around the vehicle.</summary>
        public static readonly InputMode Drive = new InputMode("drive", CursorState.Locked, "Gameplay");

        public static InputOptions CreateOptions() =>
            new InputOptions { Paused = Paused }
                .ForState<MenuState>(Menu)
                .ForState<PlayingState>(Gameplay)
                .ForState<PausedState>(Paused);
    }
}
