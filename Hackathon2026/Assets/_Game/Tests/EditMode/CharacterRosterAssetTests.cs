using System.Linq;
using GameChangers.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GameChangers.Tests.EditMode
{
    public sealed class CharacterRosterAssetTests
    {
        private const string RosterPath = "Assets/_Game/Data/Characters/CharacterRoster.asset";

        [Test]
        public void RosterHasFiveValidStudentsWithUniqueIdsAndTheHeroFirst()
        {
            var roster = AssetDatabase.LoadAssetAtPath<CharacterRoster>(RosterPath);
            Assert.That(roster, Is.Not.Null, RosterPath);
            Assert.That(roster.Count, Is.EqualTo(5));
            Assert.That(roster.Characters[0].Id, Is.EqualTo("hero"));
            foreach (var character in roster.Characters)
            {
                Assert.That(character, Is.Not.Null);
                Assert.That(character.IsValid(out string error), Is.True, $"{character.name}: {error}");
            }
            Assert.That(roster.Characters.Select(c => c.Id).Distinct().Count(), Is.EqualTo(5));
        }

        [Test]
        public void WalkFramesShareThePlayerScaleAndFootPivot()
        {
            var roster = AssetDatabase.LoadAssetAtPath<CharacterRoster>(RosterPath);
            foreach (var character in roster.Characters.Skip(1))
                foreach (var sprite in new[] { character.Idle, character.DownFirst, character.DownSecond, character.UpFirst,
                             character.UpSecond, character.SideFirst, character.SideSecond })
                {
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(32f), sprite.name);
                    Assert.That(sprite.pivot.y / sprite.rect.height, Is.EqualTo(8f / 64f).Within(0.01f), sprite.name);
                    Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point), sprite.name);
                }
        }
    }
}
