using System;
using GameChangers.Audio;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class CueLimiterTests
    {
        [Test]
        public void SameKeyCanPlayAgainAtIntervalBoundary()
        {
            var limiter = new CueLimiter(0.25, 8, 1);
            Assert.That(limiter.TryPlay(1, 10), Is.True);
            Assert.That(limiter.TryPlay(1, 10.24), Is.False);
            Assert.That(limiter.TryPlay(1, 10.25), Is.True);
        }

        [Test]
        public void DifferentKeysAreIndependent()
        {
            var limiter = new CueLimiter(0.25, 8, 1);
            Assert.That(limiter.TryPlay(1, 10), Is.True);
            Assert.That(limiter.TryPlay(2, 10), Is.True);
        }

        [Test]
        public void VoiceCapUsesASlidingWindow()
        {
            var limiter = new CueLimiter(0.25, 2, 1);
            Assert.That(limiter.TryPlay(1, 0), Is.True);
            Assert.That(limiter.TryPlay(2, 0.9), Is.True);
            Assert.That(limiter.TryPlay(3, 0.99), Is.False);
            Assert.That(limiter.TryPlay(3, 1), Is.True);
            Assert.That(limiter.TryPlay(4, 1.1), Is.False);
        }

        [Test]
        public void BackwardsTimeDoesNotChangeTheLimiter()
        {
            var limiter = new CueLimiter(0.25, 1, 1);
            Assert.That(limiter.TryPlay(1, 10), Is.True);
            Assert.That(limiter.TryPlay(2, 9), Is.False);
            Assert.That(limiter.TryPlay(2, 10.5), Is.False);
            Assert.That(limiter.TryPlay(2, 11), Is.True);
        }

        [Test]
        public void ConstructorRejectsInvalidSettings()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueLimiter(0, 8, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueLimiter(0.25, 0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueLimiter(0.25, 8, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueLimiter(double.NaN, 8, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueLimiter(0.25, 8, double.PositiveInfinity));
        }
    }
}
