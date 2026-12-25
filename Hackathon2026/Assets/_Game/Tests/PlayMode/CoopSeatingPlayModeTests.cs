#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode
{
    // Which devices the two co-op players may take: any two gamepads, one shared keyboard, or one of each.
    public sealed class CoopSeatingPlayModeTests : InputTestFixture
    {
        private Keyboard keyboard;
        private LocalPlayers players;
        private GameFlowController flow;

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplayScene()
        {
            Scene scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("CoopSeatingTestCleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TwoPlayersShareOneKeyboardAndKeepTheirSidesAfterARestart()
        {
            yield return LoadMain();
            Tap(Key.DownArrow);
            Tap(Key.E);
            Assert.That(VisibleText("Enter on the keyboard"), Is.True);
            Tap(Key.E);
            Assert.That(players.IsCoop, Is.False, "P1's own key must not seat P2.");
            Tap(Key.Enter);
            AssertLayouts(ControlLayout.KeyboardLeft, ControlLayout.KeyboardRight);
            Assert.That(VisibleText("P1: A/D choose, E confirm    P2: ←/→ choose, Enter confirm"), Is.True);
            yield return null;

            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro), "E confirms P1 only.");
            Tap(Key.Enter);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            AssertSidesMoveSeparately();

            players.PreserveForRestart();
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            Find();
            Assert.That(players.RestoreCoop(), Is.True);
            AssertLayouts(ControlLayout.KeyboardLeft, ControlLayout.KeyboardRight);
        }

        [UnityTest]
        public IEnumerator EnterSeatsP1OnTheRightSide()
        {
            yield return LoadMain();
            Tap(Key.DownArrow);
            Tap(Key.Enter);
            Tap(Key.Space);
            AssertLayouts(ControlLayout.KeyboardRight, ControlLayout.KeyboardLeft);
        }

        [UnityTest]
        public IEnumerator EachSideGoesBackWithItsOwnKeyAndTheMenuWorksAgain([Values(Key.Escape, Key.Backspace)] Key back)
        {
            yield return LoadMain();
            Tap(Key.DownArrow);
            Tap(Key.E);
            Tap(Key.Enter);
            Assert.That(players.IsCoop, Is.True);
            yield return null;

            Tap(back);
            Assert.That(Object.FindFirstObjectByType<CharacterSelectScreen>().IsOpen, Is.False);
            Assert.That(players.IsCoop, Is.False);
            Assert.That(players.First.Layout, Is.EqualTo(ControlLayout.Keyboard));
            yield return null;

            Tap(Key.Enter); // Co-op is still selected
            Tap(Key.E);
            AssertLayouts(ControlLayout.KeyboardRight, ControlLayout.KeyboardLeft);
        }

        [UnityTest]
        public IEnumerator TwoGamepadsPlayWithoutTheKeyboard()
        {
            var one = InputSystem.AddDevice<Gamepad>();
            var two = InputSystem.AddDevice<Gamepad>();
            yield return LoadMain();
            PadTap(one, GamepadButton.DpadDown);
            PadTap(one, GamepadButton.South);
            Assert.That(VisibleText("press A on another controller"), Is.True);
            PadTap(one, GamepadButton.South);
            Assert.That(players.IsCoop, Is.False, "One gamepad must not seat both players.");
            PadTap(two, GamepadButton.South);
            AssertLayouts(ControlLayout.Gamepad, ControlLayout.Gamepad);
            yield return null;

            PadTap(one, GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            PadTap(two, GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));

            Pad(one, new GamepadState { leftStick = Vector2.left });
            Assert.That(players.First.Move.x, Is.LessThan(-0.5f));
            Assert.That(players.Second.Move, Is.EqualTo(Vector2.zero));
            Pad(one, default);
            Pad(two, new GamepadState { leftStick = Vector2.right });
            Assert.That(players.First.Move, Is.EqualTo(Vector2.zero));
            Assert.That(players.Second.Move.x, Is.GreaterThan(0.5f));
            Pad(two, default);

            InputSystem.RemoveDevice(one);
            Assert.That(players.ConnectionMessage, Does.Contain("P1 controller disconnected"));
            InputSystem.AddDevice(one);
            Assert.That(players.ConnectionMessage, Is.Empty);
        }

        [UnityTest]
        public IEnumerator GamepadP1AndKeyboardP2GetTheWholeKeyboard()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            yield return LoadMain();
            PadTap(pad, GamepadButton.DpadDown);
            PadTap(pad, GamepadButton.South);
            Tap(Key.E);
            AssertLayouts(ControlLayout.Gamepad, ControlLayout.Keyboard);
            yield return null;
            PadTap(pad, GamepadButton.South);
            Tap(Key.Enter);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            foreach (var key in new[] { Key.D, Key.RightArrow })
            {
                Press(new KeyboardState(key));
                Assert.That(players.Second.Move.x, Is.GreaterThan(0.5f), key.ToString());
                Assert.That(players.First.Move, Is.EqualTo(Vector2.zero));
                Press(default);
            }
        }

        [UnityTest]
        public IEnumerator AMouseClickOnCoopSeatsNobody()
        {
            yield return LoadMain();
            Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None)
                .Single(button => button.isActiveAndEnabled && button.GetComponentInChildren<TMP_Text>().text.Contains("Co-op"))
                .onClick.Invoke();
            Assert.That(VisibleText("Player 1: press"), Is.True);
            Tap(Key.E);
            Assert.That(VisibleText("Player 2: press"), Is.True);
            Tap(Key.Enter);
            AssertLayouts(ControlLayout.KeyboardLeft, ControlLayout.KeyboardRight);
        }

        private void AssertSidesMoveSeparately()
        {
            Press(new KeyboardState(Key.A));
            Assert.That(players.First.Move.x, Is.LessThan(-0.5f));
            Assert.That(players.Second.Move, Is.EqualTo(Vector2.zero));
            Press(new KeyboardState(Key.A, Key.RightArrow));
            Assert.That(players.First.Move.x, Is.LessThan(-0.5f));
            Assert.That(players.Second.Move.x, Is.GreaterThan(0.5f));
            Press(default);
        }

        private void AssertLayouts(ControlLayout first, ControlLayout second)
        {
            Assert.That(players.IsCoop, Is.True);
            Assert.That(players.First.Layout, Is.EqualTo(first));
            Assert.That(players.Second.Layout, Is.EqualTo(second));
        }

        private IEnumerator LoadMain()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            Find();
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
        }

        private void Find()
        {
            players = Object.FindFirstObjectByType<LocalPlayers>();
            flow = Object.FindFirstObjectByType<GameFlowController>();
        }

        private static bool VisibleText(string text) => Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)
            .Any(label => label.isActiveAndEnabled && label.text.Contains(text));

        private void Tap(Key key)
        {
            Press(new KeyboardState(key));
            Press(default);
        }

        private void Press(KeyboardState state)
        {
            InputSystem.QueueStateEvent(keyboard, state);
            InputSystem.Update();
        }

        private static void PadTap(Gamepad pad, GamepadButton button)
        {
            Pad(pad, new GamepadState().WithButton(button));
            Pad(pad, default);
        }

        private static void Pad(Gamepad pad, GamepadState state)
        {
            InputSystem.QueueStateEvent(pad, state);
            InputSystem.Update();
        }
    }
}
#endif