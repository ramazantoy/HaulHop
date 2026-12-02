using HaulHop.Steam;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace HaulHop.Tests.Steam
{
    public sealed class RawPadRuleTests : InputTestFixture
    {
        [Test]
        public void WithSteamInputManagingAPadAndItsVirtualTwinThere_TheRawPadIsSilenced()
        {
            var pads = new Gamepad[] { InputSystem.AddDevice<DualSenseGamepadHID>(), (Gamepad)InputSystem.AddDevice("XInputControllerWindows") };

            Assert.That(RawPadRule.ShouldSuppress(true, pads), Is.True);
        }

        [Test]
        public void WithoutSteamInput_NothingIsSilenced()
        {
            var pads = new Gamepad[] { InputSystem.AddDevice<DualSenseGamepadHID>(), (Gamepad)InputSystem.AddDevice("XInputControllerWindows") };

            Assert.That(RawPadRule.ShouldSuppress(false, pads), Is.False);
        }

        [Test]
        public void WithoutTheVirtualTwin_TheRawPadStaysTheOnlyWayToPlay()
        {
            var pads = new Gamepad[] { InputSystem.AddDevice<DualSenseGamepadHID>() };

            Assert.That(RawPadRule.ShouldSuppress(true, pads), Is.False);
        }

        [Test]
        public void ADisabledVirtualPadDoesNotCount()
        {
            var virtualPad = (Gamepad)InputSystem.AddDevice("XInputControllerWindows");
            InputSystem.DisableDevice(virtualPad);

            Assert.That(RawPadRule.ShouldSuppress(true, new[] { virtualPad }), Is.False);
        }

        [Test]
        public void EveryDualShockFamilyDeviceIsRaw_AnXInputPadIsNot()
        {
            Assert.That(RawPadRule.IsRawPlayStationPad(InputSystem.AddDevice<DualSenseGamepadHID>()), Is.True);
            Assert.That(RawPadRule.IsRawPlayStationPad(InputSystem.AddDevice<DualShock4GamepadHID>()), Is.True);
            Assert.That(RawPadRule.IsRawPlayStationPad((Gamepad)InputSystem.AddDevice("XInputControllerWindows")), Is.False);
            Assert.That(RawPadRule.IsRawPlayStationPad(InputSystem.AddDevice<Gamepad>()), Is.False);
        }
    }
}
