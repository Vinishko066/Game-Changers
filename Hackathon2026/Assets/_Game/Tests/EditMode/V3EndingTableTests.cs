using System;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Endings;
using GameChangers.Model;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class V3EndingTableTests
    {
        private readonly List<Object> assets = new List<Object>();
        private TaskDefinition[] tasks;
        private EndingDefinition[] endings;
        private EndingDefinition fallback;
        private Run run;

        [SetUp]
        public void SetUp()
        {
            var fire = Keep(ConsequenceDefinition.CreateForTests("room_on_fire"));
            var powerOut = Keep(ConsequenceDefinition.CreateForTests("power_out"));
            var charged = Keep(ConsequenceDefinition.CreateForTests("laptops_charged"));
            var ai = Keep(ConsequenceDefinition.CreateForTests("ai_drank_water"));
            var trashed = Keep(ConsequenceDefinition.CreateForTests("room_trashed"));
            var cold = Keep(ConsequenceDefinition.CreateForTests("room_cold"));
            var hot = Keep(ConsequenceDefinition.CreateForTests("room_hot"));
            var acOff = Keep(ConsequenceDefinition.CreateForTests("ac_off_window_open"));

            tasks = new[]
            {
                Keep(TaskDefinition.CreateForTests("charge_laptops", false, fire, powerOut, charged)),
                Keep(TaskDefinition.CreateForTests("build_project", false, ai, trashed)),
                Keep(TaskDefinition.CreateForTests("set_temperature", false, cold, hot, acOff))
            };

            endings = new[]
            {
                MakeEnding("butterfly_tornado", fire, ai, acOff),
                MakeEnding("win_with_ai", charged, ai, cold),
                MakeEnding("win", charged, trashed, cold),
                MakeEnding("lose_well_fed", powerOut, trashed, hot),
                MakeEnding("beaten_up", fire, trashed, hot)
            };
            fallback = MakeEnding("basic_lose");
            run = new Run(RunSetup.Create(tasks, 1), tasks);
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = assets.Count - 1; i >= 0; i--)
                Object.DestroyImmediate(assets[i]);

            assets.Clear();
        }

        [TestCase(1, 4, 6, "basic_lose")]
        [TestCase(1, 4, 7, "basic_lose")]
        [TestCase(1, 4, 8, "butterfly_tornado")]
        [TestCase(1, 5, 6, "basic_lose")]
        [TestCase(1, 5, 7, "beaten_up")]
        [TestCase(1, 5, 8, "basic_lose")]
        [TestCase(2, 4, 6, "basic_lose")]
        [TestCase(2, 4, 7, "basic_lose")]
        [TestCase(2, 4, 8, "basic_lose")]
        [TestCase(2, 5, 6, "basic_lose")]
        [TestCase(2, 5, 7, "lose_well_fed")]
        [TestCase(2, 5, 8, "basic_lose")]
        [TestCase(3, 4, 6, "win_with_ai")]
        [TestCase(3, 4, 7, "basic_lose")]
        [TestCase(3, 4, 8, "basic_lose")]
        [TestCase(3, 5, 6, "win")]
        [TestCase(3, 5, 7, "basic_lose")]
        [TestCase(3, 5, 8, "basic_lose")]
        public void RecordGivesExpectedEnding(int s1, int s2, int s3, string expectedId)
        {
            SetRecord(s1, s2, s3);

            Assert.That(EndingEvaluator.Evaluate(run, endings, fallback).Id, Is.EqualTo(expectedId));
        }

        [Test]
        public void NamedEndingsAreMutuallyExclusive()
        {
            foreach (var (s1, s2, s3) in AllRecords())
            {
                SetRecord(s1, s2, s3);

                int matches = endings.Count(ending => EndingEvaluator.Matches(run, ending));
                Assert.That(matches, Is.LessThanOrEqualTo(1), $"Record ({s1}, {s2}, {s3})");
            }
        }

        [Test]
        public void EndingOrderDoesNotChangeTheResult()
        {
            var reversed = endings.Reverse().ToArray();
            foreach (var (s1, s2, s3) in AllRecords())
            {
                SetRecord(s1, s2, s3);

                string expectedId = EndingEvaluator.Evaluate(run, endings, fallback).Id;
                Assert.That(EndingEvaluator.Evaluate(run, reversed, fallback).Id, Is.EqualTo(expectedId),
                    $"Record ({s1}, {s2}, {s3})");
            }
        }

        [Test]
        public void ExactlyFiveRecordsGiveNamedEndings()
        {
            int namedCount = 0;
            int fallbackCount = 0;
            foreach (var (s1, s2, s3) in AllRecords())
            {
                SetRecord(s1, s2, s3);

                if (EndingEvaluator.Evaluate(run, endings, fallback).Id == "basic_lose")
                    fallbackCount++;
                else
                    namedCount++;
            }

            Assert.That(namedCount, Is.EqualTo(5));
            Assert.That(fallbackCount, Is.EqualTo(13));
        }

        private static IEnumerable<(int s1, int s2, int s3)> AllRecords()
        {
            for (int s1 = 1; s1 <= 3; s1++)
            for (int s2 = 4; s2 <= 5; s2++)
            for (int s3 = 6; s3 <= 8; s3++)
                yield return (s1, s2, s3);
        }

        private void SetRecord(int s1, int s2, int s3)
        {
            run.SetChoice(tasks[0], s1 - 1);
            run.SetChoice(tasks[1], s2 - 4);
            run.SetChoice(tasks[2], s3 - 6);
        }

        private EndingDefinition MakeEnding(string id, params ConsequenceDefinition[] required) =>
            Keep(EndingDefinition.CreateForTests(id, required, Array.Empty<ConsequenceDefinition>()));

        private T Keep<T>(T asset) where T : Object
        {
            assets.Add(asset);
            return asset;
        }
    }
}
