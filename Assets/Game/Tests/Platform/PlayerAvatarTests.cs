using System;
using HaulHop.Platform;
using NUnit.Framework;

namespace HaulHop.Tests.Platform
{
    public sealed class PlayerAvatarTests
    {
        [Test]
        public void BottomUpReversesRowsAndKeepsPixelsIntact()
        {
            // 2x3 image, one distinct byte per channel so a mixed-up channel order shows too.
            var rgba = new byte[]
            {
                1, 2, 3, 4, /**/ 5, 6, 7, 8,
                9, 10, 11, 12, /**/ 13, 14, 15, 16,
                17, 18, 19, 20, /**/ 21, 22, 23, 24,
            };
            var flipped = new PlayerAvatar(2, 3, rgba).ToBottomUp();

            Assert.That(flipped, Is.EqualTo(new byte[]
            {
                17, 18, 19, 20, 21, 22, 23, 24,
                9, 10, 11, 12, 13, 14, 15, 16,
                1, 2, 3, 4, 5, 6, 7, 8,
            }));
        }

        [Test]
        public void ToBottomUpDoesNotTouchTheSource()
        {
            var rgba = new byte[] { 1, 1, 1, 1, 2, 2, 2, 2 };
            var avatar = new PlayerAvatar(1, 2, rgba);
            avatar.ToBottomUp();
            Assert.That(rgba, Is.EqualTo(new byte[] { 1, 1, 1, 1, 2, 2, 2, 2 }));
        }

        [Test]
        public void PixelDataOfTheWrongSizeIsRejected() =>
            Assert.Throws<ArgumentException>(() => new PlayerAvatar(2, 2, new byte[15]));

        [Test]
        public void EmptySizeIsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerAvatar(0, 2, new byte[0]));
    }
}
