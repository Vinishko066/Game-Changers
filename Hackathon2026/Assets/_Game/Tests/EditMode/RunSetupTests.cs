using System;
using System.Collections.Generic;
using GameChangers.Model;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class RunSetupTests
    {
        private ConsequenceDefinition first;
        private ConsequenceDefinition second;
        private TaskDefinition randomized;
        private TaskDefinition secondRandomized;
        private TaskDefinition fixedOrder;

        [SetUp]
        public void SetUp()
        {
            first = ConsequenceDefinition.CreateForTests("first");
            second = ConsequenceDefinition.CreateForTests("second");
            randomized = TaskDefinition.CreateForTests("randomized", first, second, true);
            secondRandomized = TaskDefinition.CreateForTests("second randomized", second, first, true);
            fixedOrder = TaskDefinition.CreateForTests("fixed", first, second, false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(randomized);
            Object.DestroyImmediate(secondRandomized);
            Object.DestroyImmediate(fixedOrder);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [TestCase(-73)]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(42)]
        [TestCase(int.MaxValue)]
        public void SameSeedProducesSameMappingForTwoTasks(int seed)
        {
            var tasks = new[] { randomized, secondRandomized };
            var a = RunSetup.Create(tasks, seed);
            var b = RunSetup.Create(tasks, seed);

            Assert.That(a.Seed, Is.EqualTo(seed));
            foreach (var task in tasks)
            {
                for (int option = 0; option < TaskDefinition.OptionCount; option++)
                    Assert.That(a.GetConsequence(task, option), Is.SameAs(b.GetConsequence(task, option)));
            }
        }

        [Test]
        public void FixedTaskKeepsPoolOrderForFiftySeeds()
        {
            for (int seed = 1; seed <= 50; seed++)
            {
                var setup = RunSetup.Create(new[] { fixedOrder }, seed);
                Assert.That(setup.GetConsequence(fixedOrder, 0), Is.SameAs(first), $"seed {seed}");
                Assert.That(setup.GetConsequence(fixedOrder, 1), Is.SameAs(second), $"seed {seed}");
            }
        }

        [Test]
        public void RandomizedTaskProducesBothOrdersAcrossOneHundredSeeds()
        {
            var firstOptions = new HashSet<ConsequenceDefinition>();
            for (int seed = 1; seed <= 100; seed++)
            {
                var setup = RunSetup.Create(new[] { randomized }, seed);
                var a = setup.GetConsequence(randomized, 0);
                var b = setup.GetConsequence(randomized, 1);
                Assert.That(new[] { a, b }, Is.EquivalentTo(new[] { first, second }), $"seed {seed}");
                firstOptions.Add(a);
            }

            Assert.That(firstOptions, Is.EquivalentTo(new[] { first, second }));
        }

        [Test]
        public void UnknownTaskThrowsArgumentException()
        {
            var setup = RunSetup.Create(new[] { randomized }, 1);
            Assert.Throws<ArgumentException>(() => setup.GetConsequence(fixedOrder, 0));
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void InvalidOptionThrowsArgumentOutOfRangeException(int option)
        {
            var setup = RunSetup.Create(new[] { randomized }, 1);
            Assert.Throws<ArgumentOutOfRangeException>(() => setup.GetConsequence(randomized, option));
        }
    }
}
