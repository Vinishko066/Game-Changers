using System;
using GameChangers.Demo;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class HoldTimerTests
    {
        [Test]
        public void HoldingForTheFullTimeCompletesExactlyOnce()
        {
            var timer = new HoldTimer(2f);

            Assert.That(timer.Tick(true, 1f), Is.False);
            Assert.That(timer.Progress, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(timer.Tick(true, 1f), Is.True);
            Assert.That(timer.IsComplete, Is.True);
            Assert.That(timer.Progress, Is.EqualTo(1f));
            Assert.That(timer.Tick(true, 1f), Is.False);
        }

        [Test]
        public void ReleasingStartsOver()
        {
            var timer = new HoldTimer(2f);

            timer.Tick(true, 1.9f);
            timer.Tick(false, 0.1f);

            Assert.That(timer.Held, Is.Zero);
            Assert.That(timer.Tick(true, 1.9f), Is.False);
            Assert.That(timer.IsComplete, Is.False);
        }

        [Test]
        public void ZeroOrNegativeDeltaAddsNothing()
        {
            var timer = new HoldTimer(1f);

            timer.Tick(true, 0f);
            timer.Tick(true, -1f);

            Assert.That(timer.Held, Is.Zero);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void RejectsInvalidHoldTime(float seconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HoldTimer(seconds));
        }
    }
}
