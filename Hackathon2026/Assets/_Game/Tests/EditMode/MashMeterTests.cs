using System;
using GameChangers.Tasks.Challenges;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class MashMeterTests
    {
        [Test]
        public void PressAddsConfiguredFill()
        {
            var meter = new MashMeter(0.08f, 0.25f);

            meter.Press();

            Assert.That(meter.Value, Is.EqualTo(0.08f));
            Assert.That(meter.IsFull, Is.False);
        }

        [Test]
        public void FullMeterClampsAndIgnoresFurtherPressesAndDecay()
        {
            var meter = new MashMeter(0.6f, 0.25f);

            meter.Press();
            meter.Press();

            Assert.That(meter.Value, Is.EqualTo(1f));
            Assert.That(meter.IsFull, Is.True);

            meter.Tick(10f);
            meter.Press();

            Assert.That(meter.Value, Is.EqualTo(1f));
            Assert.That(meter.IsFull, Is.True);
        }

        [Test]
        public void TickDecaysAndFloorsAtZero()
        {
            var meter = new MashMeter(0.5f, 0.25f);
            meter.Press();

            meter.Tick(1f);
            Assert.That(meter.Value, Is.EqualTo(0.25f));

            meter.Tick(2f);
            Assert.That(meter.Value, Is.Zero);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void NonpositiveDeltaDoesNothing(float deltaSeconds)
        {
            var meter = new MashMeter(0.5f, 0.25f);
            meter.Press();

            meter.Tick(deltaSeconds);

            Assert.That(meter.Value, Is.EqualTo(0.5f));
        }

        [Test]
        public void ResetClearsFullMeterAndAllowsPressesAgain()
        {
            var meter = new MashMeter(0.6f, 0.25f);
            meter.Press();
            meter.Press();

            meter.Reset();

            Assert.That(meter.Value, Is.Zero);
            Assert.That(meter.IsFull, Is.False);

            meter.Press();
            Assert.That(meter.Value, Is.EqualTo(0.6f));
        }

        [TestCase(0f, 0.25f, "fillPerPress")]
        [TestCase(-0.01f, 0.25f, "fillPerPress")]
        [TestCase(1.01f, 0.25f, "fillPerPress")]
        [TestCase(0.08f, -0.01f, "decayPerSecond")]
        public void ConstructorRejectsOutOfRangeSettings(float fillPerPress, float decayPerSecond, string parameter)
        {
            var error = Assert.Throws<ArgumentOutOfRangeException>(() => new MashMeter(fillPerPress, decayPerSecond));
            Assert.That(error.ParamName, Is.EqualTo(parameter));
        }

        [Test]
        public void FivePressesPerSecondFillOnTheThirtySecondPress()
        {
            var meter = new MashMeter(0.08f, 0.25f);
            meter.Press();

            // The first press adds 0.08, then each 0.2-second interval and press net 0.03.
            for (int press = 2; press <= 31; press++)
            {
                meter.Tick(0.2f);
                meter.Press();
            }

            Assert.That(meter.Value, Is.EqualTo(0.98f).Within(0.00001f));
            Assert.That(meter.IsFull, Is.False);

            meter.Tick(0.2f);
            meter.Press();

            Assert.That(meter.IsFull, Is.True);
        }

        [Test]
        public void ThreePressesPerSecondLoseAllProgressBetweenPresses()
        {
            var meter = new MashMeter(0.08f, 0.25f);

            for (int press = 0; press < 30; press++)
            {
                meter.Press();
                Assert.That(meter.Value, Is.EqualTo(0.08f));
                meter.Tick(1f / 3f);
                Assert.That(meter.Value, Is.Zero);
            }
        }
    }
}
