using GameChangers.Model;
using GameChangers.Tasks.Challenges;
using GameChangers.Tasks.Popups;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Tests.EditMode
{
    public sealed class ChallengePopupAssetTests
    {
        private const string PopupPath = "Assets/_Game/Prefabs/Popups/AiChallengePopup.prefab";
        private const string TaskPath = "Assets/_Game/Data/Tasks/BuildProject.asset";

        [Test]
        public void ChargeLaptopsPointsToFullyAssignedTimingPrefab()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Popups/SocketChallengePopup.prefab");
            Assert.That(root, Is.Not.Null);
            var popup = root.GetComponent<ChallengePopup>();
            Assert.That(popup, Is.Not.Null);
            Assert.That(root.GetComponent<SocketTaskPopup>(), Is.Null);
            var task = AssetDatabase.LoadAssetAtPath<TaskDefinition>("Assets/_Game/Data/Tasks/ChargeLaptops.asset");
            Assert.That(task, Is.Not.Null);
            Assert.That(task.PopupPrefab, Is.EqualTo(popup));
            Assert.That(task.RandomizeMapping, Is.True);
            using var data = new SerializedObject(popup);
            foreach (string name in new[]
            {
                "listRoot", "title", "hint", "challengeRoot", "challengeTitle", "challengeHint",
                "timingRoot", "timingNeedle", "timingZone", "timingFlash"
            })
                Assert.That(data.FindProperty(name).objectReferenceValue, Is.Not.Null, name);
            Assert.That(AssertAssignedArray(data, "optionLabels", 3).arraySize, Is.EqualTo(3));
            Assert.That(AssertAssignedArray(data, "highlights", 3).arraySize, Is.EqualTo(3));
            var options = data.FindProperty("optionChallenges");
            Assert.That(options.arraySize, Is.EqualTo(3));
            for (int i = 0; i < options.arraySize; i++)
            {
                var option = options.GetArrayElementAtIndex(i);
                Assert.That(Kind(option), Is.EqualTo(ChallengeKind.Timing));
                Assert.That(option.FindPropertyRelative("timingZoneWidth").floatValue, Is.EqualTo(0.25f));
                Assert.That(option.FindPropertyRelative("timingSpeed").floatValue, Is.EqualTo(1f));
                Assert.That(option.FindPropertyRelative("coopTimeLimitSeconds").floatValue, Is.EqualTo(10f));
                Assert.That(Kind(option.FindPropertyRelative("helper")), Is.EqualTo(ChallengeKind.HoldBalance));
            }
        }

        [Test]
        public void BuildProjectPointsToFullyAssignedChallengePrefab()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(PopupPath);
            Assert.That(root, Is.Not.Null);
            var popup = root.GetComponent<ChallengePopup>();
            Assert.That(popup, Is.Not.Null);
            Assert.That(root.GetComponent<ChoiceListPopup>(), Is.Null);
            var task = AssetDatabase.LoadAssetAtPath<TaskDefinition>(TaskPath);
            Assert.That(task, Is.Not.Null);
            Assert.That(task.PopupPrefab, Is.EqualTo(popup));

            using var data = new SerializedObject(popup);
            foreach (string name in new[]
            {
                "listRoot", "title", "hint", "challengeRoot", "challengeTitle", "challengeHint",
                "meterRoot", "meterFill", "sequenceRoot"
            })
            {
                var reference = data.FindProperty(name).objectReferenceValue;
                Assert.That(reference, Is.Not.Null, name);
            }

            var labels = AssertAssignedArray(data, "optionLabels", task.OptionCount);
            var highlights = AssertAssignedArray(data, "highlights", labels.arraySize);
            Assert.That(highlights.arraySize, Is.EqualTo(labels.arraySize));
            var slots = AssertAssignedArray(data, "sequenceSlots", OptionChallenge.MaxSequenceLength);
            var options = data.FindProperty("optionChallenges");
            Assert.That(options.arraySize, Is.EqualTo(labels.arraySize));

            var sequence = options.GetArrayElementAtIndex(0);
            Assert.That(Kind(sequence), Is.EqualTo(ChallengeKind.KeySequence));
            Assert.That(sequence.FindPropertyRelative("sequenceLength").intValue, Is.EqualTo(5));
            Assert.That(sequence.FindPropertyRelative("coopTimeLimitSeconds").floatValue, Is.EqualTo(8f));
            Assert.That(Kind(sequence.FindPropertyRelative("helper")), Is.EqualTo(ChallengeKind.KeySequence));
            var mash = options.GetArrayElementAtIndex(1);
            Assert.That(Kind(mash), Is.EqualTo(ChallengeKind.Mash));
            Assert.That(mash.FindPropertyRelative("mashFillPerPress").floatValue, Is.EqualTo(0.08f));
            Assert.That(mash.FindPropertyRelative("mashDecayPerSecond").floatValue, Is.EqualTo(0.25f));
            Assert.That(mash.FindPropertyRelative("coopTimeLimitSeconds").floatValue, Is.EqualTo(10f));
            Assert.That(Kind(mash.FindPropertyRelative("helper")), Is.EqualTo(ChallengeKind.Mash));
            for (int index = task.OptionCount; index < options.arraySize; index++)
                Assert.That(Kind(options.GetArrayElementAtIndex(index)), Is.EqualTo(ChallengeKind.None));

            var listRoot = (GameObject)data.FindProperty("listRoot").objectReferenceValue;
            var challengeRoot = (GameObject)data.FindProperty("challengeRoot").objectReferenceValue;
            Assert.That(listRoot.activeSelf, Is.True);
            Assert.That(challengeRoot.activeSelf, Is.False);
            var fill = (Image)data.FindProperty("meterFill").objectReferenceValue;
            Assert.That(fill.sprite, Is.Not.Null);
            Assert.That(fill.type, Is.EqualTo(Image.Type.Filled));
            Assert.That(fill.fillMethod, Is.EqualTo(Image.FillMethod.Horizontal));
            for (int index = 0; index < slots.arraySize; index++)
            {
                var slot = (TMP_Text)slots.GetArrayElementAtIndex(index).objectReferenceValue;
                foreach (char arrow in "↑↓←→")
                    Assert.That(slot.font.HasCharacter(arrow, true, false), Is.True, $"Slot {index}: {arrow}");
            }
        }

        private static SerializedProperty AssertAssignedArray(SerializedObject data, string name, int minimum)
        {
            var array = data.FindProperty(name);
            Assert.That(array.arraySize, Is.GreaterThanOrEqualTo(minimum), name);
            for (int index = 0; index < array.arraySize; index++)
                Assert.That(array.GetArrayElementAtIndex(index).objectReferenceValue, Is.Not.Null, $"{name}[{index}]");
            return array;
        }

        private static ChallengeKind Kind(SerializedProperty option) =>
            (ChallengeKind)option.FindPropertyRelative("kind").intValue;
    }
}
