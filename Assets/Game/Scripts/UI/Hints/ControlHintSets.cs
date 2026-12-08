using System.Collections.Generic;
using HaulHop.Menu;
using HaulHop.Network;

namespace HaulHop.UI
{
    /// <summary>One line of the control hints: the input action and what it does.</summary>
    internal readonly struct ControlHint
    {
        public ControlHint(string actionPath, string labelKey)
        {
            ActionPath = actionPath;
            LabelKey = labelKey;
        }

        /// <summary>"Map/Action" in Controls.inputactions.</summary>
        public string ActionPath { get; }

        /// <summary>Entry of the UI string table.</summary>
        public string LabelKey { get; }
    }

    /// <summary>Which controls the player is shown, by the vehicle they sit in: only what that vehicle can do.</summary>
    internal static class ControlHintSets
    {
        private static readonly ControlHint[] _none = new ControlHint[0];

        private static readonly ControlHint[] _truck =
        {
            new ControlHint("Gameplay/Throttle", UiText.HINT_THROTTLE),
            new ControlHint("Gameplay/Steer", UiText.HINT_STEER),
            new ControlHint("Gameplay/Handbrake", UiText.HINT_HANDBRAKE),
            new ControlHint("Gameplay/CraneYaw", UiText.HINT_CRANE_YAW),
            new ControlHint("Gameplay/CraneBoom", UiText.HINT_CRANE_BOOM),
            new ControlHint("Gameplay/CraneWinch", UiText.HINT_CRANE_WINCH),
            new ControlHint("Gameplay/Magnet", UiText.HINT_MAGNET),
            new ControlHint("Gameplay/ResetVehicle", UiText.HINT_RESET),
        };

        private static readonly ControlHint[] _buggy =
        {
            new ControlHint("Gameplay/Throttle", UiText.HINT_THROTTLE),
            new ControlHint("Gameplay/Steer", UiText.HINT_STEER),
            new ControlHint("Gameplay/Handbrake", UiText.HINT_HANDBRAKE),
            new ControlHint("Gameplay/Jump", UiText.HINT_JUMP),
            new ControlHint("Gameplay/Nitro", UiText.HINT_NITRO),
            new ControlHint("Gameplay/ResetVehicle", UiText.HINT_RESET),
        };

        public static IReadOnlyList<ControlHint> For(Seat seat) => seat == Seat.Truck ? _truck : seat == Seat.Buggy ? _buggy : _none;
    }
}
