#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Tasks;
using GameChangers.Tasks.Popups;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode
{
    public sealed class SoloGamepadPlayModeTests : InputTestFixture
    {
        private const string EvidenceFlag = "GameChangers.C05Evidence";

        private Keyboard keyboard;
        private Gamepad gamepad;
        private LocalPlayers players;
        private GameFlowController flow;
        private readonly Dictionary<string, int?> progress = new Dictionary<string, int?>();
        private readonly Dictionary<string, float?> bests = new Dictionary<string, float?>();

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            gamepad = InputSystem.AddDevice<Gamepad>();
            progress.Clear();
            bests.Clear();
        }

        public override void TearDown()
        {
            foreach (var entry in progress)
            {
                if (entry.Value.HasValue) PlayerPrefs.SetInt(entry.Key, entry.Value.Value);
                else PlayerPrefs.DeleteKey(entry.Key);
            }
            foreach (var entry in bests)
            {
                if (entry.Value.HasValue) PlayerPrefs.SetFloat(entry.Key, entry.Value.Value);
                else PlayerPrefs.DeleteKey(entry.Key);
            }
            if (progress.Count > 0) PlayerPrefs.Save();
            base.TearDown();
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplayScene()
        {
            Scene scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            var empty = SceneManager.CreateScene("SoloGamepadTestCleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator SinglePlayerReachesAnEndingUsingOnlyAGamepad()
        {
            yield return LoadMain();
            PadTap(GamepadButton.South);
            PadTap(GamepadButton.South); // confirm the highlighted student
            yield return WaitFor(() => flow.State == GameFlowState.Explore);
            InputReader p1 = players.First;
            Assert.That(players.Second, Is.Null);
            Assert.That(p1.UsesGamepad, Is.True);

            // Socket: timing bar.
            yield return Approach(p1, "Station_Socket");
            Assert.That(Prompt().text, Does.StartWith("A: "));
            yield return Evidence("p1-01-gamepad-world-prompt");
            PadTap(GamepadButton.South);
            var socket = Object.FindFirstObjectByType<ChallengePopup>();
            Assert.That(socket, Is.Not.Null);
            AssertGamepadHint(Reference<TMP_Text>(socket, "hint"));
            yield return Evidence("p1-02-gamepad-popup-hint");
            PadTap(GamepadButton.South);
            AssertGamepadHint(Reference<TMP_Text>(socket, "challengeHint"));
            var needle = Reference<RectTransform>(socket, "timingNeedle");
            var zone = Reference<RectTransform>(socket, "timingZone");
            yield return WaitFor(() => needle.anchorMin.x > zone.anchorMin.x + 0.02f && needle.anchorMin.x < zone.anchorMax.x - 0.02f);
            PadTap(GamepadButton.South);
            yield return WaitFor(() => !Host().IsOpen);

            // Server: key sequence on the d-pad.
            yield return Approach(p1, "Station_Server");
            PadTap(GamepadButton.South);
            var server = Object.FindFirstObjectByType<ChallengePopup>();
            PadTap(GamepadButton.South);
            AssertGamepadHint(Reference<TMP_Text>(server, "challengeHint"));
            using (var data = new SerializedObject(server))
            {
                var slots = data.FindProperty("sequenceSlots");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = (TMP_Text)slots.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (slot.gameObject.activeInHierarchy)
                        PadTap(PadArrow(slot.text));
                }
            }
            yield return WaitFor(() => !Host().IsOpen);

            // AC: hold A on the dial, a quick press locks the first zone.
            yield return Approach(p1, "Station_AC");
            PadTap(GamepadButton.South);
            yield return WaitFor(() => Object.FindFirstObjectByType<DialPopup>());
            var dial = Object.FindFirstObjectByType<DialPopup>();
            Assert.That(dial, Is.Not.Null);
            AssertGamepadHint(Reference<TMP_Text>(dial, "hint"));
            PadTap(GamepadButton.South);
            yield return WaitFor(() => !Host().IsOpen);
            Assert.That(GameContext.Run.AllTasksChosen, Is.True);

            // Door, confirm and ending.
            var door = Object.FindFirstObjectByType<SubmitDoor>();
            Place(p1, door.transform.position);
            yield return WaitFor(() => Prompt().gameObject.activeInHierarchy && Prompt().text == "A: " + door.PromptText);
            PadTap(GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.ConfirmSubmit));
            var dialog = Object.FindFirstObjectByType<GameChangers.UI.ConfirmDialog>();
            AssertGamepadHint(Reference<TMP_Text>(dialog, "hint"));
            PadTap(GamepadButton.DpadRight);
            PadTap(GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Ending));
            var ending = Object.FindFirstObjectByType<EndingScreen>();
            Assert.That(Reference<TMP_Text>(ending, "hint").text, Does.Contain("press A").IgnoreCase);
            Assert.That(Reference<TMP_Text>(ending, "progress").text, Does.Contain("Submitted in"),
                "The ending shows the run's submit time.");
            Assert.That(flow.RunSeconds, Is.GreaterThan(0f));
            yield return Evidence("p1-03-gamepad-ending");

            var previous = players;
            PadTap(GamepadButton.South);
            yield return WaitFor(() => !previous);
            yield return WaitFor(() => Object.FindFirstObjectByType<GameFlowController>()?.State == GameFlowState.Explore);
            players = Object.FindFirstObjectByType<LocalPlayers>();
            Assert.That(players.Second, Is.Null);
            Assert.That(players.First.UsesGamepad, Is.True, "A solo restart keeps P1 on the gamepad.");
        }

        [UnityTest]
        public IEnumerator SoloPromptsFollowTheLastUsedDevice()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            InputReader p1 = players.First;
            Assert.That(p1.UsesGamepad, Is.False);

            yield return Approach(p1, "Station_Socket");
            Assert.That(Prompt().text, Does.StartWith("E: "));
            Pad(new GamepadState { leftStick = Vector2.right * 0.6f });
            Pad(default);
            yield return WaitFor(() => p1.UsesGamepad);
            yield return WaitFor(() => Prompt().text.StartsWith("A: "));
            Tap(Key.LeftShift);
            yield return WaitFor(() => !p1.UsesGamepad);
            yield return WaitFor(() => Prompt().text.StartsWith("E: "));

            // A popup that is already open relabels its hint live.
            Station("Station_Socket").Interact(new InteractionContext(p1, p1.transform));
            var popup = Object.FindFirstObjectByType<ChallengePopup>();
            var hint = Reference<TMP_Text>(popup, "hint");
            Assert.That(hint.text, Does.Contain("E confirm").And.Contain("Esc back"));
            PadTap(GamepadButton.DpadDown);
            yield return WaitFor(() => hint.text.Contains("A confirm"));
            AssertGamepadHint(hint);
            Tap(Key.UpArrow);
            yield return WaitFor(() => hint.text.Contains("E confirm"));
            Assert.That(hint.text, Does.Contain("Esc back"));
            Tap(Key.Escape);
            yield return WaitFor(() => !Host().IsOpen);
        }

        private IEnumerator LoadMain()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            players = Object.FindFirstObjectByType<LocalPlayers>();
            flow = Object.FindFirstObjectByType<GameFlowController>();
            Assert.That(players, Is.Not.Null);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            foreach (var ending in GameContext.Config.AllEndings)
            {
                string key = "ending_found_" + ending.Id;
                progress[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
                string bestKey = "ending_best_" + ending.Id;
                bests[bestKey] = PlayerPrefs.HasKey(bestKey) ? PlayerPrefs.GetFloat(bestKey) : (float?)null;
            }
        }

        private static IEnumerator Approach(InputReader input, string station)
        {
            var target = Station(station);
            Place(input, target.transform.position);
            yield return WaitFor(() => Prompt().gameObject.activeInHierarchy && Prompt().text.EndsWith(": " + target.PromptText));
        }

        private static void AssertGamepadHint(TMP_Text hint)
        {
            Assert.That(hint.text, Does.Contain("A").Or.Contain("B"), hint.text);
            Assert.That(hint.text, Does.Not.Match(@"\bE\b").And.Not.Match(@"\bEsc\b"), hint.text);
        }

        private static TMP_Text Prompt() => Reference<TMP_Text>(Object.FindFirstObjectByType<InteractionPrompt>(), "label");
        private static TaskPopupHost Host() => Object.FindFirstObjectByType<TaskPopupHost>();
        private static TaskStation Station(string name) => GameObject.Find(name).GetComponent<TaskStation>();

        private static T Reference<T>(Object target, string name) where T : Object
        {
            using var data = new SerializedObject(target);
            return (T)data.FindProperty(name).objectReferenceValue;
        }

        private static void Place(InputReader input, Vector3 position)
        {
            input.transform.position = position;
            var body = input.GetComponent<Rigidbody2D>();
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        private static IEnumerator WaitFor(Func<bool> predicate, float timeoutSeconds = 5f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (!predicate() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(predicate(), Is.True, "Timed out waiting for the expected scene state.");
        }

        private static IEnumerator Evidence(string name)
        {
            if (!SessionState.GetBool(EvidenceFlag, false)) yield break;
            string project = Path.GetDirectoryName(Application.dataPath);
            string folder = Path.Combine(Path.GetDirectoryName(project), "Hackathon2026", "Logs", "C05-evidence");
            Directory.CreateDirectory(folder);
            yield return new WaitForEndOfFrame();
            var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), screenshot.EncodeToPNG());
            }
            finally { Object.Destroy(screenshot); }
        }

        private void Tap(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            InputSystem.Update();
            InputSystem.QueueStateEvent(keyboard, default(KeyboardState));
            InputSystem.Update();
        }

        private void PadTap(GamepadButton button)
        {
            Pad(new GamepadState().WithButton(button));
            Pad(default);
        }

        private void Pad(GamepadState state)
        {
            InputSystem.QueueStateEvent(gamepad, state);
            InputSystem.Update();
        }

        private static GamepadButton PadArrow(string arrow) => arrow switch
        {
            "↑" => GamepadButton.DpadUp,
            "↓" => GamepadButton.DpadDown,
            "←" => GamepadButton.DpadLeft,
            "→" => GamepadButton.DpadRight,
            _ => throw new ArgumentException(nameof(arrow))
        };
    }
}
#endif
