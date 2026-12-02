using HaulHop.UI;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace HaulHop.Tests.UI
{
    public sealed class PromptFamilyRuleTests : InputTestFixture
    {
        [Test]
        public void ADualSense_IsPlayStation5() =>
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice<DualSenseGamepadHID>()), Is.EqualTo(PromptFamily.PlayStation5));

        [Test]
        public void ADualShock4_IsPlayStation4() =>
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice<DualShock4GamepadHID>()), Is.EqualTo(PromptFamily.PlayStation4));

        [Test]
        public void AnXInputPad_IsXbox() =>
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice("XInputControllerWindows")), Is.EqualTo(PromptFamily.Xbox));

        [Test]
        public void AnyOtherGamepad_IsXbox() =>
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice<Gamepad>()), Is.EqualTo(PromptFamily.Xbox));

        [Test]
        public void TheKeyboardAndTheMouse_AreTheKeyboardFamily()
        {
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice<Keyboard>()), Is.EqualTo(PromptFamily.Keyboard));
            Assert.That(PromptFamilyRule.From(InputSystem.AddDevice<Mouse>()), Is.EqualTo(PromptFamily.Keyboard));
        }

        [Test]
        public void NoDevice_IsTheKeyboardFamily() =>
            Assert.That(PromptFamilyRule.From(null), Is.EqualTo(PromptFamily.Keyboard));
    }
}
