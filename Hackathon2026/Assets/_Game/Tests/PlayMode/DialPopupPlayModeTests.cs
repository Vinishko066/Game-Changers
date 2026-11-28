#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using GameChangers.Input;
using GameChangers.Model;
using GameChangers.Tasks.Popups;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace GameChangers.Tests.PlayMode
{
    public sealed class DialPopupPlayModeTests : InputTestFixture
    {
        private GameObject player;
        private GameObject canvas;
        private InputReader input;
        private Keyboard keyboard;
        private TaskDefinition task;
        private TaskDefinition temporaryTask;
        private DialPopup popup;
        private Image fill;
        private TMP_Text[] labels;
        private RectTransform[] highlights;
        private readonly List<int> completed = new List<int>();
        private int cancelled;

        public override void Setup()
        {
            base.Setup();
            completed.Clear();
            cancelled = 0;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            player = new GameObject("Dial Test Player");
            player.SetActive(false);
            var playerInput = player.AddComponent<PlayerInput>();
            playerInput.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Game/Input/GameControls.inputactions");
            playerInput.defaultActionMap = "Player";
            playerInput.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
            input = player.AddComponent<InputReader>();
            player.SetActive(true);
            input.SetMode(InputMode.UI);

            task = AssetDatabase.LoadAssetAtPath<TaskDefinition>("Assets/_Game/Data/Tasks/SetTemperature.asset");
            Assert.That(task.PopupPrefab, Is.TypeOf<DialPopup>());
            canvas = new GameObject("Dial Test Canvas", typeof(Canvas));
            popup = (DialPopup)Object.Instantiate(task.PopupPrefab, canvas.transform);
            popup.Completed += completed.Add;
            popup.Cancelled += () => cancelled++;
            using var data = new SerializedObject(popup);
            fill = (Image)data.FindProperty("gaugeFill").objectReferenceValue;
            labels = ReadArray<TMP_Text>(data, "zoneLabels");
            highlights = ReadArray<RectTransform>(data, "highlights");
        }

        public override void TearDown()
        {
            try
            {
                if (canvas) Object.DestroyImmediate(canvas);
                if (player) Object.DestroyImmediate(player);
                if (temporaryTask) Object.DestroyImmediate(temporaryTask);
            }
            finally
            {
                base.TearDown();
            }
        }

        [Test]
        public void InputReaderReportsSubmitHeldAndOneRelease()
        {
            int presses = 0;
            int releases = 0;
            input.SubmitPressed += () => presses++;
            input.SubmitReleased += () => releases++;
            Assert.That(input.SubmitHeld, Is.False);
            SetKeys(Key.E);
            Assert.That(input.SubmitHeld, Is.True);
            Assert.That(presses, Is.EqualTo(1));
            SetKeys();
            Assert.That(input.SubmitHeld, Is.False);
            Assert.That(releases, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator QuickTapSetsColdAndFurtherInputDoesNothing()
        {
            popup.Begin(task, null, input);
            SetKeys(Key.E);
            Assert.That(highlights[0].gameObject.activeSelf, Is.True);
            SetKeys();
            yield return WaitForCompletion();
            SetKeys(Key.E);
            SetKeys(Key.Escape);
            SetKeys();
            Assert.That(completed, Is.EqualTo(new[] { 0 }));
            Assert.That(cancelled, Is.Zero);
        }

        [UnityTest]
        public IEnumerator MidHoldSetsOff()
        {
            popup.Begin(task, null, input);
            SetKeys(Key.E);
            yield return new WaitForSecondsRealtime(1.25f);
            Assert.That(highlights[1].gameObject.activeSelf, Is.True);
            SetKeys();
            yield return WaitForCompletion();
            Assert.That(completed, Is.EqualTo(new[] { 2 }));
        }

        [UnityTest]
        public IEnumerator LongHoldClampsAndSetsHot()
        {
            popup.Begin(task, null, input);
            SetKeys(Key.E);
            yield return new WaitForSecondsRealtime(2.65f);
            Assert.That(fill.fillAmount, Is.EqualTo(1f));
            Assert.That(highlights[2].gameObject.activeSelf, Is.True);
            SetKeys();
            yield return WaitForCompletion();
            Assert.That(completed, Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void ReleasingSubmitHeldBeforeBeginLeavesDialIdle()
        {
            SetKeys(Key.E);
            Assert.That(input.SubmitHeld, Is.True);
            popup.Begin(task, 2, input);
            SetKeys();
            Assert.That(fill.fillAmount, Is.Zero);
            Assert.That(labels[1].text, Is.EqualTo("Off (current)"));
            Assert.That(highlights[0].gameObject.activeSelf, Is.False);
            Assert.That(completed, Is.Empty);
            Assert.That(cancelled, Is.Zero);
        }

        [UnityTest]
        public IEnumerator EscapeAbortsChargingThenCancelsWhileIdle()
        {
            popup.Begin(task, null, input);
            SetKeys(Key.E);
            yield return new WaitForSecondsRealtime(0.15f);
            Assert.That(fill.fillAmount, Is.GreaterThan(0));
            SetKeys(Key.E, Key.Escape);
            Assert.That(fill.fillAmount, Is.Zero);
            Assert.That(cancelled, Is.Zero);
            SetKeys();
            Assert.That(completed, Is.Empty);
            SetKeys(Key.Escape);
            SetKeys();
            Assert.That(cancelled, Is.EqualTo(1));
            Assert.That(completed, Is.Empty);
        }

        [TestCase(2)]
        [TestCase(6)]
        public void RendersEqualZonesInConfiguredOptionOrder(int count)
        {
            temporaryTask = ScriptableObject.CreateInstance<TaskDefinition>();
            using var taskData = new SerializedObject(temporaryTask);
            var options = taskData.FindProperty("optionLabels");
            options.arraySize = count;
            for (int i = 0; i < count; i++)
                options.GetArrayElementAtIndex(i).stringValue = $"Option {i}";
            taskData.ApplyModifiedPropertiesWithoutUndo();
            using var popupData = new SerializedObject(popup);
            var map = popupData.FindProperty("zoneOptions");
            map.arraySize = count;
            for (int i = 0; i < count; i++)
                map.GetArrayElementAtIndex(i).intValue = count - i - 1;
            popupData.ApplyModifiedPropertiesWithoutUndo();

            popup.Begin(temporaryTask, null, input);
            for (int i = 0; i < labels.Length; i++)
            {
                Assert.That(labels[i].gameObject.activeSelf, Is.EqualTo(i < count));
                if (i >= count)
                    continue;
                Assert.That(labels[i].text, Is.EqualTo($"Option {count - i - 1}"));
                Assert.That(labels[i].rectTransform.anchorMin.x, Is.EqualTo((float)i / count));
                Assert.That(labels[i].rectTransform.anchorMax.x, Is.EqualTo((float)(i + 1) / count));
            }
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private IEnumerator WaitForCompletion()
        {
            float deadline = Time.realtimeSinceStartup + 2f;
            while (completed.Count == 0 && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(completed.Count, Is.EqualTo(1));
        }

        private static T[] ReadArray<T>(SerializedObject data, string name) where T : Object
        {
            var property = data.FindProperty(name);
            var values = new T[property.arraySize];
            for (int i = 0; i < values.Length; i++)
                values[i] = (T)property.GetArrayElementAtIndex(i).objectReferenceValue;
            return values;
        }
    }
}
#endif
