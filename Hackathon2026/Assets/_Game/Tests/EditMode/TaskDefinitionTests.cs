using System.Collections.Generic;
using GameChangers.Model;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class TaskDefinitionTests
    {
        private readonly List<Object> assets = new List<Object>();
        private ConsequenceDefinition a;
        private ConsequenceDefinition b;
        private ConsequenceDefinition c;

        [SetUp]
        public void SetUp()
        {
            a = Keep(ConsequenceDefinition.CreateForTests("a"));
            b = Keep(ConsequenceDefinition.CreateForTests("b"));
            c = Keep(ConsequenceDefinition.CreateForTests("c"));
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = assets.Count - 1; i >= 0; i--)
                Object.DestroyImmediate(assets[i]);

            assets.Clear();
        }

        [Test]
        public void TwoOptionsWithDistinctConsequencesAreValid()
        {
            var task = MakeTask(new[] { "A", "B" }, a, b);
            Assert.That(task.IsValid(out var error), Is.True, error);
            Assert.That(error, Is.Null);
        }

        [Test]
        public void ThreeOptionsWithDistinctConsequencesAreValid()
        {
            var task = MakeTask(new[] { "A", "B", "C" }, a, b, c);
            Assert.That(task.IsValid(out var error), Is.True, error);
            Assert.That(error, Is.Null);
        }

        [Test]
        public void OneOptionIsInvalid()
        {
            var task = MakeTask(new[] { "A" }, a);
            AssertInvalid(task, "expected 2-6 option labels, got 1");
        }

        [Test]
        public void SevenOptionsAreInvalid()
        {
            var task = MakeTask(new[] { "A", "B", "C", "D", "E", "F", "G" }, a, b, c, a, b, c, a);
            AssertInvalid(task, "expected 2-6 option labels, got 7");
        }

        [Test]
        public void SixOptionsWithDistinctConsequencesAreValid()
        {
            var d = Keep(ConsequenceDefinition.CreateForTests("d"));
            var e = Keep(ConsequenceDefinition.CreateForTests("e"));
            var f = Keep(ConsequenceDefinition.CreateForTests("f"));
            var task = MakeTask(new[] { "A", "B", "C", "D", "E", "F" }, a, b, c, d, e, f);
            Assert.That(task.IsValid(out var error), Is.True, error);
        }

        [Test]
        public void EmptyOptionLabelIsInvalid()
        {
            var task = MakeTask(new[] { "A", "" }, a, b);
            AssertInvalid(task, "option labels must not be empty");
        }

        [Test]
        public void ThreeOptionsWithTwoConsequencesAreInvalid()
        {
            var task = MakeTask(new[] { "A", "B", "C" }, a, b);
            AssertInvalid(task, "expected 3 consequences to match the option labels, got 2");
        }

        [Test]
        public void UnassignedConsequenceIsInvalid()
        {
            var task = MakeTask(new[] { "A", "B", "C" }, a, b, null);
            AssertInvalid(task, "consequencePool has an unassigned entry");
        }

        [Test]
        public void DuplicateConsequenceIsInvalid()
        {
            var task = MakeTask(new[] { "A", "B", "C" }, a, b, a);
            AssertInvalid(task, "consequences must be different assets");
        }

        private TaskDefinition MakeTask(string[] labels, params ConsequenceDefinition[] pool) =>
            Keep(TaskDefinition.CreateForTests("test task", labels, pool, false));

        private static void AssertInvalid(TaskDefinition task, string expectedError)
        {
            Assert.That(task.IsValid(out var error), Is.False);
            Assert.That(error, Is.EqualTo(expectedError));
        }

        private T Keep<T>(T asset) where T : Object
        {
            assets.Add(asset);
            return asset;
        }
    }
}
