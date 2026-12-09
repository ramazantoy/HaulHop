using NUnit.Framework;

namespace AF.Audio.Tests
{
    public class EmitterBudgetTests
    {
        private const float Never = float.PositiveInfinity;

        [Test]
        public void PicksTheLowestKeys_LowestFirst()
        {
            var picked = new int[2];

            var count = EmitterBudget.Pick(new[] { 9f, 2f, 7f, 1f }, 4, 2, picked);

            Assert.AreEqual(2, count);
            CollectionAssert.AreEqual(new[] { 3, 1 }, picked);
        }

        [Test]
        public void NeverPicksAnUnwantedOne_EvenWithVoicesLeft()
        {
            var picked = new int[4];

            var count = EmitterBudget.Pick(new[] { Never, 4f, Never, 6f }, 4, 4, picked);

            Assert.AreEqual(2, count);
            Assert.AreEqual(1, picked[0]);
            Assert.AreEqual(3, picked[1]);
        }

        [Test]
        public void EqualKeys_GoInIndexOrder()
        {
            var picked = new int[2];

            var count = EmitterBudget.Pick(new[] { 5f, 5f, 5f }, 3, 2, picked);

            Assert.AreEqual(2, count);
            CollectionAssert.AreEqual(new[] { 0, 1 }, picked);
        }

        [Test]
        public void OnlyTheFirstCountKeysCount_AndNoVoicesPicksNothing()
        {
            var picked = new int[3];

            Assert.AreEqual(2, EmitterBudget.Pick(new[] { 8f, 1f, 0f }, 2, 3, picked), "The third key, the lowest, is beyond count.");
            Assert.AreEqual(1, picked[0]);
            Assert.AreEqual(0, picked[1]);
            Assert.AreEqual(0, EmitterBudget.Pick(new[] { 8f }, 1, 0, new int[0]));
        }
    }
}
