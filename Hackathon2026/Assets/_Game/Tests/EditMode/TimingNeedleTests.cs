using System;
using GameChangers.Tasks.Challenges;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class TimingNeedleTests
    {
        [Test]
        public void BouncesAtBothEdges()
        {
            var needle = new TimingNeedle(1f, 0.25f, 0.25f);
            needle.Tick(1f);
            Assert.That(needle.Position, Is.EqualTo(1f));
            needle.Tick(0.25f);
            Assert.That(needle.Position, Is.EqualTo(0.75f));
            needle.Tick(0.75f);
            Assert.That(needle.Position, Is.Zero);
            needle.Tick(0.25f);
            Assert.That(needle.Position, Is.EqualTo(0.25f));
        }

        [Test]
        public void SpeedScalesMovementAndLargeDeltasWrap()
        {
            var needle = new TimingNeedle(2f, 0.25f, 0.25f);
            needle.Tick(10.625f);
            Assert.That(needle.Position, Is.EqualTo(0.75f));
            needle.Tick(0f);
            needle.Tick(-1f);
            Assert.That(needle.Position, Is.EqualTo(0.75f));
            needle.Reset();
            Assert.That(needle.Position, Is.Zero);
            needle.Tick(0.125f);
            Assert.That(needle.Position, Is.EqualTo(0.25f));
        }

        [TestCase(0.249f, false)]
        [TestCase(0.25f, true)]
        [TestCase(0.5f, true)]
        [TestCase(0.501f, false)]
        public void ZoneEdgesAreInclusive(float position, bool inside)
        {
            var needle = new TimingNeedle(1f, 0.25f, 0.25f);
            Assert.That(needle.IsInZone(position), Is.EqualTo(inside));
        }

        [TestCase(0f, 0.25f, 0.25f)]
        [TestCase(-1f, 0.25f, 0.25f)]
        [TestCase(1f, 0.25f, 0f)]
        [TestCase(1f, 0f, 0.91f)]
        [TestCase(1f, -0.01f, 0.25f)]
        [TestCase(1f, 0.8f, 0.25f)]
        public void RejectsInvalidSettings(float speed, float start, float width) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new TimingNeedle(speed, start, width));

        [TestCase(0.25f)]
        [TestCase(0.8f)]
        public void RandomZoneStaysInsideTheMargins(float width)
        {
            var random = new Random(42);
            for (int i = 0; i < 1000; i++)
            {
                float start = TimingNeedle.RandomZoneStart(width, random);
                Assert.That(start, Is.GreaterThanOrEqualTo(0.1f));
                Assert.That(start + width, Is.LessThanOrEqualTo(0.900001f));
            }
        }

        [Test]
        public void RejectsRandomZoneThatCannotFitOrMissingRandom()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TimingNeedle.RandomZoneStart(0.81f, new Random()));
            Assert.Throws<ArgumentNullException>(() => TimingNeedle.RandomZoneStart(0.25f, null));
        }
    }
}
