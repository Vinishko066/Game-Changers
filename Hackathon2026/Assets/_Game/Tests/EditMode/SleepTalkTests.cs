using System;
using System.Linq;
using GameChangers.Model;
using GameChangers.Player;
using GameChangers.TimeTravel;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace GameChangers.Tests.EditMode
{
    public sealed class SleepTalkTests
    {
        private SleepTalkTable table;
        private ConsequenceDefinition fire;
        private ConsequenceDefinition board;

        [SetUp]
        public void SetUp()
        {
            table = ScriptableObject.CreateInstance<SleepTalkTable>();
            fire = ConsequenceDefinition.CreateForTests("room_on_fire");
            board = ConsequenceDefinition.CreateForTests("board_line_5");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(table);
            Object.DestroyImmediate(fire);
            Object.DestroyImmediate(board);
        }

        private static SleepTalkContext Now(int chosen, int napsLeft = 2, string character = null, int streak = 1) =>
            new SleepTalkContext(TimeLayer.Now, chosen, 3, napsLeft, null, character, streak);

        private static SleepTalkContext Future(params ConsequenceDefinition[] active) =>
            new SleepTalkContext(TimeLayer.Future, 3, 3, 1, active, null, 1);

        [Test]
        public void TheNowFollowsTheTeamsProgress()
        {
            Assert.That(SleepTalk.Candidates(table, Now(0)), Is.EquivalentTo(table.nowStart));
            Assert.That(SleepTalk.Candidates(table, Now(1)), Is.EquivalentTo(table.nowProgress));
            Assert.That(SleepTalk.Candidates(table, Now(3)), Is.EquivalentTo(table.nowDone));
        }

        [Test]
        public void WithoutNapsTheyTeaseAboutTheBeanbag()
        {
            var lines = SleepTalk.Candidates(table, Now(1, napsLeft: 0));
            Assert.That(lines, Is.SupersetOf(table.nowNoNaps));
            Assert.That(SleepTalk.Candidates(table, Now(1, napsLeft: -1)), Has.No.Member(table.nowNoNaps[0]));
        }

        [Test]
        public void TheFutureReactsToActiveConsequencesAndQuotesTheBoard()
        {
            var lines = SleepTalk.Candidates(table, Future(fire, board));
            Assert.That(lines, Is.SupersetOf(table.Find(table.futureByConsequence, "room_on_fire")));
            Assert.That(lines, Has.Some.Contains("board_line_5").And.Some.Contains("who wrote that"));
            Assert.That(lines, Has.No.Member(table.futureQuiet[0]));
            Assert.That(SleepTalk.Candidates(table, Future()), Is.EquivalentTo(table.futureQuiet));
        }

        [Test]
        public void ACharacterAddsTheirOwnLine()
        {
            var lines = SleepTalk.Candidates(table, Now(0, character: "overalls"));
            Assert.That(lines, Is.SupersetOf(table.Find(table.byCharacter, "overalls")));
            Assert.That(lines.Count, Is.EqualTo(table.nowStart.Length + 1));
        }

        [Test]
        public void PokingTooOftenMakesThemGrumpy()
        {
            var lines = SleepTalk.Candidates(table, Now(0, character: "overalls", streak: table.annoyedAfter));
            Assert.That(lines, Is.EquivalentTo(table.annoyed));
        }

        [Test]
        public void APickNeverRepeatsTheLastLine()
        {
            var random = new Random(7);
            string last = null;
            for (int poke = 0; poke < 30; poke++)
            {
                string line = SleepTalk.Pick(table, Now(0), random, last);
                Assert.That(line, Is.Not.EqualTo(last));
                last = line;
            }
        }

        [Test]
        public void TheAssetCoversEveryTaskConsequenceAndCharacter()
        {
            var asset = AssetDatabase.LoadAssetAtPath<SleepTalkTable>("Assets/_Game/Data/Characters/SleepTalk.asset");
            Assert.That(asset, Is.Not.Null);
            var consequences = AssetDatabase.FindAssets("t:ConsequenceDefinition", new[] { "Assets/_Game/Data/Consequences" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<ConsequenceDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(consequence => !consequence.Id.StartsWith(SleepTalk.BoardLinePrefix, StringComparison.Ordinal));
            foreach (var consequence in consequences)
                Assert.That(asset.Find(asset.futureByConsequence, consequence.Id), Is.Not.Null.And.Not.Empty, consequence.Id);
            var roster = AssetDatabase.LoadAssetAtPath<CharacterRoster>("Assets/_Game/Data/Characters/CharacterRoster.asset");
            foreach (var character in roster.Characters)
                Assert.That(asset.Find(asset.byCharacter, character.Id), Is.Not.Null.And.Not.Empty, character.Id);
        }
    }
}
