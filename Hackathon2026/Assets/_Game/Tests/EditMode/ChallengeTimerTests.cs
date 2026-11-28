using System;
using GameChangers.Tasks.Challenges;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class ChallengeTimerTests
    {
        [Test]
        public void TimerPausesExpiresAndRestarts()
        {
            var timer = new ChallengeTimer(8);
            timer.Start();
            timer.Tick(2.5f);
            timer.Pause();
            timer.Tick(20f);
            Assert.That(timer.IsRunning, Is.False);
            Assert.That(timer.Remaining, Is.EqualTo(5.5f));
            timer.Resume();
            timer.Tick(6f);
            Assert.That(timer.IsExpired, Is.True);
            Assert.That(timer.Remaining, Is.Zero);
            timer.Restart();
            Assert.That(timer.IsExpired, Is.False);
            Assert.That(timer.Remaining, Is.EqualTo(8f));
        }

        [Test]
        public void ZeroLimitDoesNotExpireAndInvalidLimitThrows()
        {
            var timer = new ChallengeTimer(0);
            timer.Start();
            timer.Tick(100f);
            Assert.That(timer.IsRunning, Is.False);
            Assert.That(timer.IsExpired, Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChallengeTimer(-1));
        }
    }
}
