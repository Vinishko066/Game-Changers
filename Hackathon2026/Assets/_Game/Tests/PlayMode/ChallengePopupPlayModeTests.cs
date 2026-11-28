#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public sealed class ChallengePopupPlayModeTests : InputTestFixture
    {
        private GameObject player;
        private GameObject canvas;
        private Keyboard keyboard;
        private InputReader input;
        private ChallengePopup popup;
        private TaskDefinition task;
        private GameObject listRoot;
        private GameObject challengeRoot;
        private Image fill;
        private TMP_Text[] slots;
        private Color pendingColor;
        private Color correctColor;
        private Color wrongColor;
        private RectTransform timingNeedle;
        private RectTransform timingZone;
        private Graphic timingFlash;
        private readonly List<int> completed = new List<int>();
        private int cancelled;

        public override void Setup()
        {
            base.Setup();
            completed.Clear();
            cancelled = 0;
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Game/Input/GameControls.inputactions");
            Assert.That(actions, Is.Not.Null);
            player = new GameObject("Challenge Test Player");
            player.SetActive(false);
            var playerInput = player.AddComponent<PlayerInput>();
            playerInput.actions = actions;
            playerInput.defaultActionMap = "Player";
            playerInput.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
            input = player.AddComponent<InputReader>();
            player.SetActive(true);
            input.SetMode(InputMode.UI);
            Assert.That(input.Mode, Is.EqualTo(InputMode.UI));

            canvas = new GameObject("Challenge Test Canvas", typeof(Canvas));
            CreatePopup("BuildProject");
        }

        private void CreatePopup(string taskName)
        {
            if (popup) Object.DestroyImmediate(popup.gameObject);
            task = AssetDatabase.LoadAssetAtPath<TaskDefinition>($"Assets/_Game/Data/Tasks/{taskName}.asset");
            Assert.That(task, Is.Not.Null);
            Assert.That(task.PopupPrefab, Is.TypeOf<ChallengePopup>());
            popup = (ChallengePopup)Object.Instantiate(task.PopupPrefab, canvas.transform);
            popup.Completed += completed.Add;
            popup.Cancelled += () => cancelled++;

            using var data = new SerializedObject(popup);
            listRoot = (GameObject)data.FindProperty("listRoot").objectReferenceValue;
            challengeRoot = (GameObject)data.FindProperty("challengeRoot").objectReferenceValue;
            fill = (Image)data.FindProperty("meterFill").objectReferenceValue;
            var serializedSlots = data.FindProperty("sequenceSlots");
            slots = new TMP_Text[serializedSlots.arraySize];
            for (int index = 0; index < slots.Length; index++)
                slots[index] = (TMP_Text)serializedSlots.GetArrayElementAtIndex(index).objectReferenceValue;
            pendingColor = data.FindProperty("pendingColor").colorValue;
            correctColor = data.FindProperty("correctColor").colorValue;
            wrongColor = data.FindProperty("wrongColor").colorValue;
            timingNeedle = (RectTransform)data.FindProperty("timingNeedle").objectReferenceValue;
            timingZone = (RectTransform)data.FindProperty("timingZone").objectReferenceValue;
            timingFlash = (Graphic)data.FindProperty("timingFlash").objectReferenceValue;
        }

        public override void TearDown()
        {
            try
            {
                if (canvas) Object.DestroyImmediate(canvas);
                if (player) Object.DestroyImmediate(player);
            }
            finally
            {
                base.TearDown();
            }
        }

        [UnityTest]
        public IEnumerator MashAtEightPressesPerSecondCompletesOptionOne()
        {
            StartMash();
            float deadline = Time.realtimeSinceStartup + 6f;
            while (completed.Count == 0 && Time.realtimeSinceStartup < deadline)
            {
                Tap(Key.E);
                yield return new WaitForSecondsRealtime(0.125f);
            }

            Assert.That(completed, Is.EqualTo(new[] { 1 }));
            Assert.That(fill.fillAmount, Is.EqualTo(1f));
            Assert.That(cancelled, Is.Zero);
        }

        [UnityTest]
        public IEnumerator MashWithoutInputDrainsAndNeverCompletes()
        {
            StartMash();
            Tap(Key.E);
            Tap(Key.E);
            Tap(Key.E);
            Assert.That(fill.fillAmount, Is.GreaterThan(0f));

            yield return WaitUntil(() => fill.fillAmount == 0f);

            Assert.That(completed, Is.Empty);
            Assert.That(cancelled, Is.Zero);
            Assert.That(challengeRoot.activeSelf, Is.True);
        }

        [Test]
        public void ConfirmingMashDoesNotFillTheMeter()
        {
            StartMash();
            Assert.That(fill.fillAmount, Is.Zero);
            Tap(Key.E);
            Assert.That(fill.fillAmount, Is.EqualTo(0.08f));
        }

        [UnityTest]
        public IEnumerator ArrowSequenceCompletesOptionZeroAndFurtherInputDoesNothing()
        {
            string[] arrows = StartSequence();
            foreach (string arrow in arrows)
                Tap(KeyFor(arrow));
            yield return WaitUntil(() => completed.Count != 0);

            Tap(Key.E);
            Tap(Key.UpArrow);
            Tap(Key.Escape);
            Assert.That(completed, Is.EqualTo(new[] { 0 }));
            Assert.That(cancelled, Is.Zero);
        }

        [UnityTest]
        public IEnumerator WrongKeyFlashesRedAndRestartsSameSequenceWhileDiagonalIsIgnored()
        {
            string[] arrows = StartSequence();
            Tap(KeyFor(arrows[0]));
            Assert.That(slots[0].color, Is.EqualTo(correctColor));

            Tap(Key.W, Key.D);
            Assert.That(slots[0].color, Is.EqualTo(correctColor));
            Assert.That(slots.Skip(1).Take(arrows.Length - 1).All(slot => slot.color == pendingColor), Is.True);

            Tap(arrows[1] == "↑" ? Key.DownArrow : Key.UpArrow);
            Assert.That(slots.Take(arrows.Length).All(slot => slot.color == wrongColor), Is.True);
            Tap(KeyFor(arrows[0]));
            Assert.That(slots.Take(arrows.Length).All(slot => slot.color == wrongColor), Is.True);
            yield return WaitUntil(() => slots.Take(arrows.Length).All(slot => slot.color == pendingColor));
            Assert.That(VisibleArrows(), Is.EqualTo(arrows));

            foreach (string arrow in arrows)
                Tap(KeyFor(arrow));
            yield return WaitUntil(() => completed.Count != 0);
            Assert.That(completed, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void EscapeReturnsToListThenCancelsWithoutCompleting()
        {
            StartMash();
            Tap(Key.Escape);
            Assert.That(listRoot.activeSelf, Is.True);
            Assert.That(challengeRoot.activeSelf, Is.False);
            Assert.That(completed, Is.Empty);
            Assert.That(cancelled, Is.Zero);

            Tap(Key.E);
            Assert.That(challengeRoot.activeSelf, Is.True, "Returning to the list retains the selected mash option.");
            Assert.That(fill.fillAmount, Is.Zero);
            Tap(Key.Escape);
            Tap(Key.Escape);
            Assert.That(cancelled, Is.EqualTo(1));
            Assert.That(completed, Is.Empty);
        }

        [UnityTest]
        public IEnumerator EscapeDuringSuccessDelayIsIgnored()
        {
            string[] arrows = StartSequence();
            foreach (string arrow in arrows)
                Tap(KeyFor(arrow));

            Assert.That(completed, Is.Empty);
            Tap(Key.Escape);
            Assert.That(challengeRoot.activeSelf, Is.True);
            Assert.That(cancelled, Is.Zero);
            yield return WaitUntil(() => completed.Count != 0);
            Assert.That(completed, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void CurrentChoiceCompletesImmediatelyWithoutShowingChallenge()
        {
            popup.Begin(task, 1, input);
            Tap(Key.E);
            Assert.That(completed, Is.EqualTo(new[] { 1 }));
            Assert.That(challengeRoot.activeSelf, Is.False);
            Assert.That(cancelled, Is.Zero);
        }

        [UnityTest]
        public IEnumerator TimingConfirmationDoesNotAttemptAndAHitCompletesSelectedSocket()
        {
            StartTiming(2);
            Assert.That(timingNeedle.anchorMin.x, Is.Zero);
            Assert.That(timingFlash.gameObject.activeSelf, Is.False);
            Assert.That(completed, Is.Empty);
            yield return HitTimingZone();
            Assert.That(completed, Is.EqualTo(new[] { 2 }));
        }

        [UnityTest]
        public IEnumerator TimingMissFlashesResetsAndCanBeRetried()
        {
            StartTiming(1);
            yield return WaitUntil(() => timingNeedle.anchorMin.x > 0.02f);
            Assert.That(timingNeedle.anchorMin.x, Is.LessThan(timingZone.anchorMin.x));
            Tap(Key.E);
            Assert.That(timingFlash.gameObject.activeSelf, Is.True);
            Assert.That(timingNeedle.anchorMin.x, Is.Zero);
            Assert.That(completed, Is.Empty);
            Assert.That(cancelled, Is.Zero);
            yield return WaitUntil(() => !timingFlash.gameObject.activeSelf);
            yield return HitTimingZone();
            Assert.That(completed, Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void TimingEscapeReturnsToListThenCancels()
        {
            StartTiming(0);
            Tap(Key.Escape);
            Assert.That(listRoot.activeSelf, Is.True);
            Assert.That(challengeRoot.activeSelf, Is.False);
            Assert.That(cancelled, Is.Zero);
            Tap(Key.Escape);
            Assert.That(cancelled, Is.EqualTo(1));
            Assert.That(completed, Is.Empty);
        }

        [Test]
        public void TimingCurrentChoiceCompletesWithoutShowingBar()
        {
            CreatePopup("ChargeLaptops");
            popup.Begin(task, 1, input);
            Tap(Key.E);
            Assert.That(completed, Is.EqualTo(new[] { 1 }));
            Assert.That(challengeRoot.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator SinglePlayerSequenceStaysUntimedPastTheConfiguredLimit()
        {
            using var data = new SerializedObject(popup);
            data.FindProperty("optionChallenges").GetArrayElementAtIndex(0)
                .FindPropertyRelative("coopTimeLimitSeconds").floatValue = 0.2f;
            data.ApplyModifiedPropertiesWithoutUndo();
            var countdown = (ChallengeCountdown)data.FindProperty("countdown").objectReferenceValue;
            string[] original = StartSequence();
            yield return new WaitForSecondsRealtime(0.9f);
            Assert.That(countdown.gameObject.activeSelf, Is.False);
            Assert.That(VisibleArrows(), Is.EqualTo(original));
            Assert.That(completed, Is.Empty);
        }

        private void StartTiming(int option)
        {
            CreatePopup("ChargeLaptops");
            popup.Begin(task, null, input);
            for (int i = 0; i < option; i++)
                Tap(Key.DownArrow);
            Tap(Key.E);
            Assert.That(challengeRoot.activeSelf, Is.True);
            Assert.That(timingNeedle.gameObject.activeInHierarchy, Is.True);
        }

        private IEnumerator HitTimingZone()
        {
            yield return WaitUntil(() =>
                timingNeedle.anchorMin.x >= timingZone.anchorMin.x + 0.02f &&
                timingNeedle.anchorMin.x <= timingZone.anchorMax.x - 0.02f);
            Tap(Key.E);
            yield return WaitUntil(() => completed.Count != 0);
        }

        private void StartMash()
        {
            popup.Begin(task, null, input);
            Tap(Key.DownArrow);
            Tap(Key.E);
            Assert.That(challengeRoot.activeSelf, Is.True);
            Assert.That(fill.gameObject.activeInHierarchy, Is.True);
        }

        private string[] StartSequence()
        {
            popup.Begin(task, null, input);
            Tap(Key.E);
            Assert.That(challengeRoot.activeSelf, Is.True);
            string[] arrows = VisibleArrows();
            Assert.That(arrows, Has.Length.EqualTo(5));
            return arrows;
        }

        private string[] VisibleArrows() =>
            slots.Where(slot => slot.gameObject.activeInHierarchy).Select(slot => slot.text).ToArray();

        private void Tap(params Key[] keys)
        {
            // InputTestFixture's button helpers defer updates in coroutine tests.
            SetKeyboard(keys);
            SetKeyboard();
        }

        private void SetKeyboard(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private static IEnumerator WaitUntil(System.Func<bool> predicate)
        {
            float deadline = Time.realtimeSinceStartup + 2f;
            while (!predicate() && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(predicate(), Is.True, "Timed out waiting for the popup.");
        }

        private static Key KeyFor(string arrow) => arrow switch
        {
            "↑" => Key.UpArrow,
            "↓" => Key.DownArrow,
            "←" => Key.LeftArrow,
            "→" => Key.RightArrow,
            _ => throw new System.ArgumentException($"Unexpected arrow: {arrow}", nameof(arrow))
        };
    }
}
#endif
