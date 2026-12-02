using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace HaulHop.UI
{
    /// <summary>Which set of button pictures a device is shown with.</summary>
    public enum PromptFamily
    {
        Keyboard,
        Xbox,
        PlayStation4,
        PlayStation5,
    }

    /// <summary>Picks the picture set for the device the player is using.</summary>
    internal static class PromptFamilyRule
    {
        /// <summary>
        /// A DualSense is PlayStation 5, any other DualShock PlayStation 4, any other gamepad (XInput, Switch Pro, generic) Xbox,
        /// and everything else, or no device, the keyboard and mouse.
        /// </summary>
        public static PromptFamily From(InputDevice device)
        {
            // A DualSense is a DualShockGamepad too: it goes first.
            switch (device)
            {
                case DualSenseGamepadHID _:
                    return PromptFamily.PlayStation5;
                case DualShockGamepad _:
                    return PromptFamily.PlayStation4;
                case Gamepad _:
                    return PromptFamily.Xbox;
                default:
                    return PromptFamily.Keyboard;
            }
        }
    }
}
