using GameChangers.Tasks.Challenges;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class HoldBalanceModelTests
    {
        [TestCase(0.1f)]
        [TestCase(0.36f)]
        [TestCase(0.62f)]
        public void AControllerCompletesAndIdleNeverDoes(float start)
        {
            var balance = Create(start);
            bool held = false;
            float center = (balance.ZoneStart + balance.ZoneEnd) * 0.5f;
            for (int step = 0; step < 300 && !balance.IsComplete; step++)
            {
                if (balance.Position < center - 0.055f) held = true;
                if (balance.Position > center + 0.055f) held = false;
                balance.Tick(1f / 60f, held);
            }
            Assert.That(balance.IsComplete, Is.True);
            Assert.That(balance.ZoneEnd - balance.ZoneStart, Is.EqualTo(0.28f).Within(0.0001f));
            var idle = Create(start);
            idle.Tick(10f, false);
            Assert.That(idle.Position, Is.Zero);
            Assert.That(idle.Progress, Is.Zero);
        }

        [Test]
        public void MeterDrainsAtHalfRateWhenOutside()
        {
            var balance = Create(0.36f);
            balance.Tick(0.68f, true);
            Assert.That(balance.Progress, Is.GreaterThan(0f));
            balance.Tick(0.28f, true);
            float progress = balance.Progress;
            Assert.That(balance.Position, Is.GreaterThan(balance.ZoneEnd));
            Assert.That(progress, Is.GreaterThan(0.02f));
            balance.Tick(0.12f, true);
            Assert.That(balance.Progress, Is.EqualTo(progress - 0.02f).Within(0.00001f));
        }

        private static HoldBalanceModel Create(float start) => new HoldBalanceModel(start, 0.28f, 3f, 7f, 5f, 8f, 0.5f);
    }
}
