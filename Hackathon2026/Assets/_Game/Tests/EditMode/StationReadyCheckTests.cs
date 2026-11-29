using System;
using GameChangers.Tasks;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class StationReadyCheckTests
    {
        private sealed class Player { }
        private sealed class Station { }

        private readonly Player first = new Player();
        private readonly Player second = new Player();
        private readonly Station socket = new Station();
        private readonly Station server = new Station();

        [Test]
        public void BothPlayersAtTheSameStationStartItWithTheFirstAsOwner()
        {
            var check = new StationReadyCheck<Player, Station>();

            Assert.That(check.Press(first, socket, out var owner), Is.EqualTo(ReadyCheckResult.Waiting));
            Assert.That(owner, Is.Null);
            Assert.That(check.IsReady(first), Is.True);
            Assert.That(check.Station, Is.SameAs(socket));

            Assert.That(check.Press(second, socket, out owner), Is.EqualTo(ReadyCheckResult.Start));
            Assert.That(owner, Is.SameAs(first));
            Assert.That(check.IsWaiting, Is.False);
        }

        [Test]
        public void PressingAgainAtTheSameStationCancelsReady()
        {
            var check = new StationReadyCheck<Player, Station>();
            check.Press(first, socket, out _);

            Assert.That(check.Press(first, socket, out _), Is.EqualTo(ReadyCheckResult.Unready));
            Assert.That(check.IsWaiting, Is.False);
        }

        [Test]
        public void ThePartnerCannotStartAnotherStationWhileOneIsWaiting()
        {
            var check = new StationReadyCheck<Player, Station>();
            check.Press(first, socket, out _);

            Assert.That(check.Press(second, server, out var owner), Is.EqualTo(ReadyCheckResult.Busy));
            Assert.That(owner, Is.Null);
            Assert.That(check.IsReady(first), Is.True);
            Assert.That(check.Station, Is.SameAs(socket));
        }

        [Test]
        public void TheReadyPlayerCanMoveTheirReadyToAnotherStation()
        {
            var check = new StationReadyCheck<Player, Station>();
            check.Press(first, socket, out _);

            Assert.That(check.Press(first, server, out _), Is.EqualTo(ReadyCheckResult.Waiting));
            Assert.That(check.Station, Is.SameAs(server));
            Assert.That(check.Press(second, server, out var owner), Is.EqualTo(ReadyCheckResult.Start));
            Assert.That(owner, Is.SameAs(first));
        }

        [Test]
        public void LeavingClearsOnlyTheReadyPlayer()
        {
            var check = new StationReadyCheck<Player, Station>();
            check.Press(first, socket, out _);

            Assert.That(check.Leave(second), Is.False);
            Assert.That(check.IsReady(first), Is.True);
            Assert.That(check.Leave(first), Is.True);
            Assert.That(check.IsWaiting, Is.False);
            Assert.That(check.Press(second, socket, out _), Is.EqualTo(ReadyCheckResult.Waiting));
        }

        [Test]
        public void NullArgumentsAreRejected()
        {
            var check = new StationReadyCheck<Player, Station>();
            Assert.Throws<ArgumentNullException>(() => check.Press(null, socket, out _));
            Assert.Throws<ArgumentNullException>(() => check.Press(first, null, out _));
        }
    }
}
