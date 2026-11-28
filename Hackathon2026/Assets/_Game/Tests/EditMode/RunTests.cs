using System;
using GameChangers.Model;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class RunTests
    {
        private ConsequenceDefinition first;
        private ConsequenceDefinition second;
        private TaskDefinition firstTask;
        private TaskDefinition secondTask;
        private TaskDefinition otherTask;
        private Run run;

        [SetUp]
        public void SetUp()
        {
            first = ConsequenceDefinition.CreateForTests("first");
            second = ConsequenceDefinition.CreateForTests("second");
            firstTask = TaskDefinition.CreateForTests("first task", first, second, true);
            secondTask = TaskDefinition.CreateForTests("second task", first, second, false);
            otherTask = TaskDefinition.CreateForTests("other task", first, second, false);
            var tasks = new[] { firstTask, secondTask };
            run = new Run(RunSetup.Create(tasks, 42), tasks);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(firstTask);
            Object.DestroyImmediate(secondTask);
            Object.DestroyImmediate(otherTask);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void ChoiceIsAbsentUntilSet()
        {
            Assert.That(run.TryGetChoice(firstTask, out _), Is.False);
            run.SetChoice(firstTask, 1);
            Assert.That(run.TryGetChoice(firstTask, out var option), Is.True);
            Assert.That(option, Is.EqualTo(1));
        }

        [Test]
        public void SettingChoiceAgainOverwritesIt()
        {
            run.SetChoice(firstTask, 0);
            run.SetChoice(firstTask, 1);

            Assert.That(run.TryGetChoice(firstTask, out var option), Is.True);
            Assert.That(option, Is.EqualTo(1));
            Assert.That(run.ActiveConsequences, Is.EquivalentTo(new[] { run.Setup.GetConsequence(firstTask, 1) }));
            Assert.That(run.HasConsequence(run.Setup.GetConsequence(firstTask, 0)), Is.False);
        }

        [Test]
        public void ActiveConsequencesMatchSelectedOptionsAndDeduplicate()
        {
            Assert.That(run.ActiveConsequences, Is.Empty);
            Assert.That(run.HasConsequence(first), Is.False);

            run.SetChoice(firstTask, 0);
            var chosen = run.Setup.GetConsequence(firstTask, 0);
            var matchingOption = run.Setup.GetConsequence(secondTask, 0) == chosen ? 0 : 1;
            run.SetChoice(secondTask, matchingOption);
            Assert.That(run.ActiveConsequences, Is.EquivalentTo(new[] { chosen }));
            Assert.That(run.HasConsequence(chosen), Is.True);

            run.SetChoice(secondTask, 1 - matchingOption);
            var other = run.Setup.GetConsequence(secondTask, 1 - matchingOption);
            Assert.That(run.ActiveConsequences, Is.EquivalentTo(new[] { chosen, other }));
            Assert.That(run.HasConsequence(other), Is.True);
        }

        [Test]
        public void AllTasksChosenRequiresAChoiceForEveryTask()
        {
            Assert.That(run.AllTasksChosen, Is.False);
            run.SetChoice(firstTask, 0);
            run.SetChoice(firstTask, 1);
            Assert.That(run.AllTasksChosen, Is.False);
            run.SetChoice(secondTask, 0);
            Assert.That(run.AllTasksChosen, Is.True);
        }

        [Test]
        public void AllTasksChosenIgnoresOptionalTasks()
        {
            var optional = TaskDefinition.CreateForTests("optional", new[] { "A", "B" },
                new[] { first, second }, false, isOptional: true);
            try
            {
                var tasks = new[] { firstTask, optional };
                var optionalRun = new Run(RunSetup.Create(tasks, 42), tasks);
                Assert.That(optionalRun.AllTasksChosen, Is.False);
                optionalRun.SetChoice(firstTask, 0);
                Assert.That(optionalRun.TryGetChoice(optional, out _), Is.False);
                Assert.That(optionalRun.AllTasksChosen, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(optional);
            }
        }

        [Test]
        public void UnknownTaskThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => run.SetChoice(otherTask, 0));
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void InvalidOptionThrowsArgumentOutOfRangeException(int option)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => run.SetChoice(firstTask, option));
            Assert.That(run.TryGetChoice(firstTask, out _), Is.False);
        }
    }
}
