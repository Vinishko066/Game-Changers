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
        private ConsequenceDefinition[] threeConsequences;
        private TaskDefinition randomizedThree;
        private TaskDefinition fixedThree;

        [SetUp]
        public void SetUp()
        {
            first = ConsequenceDefinition.CreateForTests("first");
            second = ConsequenceDefinition.CreateForTests("second");
            randomized = TaskDefinition.CreateForTests("randomized", first, second, true);
            secondRandomized = TaskDefinition.CreateForTests("second randomized", second, first, true);
            fixedOrder = TaskDefinition.CreateForTests("fixed", first, second, false);
            var a = ConsequenceDefinition.CreateForTests("a");
            var b = ConsequenceDefinition.CreateForTests("b");
            var c = ConsequenceDefinition.CreateForTests("c");
            threeConsequences = new[] { a, b, c };
            randomizedThree = TaskDefinition.CreateForTests("randomized three", true, threeConsequences);
            fixedThree = TaskDefinition.CreateForTests("fixed three", false, threeConsequences);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(randomized);
            Object.DestroyImmediate(secondRandomized);
            Object.DestroyImmediate(fixedOrder);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
            Object.DestroyImmediate(randomizedThree);
            Object.DestroyImmediate(fixedThree);
            foreach (var consequence in threeConsequences)
                Object.DestroyImmediate(consequence);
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
                for (int option = 0; option < task.OptionCount; option++)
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

        [Test]
        public void ThreeOptionShuffleIsPermutationForOneHundredSeeds()
        {
            var tasks = new[] { randomizedThree };
            for (int seed = 1; seed <= 100; seed++)
            {
                var setup = RunSetup.Create(tasks, seed);
                var order = new[]
                {
                    setup.GetConsequence(randomizedThree, 0),
                    setup.GetConsequence(randomizedThree, 1),
                    setup.GetConsequence(randomizedThree, 2)
                };
                Assert.That(order, Is.EquivalentTo(threeConsequences), $"seed {seed}");
            }
        }

        [TestCase(-73)]
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(42)]
        [TestCase(int.MaxValue)]
        public void ThreeOptionShuffleIsDeterministic(int seed)
        {
            var tasks = new[] { randomizedThree };
            var firstSetup = RunSetup.Create(tasks, seed);
            var secondSetup = RunSetup.Create(tasks, seed);

            for (int option = 0; option < randomizedThree.OptionCount; option++)
                Assert.That(firstSetup.GetConsequence(randomizedThree, option),
                    Is.SameAs(secondSetup.GetConsequence(randomizedThree, option)));
        }

        [Test]
        public void ThreeOptionShuffleReachesAllSixOrders()
        {
            var tasks = new[] { randomizedThree };
            var orders = new HashSet<(ConsequenceDefinition, ConsequenceDefinition, ConsequenceDefinition)>();
            for (int seed = 1; seed <= 500; seed++)
            {
                var setup = RunSetup.Create(tasks, seed);
                orders.Add((setup.GetConsequence(randomizedThree, 0),
                    setup.GetConsequence(randomizedThree, 1),
                    setup.GetConsequence(randomizedThree, 2)));
            }

            Assert.That(orders.Count, Is.EqualTo(6));
        }

        [Test]
        public void ThreeOptionFixedTaskKeepsPoolOrder()
        {
            var tasks = new[] { fixedThree };
            for (int seed = 1; seed <= 50; seed++)
            {
                var setup = RunSetup.Create(tasks, seed);
                for (int option = 0; option < fixedThree.OptionCount; option++)
                    Assert.That(setup.GetConsequence(fixedThree, option),
                        Is.SameAs(threeConsequences[option]), $"seed {seed}, option {option}");
            }
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void ThreeOptionInvalidOptionThrows(int option)
        {
            var setup = RunSetup.Create(new[] { randomizedThree }, 1);
            Assert.Throws<ArgumentOutOfRangeException>(() => setup.GetConsequence(randomizedThree, option));
        }

        [Test]
        public void FixedTaskDoesNotChangeShuffleOfOtherTasks()
        {
            var randomizedOnly = new[] { randomizedThree };
            var fixedAfter = new[] { randomizedThree, fixedThree };
            var fixedBefore = new[] { fixedThree, randomizedThree };
            for (int seed = 1; seed <= 50; seed++)
            {
                var baseline = RunSetup.Create(randomizedOnly, seed);
                var trailing = RunSetup.Create(fixedAfter, seed);
                var leading = RunSetup.Create(fixedBefore, seed);
                for (int option = 0; option < randomizedThree.OptionCount; option++)
                {
                    var expected = baseline.GetConsequence(randomizedThree, option);
                    Assert.That(trailing.GetConsequence(randomizedThree, option),
                        Is.SameAs(expected), $"seed {seed}, option {option}, fixed task after");
                    Assert.That(leading.GetConsequence(randomizedThree, option),
                        Is.SameAs(expected), $"seed {seed}, option {option}, fixed task before");
                }
            }
        }
    }
}
