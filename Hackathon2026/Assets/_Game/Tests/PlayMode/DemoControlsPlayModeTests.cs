#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Core;
using GameChangers.Demo;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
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
    public sealed class DemoControlsPlayModeTests : InputTestFixture
    {
        private Keyboard keyboard;
        private Gamepad gamepad;
        private DemoControls demo;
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
            var empty = SceneManager.CreateScene("DemoControlsTestCleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator HoldingEscapeQuitsOnceAndATapDoesNothing()
        {
            yield return StartSolo();
            int quits = 0;
            demo.QuitConfirmed += () => quits++;
            var bar = Reference<GameObject>(demo, "quitRoot");

            Tap(Key.Escape);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(bar.activeSelf, Is.False, "A tap must not show the quit bar.");
            Assert.That(demo.QuitProgress, Is.Zero);

            LogAssert.Expect(LogType.Log, "Quit requested (ignored in the Editor)");
            Keys(new KeyboardState(Key.Escape));
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(bar.activeSelf, Is.True);
            Assert.That(demo.QuitProgress, Is.InRange(0.3f, 0.8f));
            yield return new WaitForSecondsRealtime(1.4f);
            Keys(default);
            Assert.That(quits, Is.EqualTo(1));
            Assert.That(bar.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator HoldingStartOnTheGamepadAlsoQuits()
        {
            yield return StartSolo();
            int quits = 0;
            demo.QuitConfirmed += () => quits++;

            // A gamepad player is already on the gamepad: any button moves the solo player there first.
            Pad(new GamepadState().WithButton(GamepadButton.DpadDown));
            Pad(default);
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(Object.FindFirstObjectByType<LocalPlayers>().First.UsesGamepad, Is.True);
            Pad(new GamepadState().WithButton(GamepadButton.Start));
            LogAssert.Expect(LogType.Log, "Quit requested (ignored in the Editor)");
            yield return new WaitForSecondsRealtime(2.4f);
            Pad(default);
            Assert.That(quits, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator CtrlShiftF9ResetsFoundEndingsAndShowsAToast()
        {
            yield return StartSolo();
            var all = GameContext.Config.AllEndings;
            EndingProgress.MarkFound(all.First());
            Assert.That(EndingProgress.FoundCount(all), Is.GreaterThan(0));
            var toast = Reference<TMP_Text>(demo, "toast");

            Keys(new KeyboardState(Key.LeftCtrl, Key.LeftShift));
            Keys(new KeyboardState(Key.LeftCtrl, Key.LeftShift, Key.F9));
            Keys(default);
            Assert.That(EndingProgress.FoundCount(all), Is.Zero);
            Assert.That(toast.gameObject.activeSelf, Is.True);
            Assert.That(toast.text, Does.Contain("reset"));
            yield return new WaitForSecondsRealtime(2.3f);
            Assert.That(toast.gameObject.activeSelf, Is.False);
        }

        private IEnumerator StartSolo()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            foreach (var ending in GameContext.Config.AllEndings)
            {
                string key = "ending_found_" + ending.Id;
                progress[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
                string bestKey = "ending_best_" + ending.Id;
                bests[bestKey] = PlayerPrefs.HasKey(bestKey) ? PlayerPrefs.GetFloat(bestKey) : (float?)null;
            }
            demo = Object.FindFirstObjectByType<DemoControls>();
            Assert.That(demo, Is.Not.Null, "Main needs a DemoControls component.");
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            Assert.That(Object.FindFirstObjectByType<GameFlowController>().State, Is.EqualTo(GameFlowState.Explore));
        }

        private static T Reference<T>(Object target, string name) where T : Object
        {
            using var data = new SerializedObject(target);
            return (T)data.FindProperty(name).objectReferenceValue;
        }

        private void Tap(Key key)
        {
            Keys(new KeyboardState(key));
            Keys(default);
        }

        private void Keys(KeyboardState state)
        {
            InputSystem.QueueStateEvent(keyboard, state);
            InputSystem.Update();
        }

        private void Pad(GamepadState state)
        {
            InputSystem.QueueStateEvent(gamepad, state);
            InputSystem.Update();
        }
    }
}
#endif
