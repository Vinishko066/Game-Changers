using System.Linq;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Model;
using NUnit.Framework;
using UnityEditor;

namespace GameChangers.Tests.EditMode
{
    public sealed class V3ContentAssetTests
    {
        private static readonly string[] ConsequenceIds =
        {
            "room_on_fire", "power_out", "laptops_charged", "ai_drank_water",
            "room_trashed", "room_cold", "room_hot", "ac_off_window_open"
        };

        private GameConfig config;
        private TaskDefinition[] requiredTasks;

        [SetUp]
        public void SetUp()
        {
            config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Game/Data/GameConfig.asset");
            if (config == null)
                Assert.Ignore("GameConfig.asset not found");
            Assert.That(config.Tasks, Has.None.Null);
            requiredTasks = config.Tasks.Where(task => !task.IsOptional).ToArray();
        }

        [Test]
        public void TasksMatchV3Shape()
        {
            var expectedIds = new[] { "charge_laptops", "build_project", "set_temperature" };
            var expectedOptionCounts = new[] { 3, 2, 3 };
            var expectedRandomization = new[] { true, false, false };

            Assert.That(requiredTasks, Has.Length.EqualTo(expectedIds.Length));
            for (int i = 0; i < expectedIds.Length; i++)
            {
                var task = requiredTasks[i];
                Assert.That(task, Is.Not.Null, $"Station {i + 1} has no task asset.");
                Assert.That(task.Id, Is.EqualTo(expectedIds[i]), $"Station {i + 1}");
                Assert.That(task.OptionCount, Is.EqualTo(expectedOptionCounts[i]), task.Id);
                Assert.That(task.RandomizeMapping, Is.EqualTo(expectedRandomization[i]), task.Id);
                Assert.That(task.IsValid(out var error), Is.True, $"{task.Id}: {error}");
            }
        }

        [Test]
        public void ConfigHasSixEndings()
        {
            var allEndings = config.AllEndings;
            Assert.That(allEndings.Count, Is.EqualTo(6));
            Assert.That(config.FallbackEnding, Is.Not.Null);
            Assert.That(config.FallbackEnding.Id, Is.EqualTo("basic_lose"));

            foreach (var ending in allEndings)
                Assert.That(ending.IsValid(out var error), Is.True, $"{ending.Id}: {error}");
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
        public void RealRecordGivesExpectedEnding(int s1, int s2, int s3, string expectedId)
        {
            AssertRecordEnding(s1, s2, s3, expectedId, 12345);
        }

        [Test]
        public void RealRecordsHoldForManySeeds()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                AssertRecordEnding(3, 5, 6, "win", seed);
                AssertRecordEnding(1, 4, 8, "butterfly_tornado", seed);
            }
        }

        [TestCase(3, 5, 6, "win")]
        [TestCase(1, 4, 8, "butterfly_tornado")]
        [TestCase(2, 5, 7, "lose_well_fed")]
        public void BoardIsOptionalAndNeverChangesEndings(int s1, int s2, int s3, string expectedId)
        {
            var board = config.Tasks.SingleOrDefault(task => task.Id == "write_on_board");
            if (!board)
                Assert.Ignore("Wave 2 board asset is generated in Part F");

            Assert.That(board.IsOptional, Is.True);
            Assert.That(board.OptionCount, Is.EqualTo(6));
            var run = CreateRecord(s1, s2, s3, 12345);
            Assert.That(run.AllTasksChosen, Is.True);
            Assert.That(EndingEvaluator.Evaluate(run, config.Endings, config.FallbackEnding).Id, Is.EqualTo(expectedId));
            for (int option = 0; option < board.OptionCount; option++)
            {
                run.SetChoice(board, option);
                Assert.That(EndingEvaluator.Evaluate(run, config.Endings, config.FallbackEnding).Id,
                    Is.EqualTo(expectedId), $"Board option {option}");
            }
        }

        private void AssertRecordEnding(int s1, int s2, int s3, string expectedId, int seed)
        {
            var run = CreateRecord(s1, s2, s3, seed);
            Assert.That(EndingEvaluator.Evaluate(run, config.Endings, config.FallbackEnding).Id,
                Is.EqualTo(expectedId), $"Record ({s1}, {s2}, {s3}), seed {seed}");
        }

        private Run CreateRecord(int s1, int s2, int s3, int seed)
        {
            var tasks = config.Tasks;
            var run = new Run(RunSetup.Create(tasks, seed), tasks);
            SetChoiceByConsequence(run, requiredTasks[0], ConsequenceIds[s1 - 1]);
            SetChoiceByConsequence(run, requiredTasks[1], ConsequenceIds[s2 - 1]);
            SetChoiceByConsequence(run, requiredTasks[2], ConsequenceIds[s3 - 1]);
            return run;
        }

        private static void SetChoiceByConsequence(Run run, TaskDefinition task, string consequenceId)
        {
            for (int option = 0; option < task.OptionCount; option++)
            {
                if (run.Setup.GetConsequence(task, option)?.Id == consequenceId)
                {
                    run.SetChoice(task, option);
                    return;
                }
            }

            Assert.Fail($"Task '{task.Id}' has no option for consequence '{consequenceId}' (seed {run.Setup.Seed}).");
        }
    }
}
