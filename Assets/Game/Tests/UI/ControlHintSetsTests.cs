using System.Linq;
using HaulHop.Menu;
using HaulHop.Network;
using HaulHop.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HaulHop.Tests.UI
{
    public sealed class ControlHintSetsTests
    {
        private static InputActionAsset Actions() => Resources.FindObjectsOfTypeAll<InputActionAsset>().FirstOrDefault(a => a.FindAction("Gameplay/Nitro") != null);

        [Test]
        public void ABuggyShowsJumpAndNitroButNoCrane()
        {
            var paths = ControlHintSets.For(Seat.Buggy).Select(h => h.ActionPath).ToArray();

            Assert.That(paths, Does.Contain("Gameplay/Jump").And.Contain("Gameplay/Nitro"));
            Assert.That(paths, Has.None.StartsWith("Gameplay/Crane"));
        }

        [Test]
        public void ATruckShowsItsCraneButNoJumpOrNitro()
        {
            var paths = ControlHintSets.For(Seat.Truck).Select(h => h.ActionPath).ToArray();

            Assert.That(paths, Does.Contain("Gameplay/CraneYaw").And.Contain("Gameplay/Magnet"));
            Assert.That(paths, Does.Not.Contain("Gameplay/Jump").And.Not.Contain("Gameplay/Nitro"));
        }

        [Test]
        public void NoSeatShowsNothing()
        {
            Assert.That(ControlHintSets.For(Seat.None), Is.Empty);
        }

        [Test]
        public void EveryHintActionExistsAndHasATranslation()
        {
            var actions = Actions();
            Assert.That(actions, Is.Not.Null);
            foreach (var seat in new[] { Seat.Truck, Seat.Buggy })
            {
                foreach (var hint in ControlHintSets.For(seat))
                {
                    Assert.That(actions.FindAction(hint.ActionPath), Is.Not.Null, hint.ActionPath);
                    Assert.That(hint.LabelKey, Does.StartWith("hint."));
                }
            }
        }
    }
}
