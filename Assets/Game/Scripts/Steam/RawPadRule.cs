using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

namespace HaulHop.Steam
{
    /// <summary>
    /// With Steam Input managing a pad, one physical PlayStation pad reaches Unity twice: as Steam's virtual XInput pad and as the raw
    /// DualShock/DualSense HID device (Steam tries to hide the raw one, but the Input System reads HID directly). Every press then
    /// arrives twice, and the pad in use flips between the two, which also flips the Xbox and PlayStation hints and, through the
    /// control scheme, the cursor. The raw twin is the one to silence: the player's Steam Input remapping flows through the virtual pad.
    /// </summary>
    internal static class RawPadRule
    {
        /// <summary>The raw PlayStation pads to disable: only while Steam manages a pad and its virtual XInput pad is there to use instead.</summary>
        public static bool ShouldSuppress(bool steamManagesAPad, IEnumerable<Gamepad> pads)
        {
            if (!steamManagesAPad)
                return false;
            foreach (var pad in pads)
            {
                if (pad is XInputController && pad.enabled)
                    return true;
            }

            return false;
        }

        /// <summary>Every DualShock family device, a DualSense included.</summary>
        public static bool IsRawPlayStationPad(Gamepad pad) => pad is DualShockGamepad;
    }
}
