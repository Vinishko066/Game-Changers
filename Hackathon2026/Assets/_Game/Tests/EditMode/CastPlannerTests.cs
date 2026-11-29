using System;
using GameChangers.Player;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class CastPlannerTests
    {
        private static readonly string[] Roster = { "hero", "cap", "overalls", "hoodie", "dress" };

        [Test]
        public void SoloPicksOneAndTheOtherFourSleepInRosterOrder()
        {
            var (first, second, sleepers) = CastPlanner.Plan(Roster, "cap", null, false, 4);

            Assert.That(first, Is.EqualTo("cap"));
            Assert.That(second, Is.Null);
            Assert.That(sleepers, Is.EqualTo(new[] { "hero", "overalls", "hoodie", "dress" }));
        }

        [Test]
        public void CoopPicksTwoAndThreeSleepSoTheDeskSeatStaysEmpty()
        {
            var (first, second, sleepers) = CastPlanner.Plan(Roster, "dress", "hero", true, 4);

            Assert.That(first, Is.EqualTo("dress"));
            Assert.That(second, Is.EqualTo("hero"));
            Assert.That(sleepers, Is.EqualTo(new[] { "cap", "overalls", "hoodie" }));
        }

        [Test]
        public void MissingPicksFallBackToTheFirstFreeCharacters()
        {
            var (first, second, sleepers) = CastPlanner.Plan(Roster, null, null, true, 4);

            Assert.That(first, Is.EqualTo("hero"));
            Assert.That(second, Is.EqualTo("cap"));
            Assert.That(sleepers, Has.Count.EqualTo(3));
        }

        [Test]
        public void AnUnknownOrDuplicatePickIsReplaced()
        {
            var (first, second, _) = CastPlanner.Plan(Roster, "ghost", "hero", true, 4);
            Assert.That(first, Is.EqualTo("cap"), "P1 skips the student P2 already holds.");
            Assert.That(second, Is.EqualTo("hero"));

            (first, second, _) = CastPlanner.Plan(Roster, "hoodie", "hoodie", true, 4);
            Assert.That(first, Is.EqualTo("hoodie"));
            Assert.That(second, Is.EqualTo("hero"));
        }

        [Test]
        public void SleepersNeverExceedTheBeds()
        {
            var (_, _, sleepers) = CastPlanner.Plan(Roster, "hero", null, false, 2);
            Assert.That(sleepers, Is.EqualTo(new[] { "cap", "overalls" }));
        }

        [Test]
        public void InvalidArgumentsAreRejected()
        {
            Assert.Throws<ArgumentNullException>(() => CastPlanner.Plan<string>(null, null, null, false, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => CastPlanner.Plan(Roster, null, null, false, -1));
        }
    }
}
