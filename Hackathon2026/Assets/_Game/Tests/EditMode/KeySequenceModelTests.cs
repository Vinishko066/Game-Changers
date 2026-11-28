using System;
using GameChangers.Tasks.Challenges;
using NUnit.Framework;
using UnityEngine;

namespace GameChangers.Tests.EditMode
{
    public sealed class KeySequenceModelTests
    {
        [Test]
        public void SameSeedProducesSameKeys()
        {
            var first = new KeySequenceModel(OptionChallenge.MaxSequenceLength, new System.Random(123));
            var second = new KeySequenceModel(first.Length, new System.Random(123));

            for (int index = 0; index < first.Length; index++)
                Assert.That(second.GetKey(index), Is.EqualTo(first.GetKey(index)));
        }

        [Test]
        public void ParallelSequencesAvoidAdjacentRepeatsAndDifferAtEveryPosition()
        {
            for (int seed = 0; seed < 100; seed++)
            {
                var owner = new KeySequenceModel(8, new System.Random(seed));
                var partner = new KeySequenceModel(owner.Length, new System.Random(seed), owner);
                for (int index = 0; index < owner.Length; index++)
                {
                    Assert.That(partner.GetKey(index), Is.Not.EqualTo(owner.GetKey(index)));
                    if (index == 0) continue;
                    Assert.That(owner.GetKey(index), Is.Not.EqualTo(owner.GetKey(index - 1)));
                    Assert.That(partner.GetKey(index), Is.Not.EqualTo(partner.GetKey(index - 1)));
                }
            }
        }

        [Test]
        public void CorrectKeysAdvanceAndLastKeyCompletes()
        {
            var sequence = new KeySequenceModel(5, new System.Random(123));

            for (int index = 0; index < sequence.Length - 1; index++)
            {
                Assert.That(sequence.Input(sequence.GetKey(index)), Is.EqualTo(SequenceInputResult.Correct));
                Assert.That(sequence.Progress, Is.EqualTo(index + 1));
                Assert.That(sequence.IsComplete, Is.False);
            }

            Assert.That(sequence.Input(sequence.GetKey(sequence.Length - 1)), Is.EqualTo(SequenceInputResult.Completed));
            Assert.That(sequence.Progress, Is.EqualTo(sequence.Length));
            Assert.That(sequence.IsComplete, Is.True);
        }

        [Test]
        public void WrongKeyClearsProgressAndKeepsKeys()
        {
            var sequence = new KeySequenceModel(5, new System.Random(123));
            var keys = new SequenceDirection[sequence.Length];
            for (int index = 0; index < keys.Length; index++)
                keys[index] = sequence.GetKey(index);
            sequence.Input(keys[0]);
            var wrongKey = keys[1] == SequenceDirection.Up ? SequenceDirection.Down : SequenceDirection.Up;

            Assert.That(sequence.Input(wrongKey), Is.EqualTo(SequenceInputResult.Wrong));
            Assert.That(sequence.Progress, Is.Zero);
            Assert.That(sequence.IsComplete, Is.False);
            for (int index = 0; index < keys.Length; index++)
                Assert.That(sequence.GetKey(index), Is.EqualTo(keys[index]));
        }

        [Test]
        public void InputAfterCompletionStaysComplete()
        {
            var sequence = new KeySequenceModel(5, new System.Random(123));
            for (int i = 0; i < sequence.Length; i++)
                sequence.Input(sequence.GetKey(i));

            Assert.That(sequence.Input(SequenceDirection.Up), Is.EqualTo(SequenceInputResult.Completed));
            Assert.That(sequence.Progress, Is.EqualTo(sequence.Length));
            Assert.That(sequence.IsComplete, Is.True);
        }

        [Test]
        public void ResetClearsCompletedProgressAndAllowsTheSequenceAgain()
        {
            var sequence = new KeySequenceModel(5, new System.Random(123));
            SequenceDirection first = sequence.GetKey(0);
            for (int i = 0; i < sequence.Length; i++)
                sequence.Input(sequence.GetKey(i));

            sequence.Reset();

            Assert.That(sequence.Progress, Is.Zero);
            Assert.That(sequence.IsComplete, Is.False);
            Assert.That(sequence.Input(first), Is.EqualTo(SequenceInputResult.Correct));
        }

        [TestCase(4)]
        [TestCase(9)]
        public void ConstructorRejectsOutOfRangeLength(int length)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new KeySequenceModel(length, new System.Random(123)));
        }

        [Test]
        public void ConstructorRejectsNullRandom()
        {
            Assert.Throws<ArgumentNullException>(() => new KeySequenceModel(5, null));
        }

        [TestCase(0f, 1f, SequenceDirection.Up)]
        [TestCase(0f, -1f, SequenceDirection.Down)]
        [TestCase(-1f, 0f, SequenceDirection.Left)]
        [TestCase(1f, 0f, SequenceDirection.Right)]
        [TestCase(0.2f, 0.9f, SequenceDirection.Up)]
        public void DominantAxisReturnsDirection(float x, float y, SequenceDirection expected)
        {
            Assert.That(KeySequenceModel.TryGetDirection(new Vector2(x, y), out var direction), Is.True);
            Assert.That(direction, Is.EqualTo(expected));
        }

        [TestCase(1f, 1f)]
        [TestCase(0.7f, 0.7f)]
        [TestCase(0.1f, 0.1f)]
        [TestCase(0f, 0f)]
        public void DiagonalAndSmallVectorsAreIgnored(float x, float y)
        {
            Assert.That(KeySequenceModel.TryGetDirection(new Vector2(x, y), out _), Is.False);
        }
    }
}
