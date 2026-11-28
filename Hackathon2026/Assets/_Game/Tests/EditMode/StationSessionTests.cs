using GameChangers.Tasks;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class StationSessionTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void BothRolesAreRequiredAndCommitIsConsumedOnce(bool helperFirst)
        {
            var session = new StationSession(null);
            Assert.That(session.Pick(2, true), Is.True);
            Assert.That(session.State, Is.EqualTo(StationSessionState.WaitingForHelper));
            Assert.That(session.FinishOwner(2), Is.False);
            Assert.That(session.Join(), Is.True);
            Assert.That(session.Join(), Is.False);
            if (helperFirst) session.FinishHelper();
            else session.FinishOwner(2);
            Assert.That(session.TryTakeCommit(out _), Is.False);
            if (helperFirst) session.FinishOwner(2);
            else session.FinishHelper();
            Assert.That(session.TryTakeCommit(out int option), Is.True);
            Assert.That(option, Is.EqualTo(2));
            Assert.That(session.TryTakeCommit(out _), Is.False);
            Assert.That(session.Cancel(), Is.False);
        }

        [Test]
        public void HelperCanJoinBeforeChoiceAndTimeoutDropsPendingDialRelease()
        {
            var session = new StationSession(2);
            Assert.That(session.Join(), Is.True);
            Assert.That(session.State, Is.EqualTo(StationSessionState.Picking));
            Assert.That(session.Pick(null, true), Is.True);
            Assert.That(session.FinishOwner(0), Is.True);
            Assert.That(session.Retry(), Is.True);
            Assert.That(session.OwnerDone, Is.False);
            Assert.That(session.HelperDone, Is.False);
            Assert.That(session.FinishHelper(), Is.True);
            Assert.That(session.TryTakeCommit(out _), Is.False);
            Assert.That(session.FinishOwner(1), Is.True);
            Assert.That(session.TryTakeCommit(out int option), Is.True);
            Assert.That(option, Is.EqualTo(1));
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void CancelEndsWaitingOrPartialSuccessWithoutCommit(bool ownerDone, bool helperDone)
        {
            var session = new StationSession(null);
            session.Pick(1, true);
            if (ownerDone || helperDone) session.Join();
            if (ownerDone) session.FinishOwner(1);
            if (helperDone) session.FinishHelper();
            Assert.That(session.Cancel(), Is.True);
            Assert.That(session.State, Is.EqualTo(StationSessionState.Cancelled));
            Assert.That(session.TryTakeCommit(out _), Is.False);
            Assert.That(session.Join(), Is.False);
        }

        [TestCase(1, true)]
        [TestCase(2, false)]
        public void CurrentOptionAndNoChallengeBypassHelpers(int option, bool challenge)
        {
            var session = new StationSession(1);
            Assert.That(session.Pick(option, challenge), Is.True);
            Assert.That(session.TryTakeCommit(out int selected), Is.True);
            Assert.That(selected, Is.EqualTo(option));
            Assert.That(session.HasHelper, Is.False);
        }
    }
}
