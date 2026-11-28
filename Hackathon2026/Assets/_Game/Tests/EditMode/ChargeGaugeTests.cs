using System;
using GameChangers.Tasks.Challenges;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class ChargeGaugeTests
    {
        [TestCase(0f, 0)]
        [TestCase(1.25f, 1)]
        [TestCase(2.5f, 2)]
        [TestCase(20f, 2)]
        public void ReleaseReturnsZoneAndClearsCharge(float hold, int expected)
        {
            var gauge = new ChargeGauge(2.5f, 3);
            gauge.StartCharge();
            gauge.Tick(hold);
            Assert.That(gauge.Value, Is.EqualTo(Math.Min(1f, hold / 2.5f)));
            Assert.That(gauge.Release(), Is.EqualTo(expected));
            gauge.Tick(1f);
            Assert.That(gauge.Value, Is.Zero);
            Assert.That(gauge.IsCharging, Is.False);
            Assert.That(gauge.Release(), Is.Null);
        }

        [Test]
        public void AbortClearsChargeAndIgnoresIdleTicks()
        {
            var gauge = new ChargeGauge(2.5f, 3);
            Assert.That(gauge.Release(), Is.Null);
            gauge.StartCharge();
            gauge.Tick(1f);
            gauge.Abort();
            gauge.Tick(1f);
            Assert.That(gauge.IsCharging, Is.False);
            Assert.That(gauge.Value, Is.Zero);
            Assert.That(gauge.Release(), Is.Null);
            gauge.StartCharge();
            gauge.Tick(-1f);
            Assert.That(gauge.Release(), Is.EqualTo(0));
        }

        [TestCase(2)]
        [TestCase(3)]
        [TestCase(6)]
        public void EveryEqualZoneBeginsAtItsBoundary(int zoneCount)
        {
            for (int boundary = 1; boundary < zoneCount; boundary++)
            {
                var gauge = new ChargeGauge(zoneCount, zoneCount);
                gauge.StartCharge();
                gauge.Tick(boundary - 0.125f);
                Assert.That(gauge.ZoneIndex, Is.EqualTo(boundary - 1));
                gauge.Tick(0.125f);
                Assert.That(gauge.ZoneIndex, Is.EqualTo(boundary));
            }
        }

        [TestCase(0f, 3)]
        [TestCase(-1f, 3)]
        [TestCase(float.NaN, 3)]
        [TestCase(float.PositiveInfinity, 3)]
        [TestCase(2.5f, 1)]
        [TestCase(2.5f, 7)]
        public void RejectsInvalidSettings(float seconds, int zones) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChargeGauge(seconds, zones));
    }
}
