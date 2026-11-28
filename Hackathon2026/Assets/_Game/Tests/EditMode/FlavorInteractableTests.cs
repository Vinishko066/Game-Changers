using System.Collections.Generic;
using System.Reflection;
using GameChangers.Core;
using GameChangers.Interaction;
using GameChangers.TimeTravel;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GameChangers.Tests.EditMode
{
    public sealed class FlavorInteractableTests
    {
        [TestCase(false, "third")]
        [TestCase(true, "first")]
        public void InteractAdvancesLinesAndAppliesLoopSetting(bool loop, string fourthLine)
        {
            int layer = LayerMask.NameToLayer("Interactable");
            Assert.That(layer, Is.GreaterThanOrEqualTo(0));
            var owner = new GameObject("Flavor test") { layer = layer };
            owner.SetActive(false);
            owner.AddComponent<BoxCollider2D>().isTrigger = true;
            var flavor = owner.AddComponent<FlavorInteractable>();
            var lines = new List<string>();
            void RecordLine(Interactable source, string line)
            {
                Assert.That(source, Is.SameAs(flavor));
                lines.Add(line);
            }

            GameEvents.FlavorLineShown += RecordLine;
            try
            {
                using var fields = new SerializedObject(flavor);
                var serializedLines = fields.FindProperty("lines");
                serializedLines.arraySize = 3;
                serializedLines.GetArrayElementAtIndex(0).stringValue = "first";
                serializedLines.GetArrayElementAtIndex(1).stringValue = "second";
                serializedLines.GetArrayElementAtIndex(2).stringValue = "third";
                fields.FindProperty("loop").boolValue = loop;
                fields.ApplyModifiedPropertiesWithoutUndo();
                typeof(FlavorInteractable).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(flavor, null);

                Assert.That(flavor.enabled, Is.True);
                Assert.That(flavor.CanInteract(TimeLayer.Now), Is.True);
                Assert.That(flavor.CanInteract(TimeLayer.Future), Is.False);
                for (int i = 0; i < 4; i++)
                    flavor.Interact(default);

                Assert.That(lines, Is.EqualTo(new[] { "first", "second", "third", fourthLine }));
            }
            finally
            {
                GameEvents.FlavorLineShown -= RecordLine;
                Object.DestroyImmediate(owner);
            }
        }
    }
}
