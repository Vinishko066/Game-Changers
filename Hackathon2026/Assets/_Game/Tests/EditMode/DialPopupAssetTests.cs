using GameChangers.Model;
using GameChangers.Tasks.Challenges;
using GameChangers.Tasks.Popups;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Tests.EditMode
{
    public sealed class DialPopupAssetTests
    {
        [Test]
        public void SetTemperaturePointsToFullyAssignedDialPrefab()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Popups/AcDialPopup.prefab");
            Assert.That(root, Is.Not.Null);
            var dial = root.GetComponent<DialPopup>();
            Assert.That(dial, Is.Not.Null);
            Assert.That(root.GetComponent<ChoiceListPopup>(), Is.Null);
            var task = AssetDatabase.LoadAssetAtPath<TaskDefinition>("Assets/_Game/Data/Tasks/SetTemperature.asset");
            Assert.That(task, Is.Not.Null);
            Assert.That(task.PopupPrefab, Is.EqualTo(dial));

            using var data = new SerializedObject(dial);
            foreach (string name in new[] { "title", "hint", "gaugeFill", "needle" })
                Assert.That(data.FindProperty(name).objectReferenceValue, Is.Not.Null, name);
            foreach (string name in new[] { "zoneLabels", "highlights" })
            {
                var array = data.FindProperty(name);
                Assert.That(array.arraySize, Is.EqualTo(TaskDefinition.MaxOptions), name);
                for (int i = 0; i < array.arraySize; i++)
                    Assert.That(array.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.Null, $"{name}[{i}]");
            }
            var fill = (Image)data.FindProperty("gaugeFill").objectReferenceValue;
            Assert.That(fill.sprite, Is.Not.Null);
            Assert.That(fill.type, Is.EqualTo(Image.Type.Filled));
            Assert.That(fill.fillMethod, Is.EqualTo(Image.FillMethod.Horizontal));
            Assert.That(data.FindProperty("chargeSeconds").floatValue, Is.EqualTo(2.5f));
            Assert.That(data.FindProperty("coopTimeLimitSeconds").floatValue, Is.EqualTo(8f));
            var helper = data.FindProperty("helper");
            Assert.That(helper.FindPropertyRelative("kind").intValue, Is.EqualTo((int)ChallengeKind.HoldBalance));
            Assert.That(helper.FindPropertyRelative("timeLimitSeconds").floatValue, Is.EqualTo(10f));
            Assert.That(helper.FindPropertyRelative("balanceZoneHeight").floatValue, Is.EqualTo(0.28f));
        }

        [Test]
        public void DialZonesMapToActualColdOffHotTaskLabels()
        {
            var task = AssetDatabase.LoadAssetAtPath<TaskDefinition>("Assets/_Game/Data/Tasks/SetTemperature.asset");
            Assert.That(task, Is.Not.Null);
            Assert.That(task.PopupPrefab, Is.TypeOf<DialPopup>());
            using var data = new SerializedObject(task.PopupPrefab);
            var map = data.FindProperty("zoneOptions");
            int[] options = { 0, 2, 1 };
            string[] labels = { "Cold", "Off", "Hot" };
            Assert.That(map.arraySize, Is.EqualTo(task.OptionCount));
            Assert.That(map.arraySize, Is.EqualTo(options.Length));
            for (int i = 0; i < map.arraySize; i++)
            {
                int actual = map.GetArrayElementAtIndex(i).intValue;
                Assert.That(actual, Is.EqualTo(options[i]));
                Assert.That(task.GetOptionLabel(actual), Is.EqualTo(labels[i]));
            }
        }
    }
}
