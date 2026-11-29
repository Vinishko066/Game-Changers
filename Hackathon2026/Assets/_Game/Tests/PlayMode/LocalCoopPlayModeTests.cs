#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Tasks;
using GameChangers.Tasks.Popups;
using GameChangers.TimeTravel;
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
    public sealed class LocalCoopPlayModeTests : InputTestFixture
    {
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
            gamepad = null;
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
            var empty = SceneManager.CreateScene("CoopTestCleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator CoopJoinsMovesUsesSeparatePopupsTravelsAndRestartsAfterEnding()
        {
            yield return LoadMain();
            SetHelperRequirement(false);
            yield return Evidence("p1-01-menu");
            Tap(Key.DownArrow);
            Tap(Key.E);
            Assert.That(VisibleText("Connect a controller"), Is.True);
            yield return Evidence("p1-02-connect-controller");
            gamepad = InputSystem.AddDevice<Gamepad>();
            yield return WaitFor(() => VisibleText("Player 2: press A on a controller"));
            PadTap(GamepadButton.South);
            Tap(Key.E);
            PadTap(GamepadButton.South); // both pick a student
            yield return WaitFor(() => players.Second && flow.State == GameFlowState.Explore);
            InputReader p1 = players.First;
            InputReader p2 = players.Second;
            Assert.That(p1.InteractKey, Is.EqualTo("E"));
            Assert.That(p2.InteractKey, Is.EqualTo("A"));
            yield return Evidence("p1-03-two-players");
            InputSystem.RemoveDevice(gamepad);
            Assert.That(players.ConnectionMessage, Does.Contain("disconnected"));
            yield return Evidence("p1-09-controller-disconnected");
            InputSystem.AddDevice(gamepad);
            Assert.That(players.ConnectionMessage, Is.Empty);

            Place(p1, new Vector3(-1.4f, -3.5f, 0f));
            Place(p2, new Vector3(1.4f, -3.5f, 0f));
            yield return new WaitForFixedUpdate();
            var firstStart = p1.transform.position;
            var secondStart = p2.transform.position;
            KeyboardState(new KeyboardState(Key.A));
            Assert.That(p1.Move.x, Is.LessThan(-0.5f));
            yield return new WaitForSecondsRealtime(0.2f);
            KeyboardState(default);
            Assert.That(p1.transform.position.x, Is.LessThan(firstStart.x - 0.1f));
            Assert.That(p2.transform.position, Is.EqualTo(secondStart).Using(VectorComparer));
            var firstAfter = p1.transform.position;
            Pad(new GamepadState { leftStick = Vector2.right });
            Assert.That(p2.Move.x, Is.GreaterThan(0.5f));
            yield return new WaitForSecondsRealtime(0.2f);
            Pad(default);
            Assert.That(p2.transform.position.x, Is.GreaterThan(secondStart.x + 0.1f));
            Assert.That(p1.transform.position, Is.EqualTo(firstAfter).Using(VectorComparer));

            var socket = Station("Station_Socket");
            var travelSpot = Object.FindFirstObjectByType<TimeTravelSpot>();
            Place(p1, socket.transform.position);
            Place(p2, travelSpot.transform.position);
            yield return WaitFor(() => VisibleText("P1 · E:") && VisibleText("P2 · A:"));
            yield return Evidence("p1-04-prompts-and-camera");
            // One player alone only marks the station ready; nothing opens and both keep moving.
            var host = Object.FindFirstObjectByType<TaskPopupHost>();
            Open(socket, p1);
            Assert.That(host.IsOpen, Is.False);
            Assert.That(host.IsWaitingForPartner(p1), Is.True);
            Assert.That(socket.PromptText, Does.Contain("P1 ready").And.Contain("(1/2)"));
            Assert.That(p1.Mode, Is.EqualTo(InputMode.Gameplay));
            Assert.That(p2.Mode, Is.EqualTo(InputMode.Gameplay));
            yield return Evidence("p1-05-popup-owner");
            Vector3 helperStart = p2.transform.position;
            Pad(new GamepadState { leftStick = Vector2.right });
            yield return new WaitForSecondsRealtime(0.14f);
            Pad(default);
            Assert.That(p2.transform.position.x, Is.GreaterThan(helperStart.x + 0.05f));

            // The partner presses at the same station: the owner chooses, the partner watches, both freeze.
            Open(socket, p2);
            Assert.That(host.HasPopup(p1), Is.True);
            Assert.That(host.HasPopup(p2), Is.True);
            Assert.That(VisibleText("P1 is choosing"), Is.True);
            Assert.That(p1.Mode, Is.EqualTo(InputMode.UI));
            Assert.That(p2.Mode, Is.EqualTo(InputMode.UI));
            Assert.That(travelSpot.PromptText, Does.Contain("station"));
            yield return Evidence("p1-10-two-popups");
            Vector3 frozen = p2.transform.position;
            Pad(new GamepadState { leftStick = Vector2.right });
            yield return new WaitForSecondsRealtime(0.14f);
            Pad(default);
            Assert.That(p2.transform.position, Is.EqualTo(frozen).Using(VectorComparer));
            travelSpot.Interact(new InteractionContext(p2, p2.transform));
            Assert.That(GameContext.TimeTravel.IsTraveling, Is.False);
            PadTap(GamepadButton.East);
            Assert.That(host.IsOpen, Is.False, "Esc on the watcher closes the station for both.");
            Assert.That(p1.Mode, Is.EqualTo(InputMode.Gameplay));
            Assert.That(p2.Mode, Is.EqualTo(InputMode.Gameplay));
            yield return null;
            var beforeTravel1 = p1.transform.position;
            var beforeTravel2 = p2.transform.position;
            travelSpot.Interact(new InteractionContext(p2, p2.transform));
            Assert.That(p1.Mode, Is.EqualTo(InputMode.None));
            Assert.That(p2.Mode, Is.EqualTo(InputMode.None));
            yield return WaitFor(() => !GameContext.TimeTravel.IsTraveling);
            Assert.That(GameContext.TimeTravel.CurrentLayer, Is.EqualTo(TimeLayer.Future));
            yield return Evidence("p1-06-shared-future");
            Assert.That(p1.transform.position, Is.EqualTo(beforeTravel1).Using(VectorComparer));
            Assert.That(p2.transform.position, Is.EqualTo(beforeTravel2).Using(VectorComparer));
            Assert.That(GameContext.TimeTravel.Travel(), Is.True);
            yield return WaitFor(() => !GameContext.TimeTravel.IsTraveling);

            yield return FinishStations(p1, p2);
            var door = Object.FindFirstObjectByType<SubmitDoor>();
            Place(p1, door.transform.position + Vector3.left * 0.26f);
            Place(p2, door.transform.position + Vector3.down * 2f);
            yield return WaitFor(() => door.PromptText.Contains("(1/2)") && VisibleText("Waiting for the whole team (1/2)"));
            yield return Evidence("p1-07-door-waiting");
            door.Interact(new InteractionContext(p1, p1.transform));
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            Place(p2, door.transform.position + Vector3.right * 0.26f);
            yield return WaitFor(() => door.PromptText == "Submit the project");
            door.Interact(new InteractionContext(p2, p2.transform));
            Assert.That(flow.State, Is.EqualTo(GameFlowState.ConfirmSubmit));
            Assert.That(p1.Mode, Is.EqualTo(InputMode.None));
            Assert.That(p2.Mode, Is.EqualTo(InputMode.UI));
            PadTap(GamepadButton.DpadRight);
            PadTap(GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Ending));
            yield return Evidence("p1-08-ending");
            var previousTeam = players;
            PadTap(GamepadButton.South);
            yield return WaitFor(() => !previousTeam);
            yield return WaitFor(() => Object.FindFirstObjectByType<LocalPlayers>()?.Second);
            players = Object.FindFirstObjectByType<LocalPlayers>();
            Assert.That(players.Second.InteractKey, Is.EqualTo("A"));
            Assert.That(Object.FindFirstObjectByType<GameFlowController>().State, Is.EqualTo(GameFlowState.Explore));
        }

        [UnityTest]
        public IEnumerator SinglePlayerReachesAnEndingUsingTheKeyboard()
        {
            yield return LoadMain();
            Assert.That(VisibleText("Single Player"), Is.True);
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            Assert.That(players.Second, Is.Null);
            yield return FinishStations(players.First);
            var door = Object.FindFirstObjectByType<SubmitDoor>();
            door.Interact(new InteractionContext(players.First, players.First.transform));
            Assert.That(flow.State, Is.EqualTo(GameFlowState.ConfirmSubmit));
            Tap(Key.RightArrow);
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Ending));
        }

        [UnityTest]
        public IEnumerator CoopCountdownPulsesDisplaysTimeoutAndRerollsInPlace()
        {
            yield return LoadMain();
            SetHelperRequirement(false);
            gamepad = InputSystem.AddDevice<Gamepad>();
            PadTap(GamepadButton.DpadDown);
            PadTap(GamepadButton.South);
            Assert.That(VisibleText("Player 2: press A"), Is.True);
            PadTap(GamepadButton.South);
            Tap(Key.E);
            PadTap(GamepadButton.South); // both pick a student
            yield return WaitFor(() => players.IsCoop && flow.State == GameFlowState.Explore);
            Open(Station("Station_Server"), players.First);
            Open(Station("Station_Server"), players.Second);
            Tap(Key.E);
            var popup = Object.FindFirstObjectByType<ChallengePopup>();
            var countdown = Reference<ChallengeCountdown>(popup, "countdown");
            var fill = Reference<UnityEngine.UI.Image>(countdown, "fill");
            var seconds = Reference<TMP_Text>(countdown, "seconds");
            string[] start = ReadArrows(popup);
            Assert.That(start, Has.Length.EqualTo(5));
            Assert.That(countdown.isActiveAndEnabled, Is.True);
            Assert.That(seconds.text, Is.EqualTo("8 s"));
            yield return Evidence("p2-01-five-arrows-and-countdown");
            yield return WaitFor(() => seconds.text == "3 s", 9f);
            float alpha = fill.color.a;
            yield return WaitFor(() => Mathf.Abs(fill.color.a - alpha) > 0.08f);
            yield return Evidence("p2-02-countdown-pulse");
            yield return WaitFor(() => countdown.IsRetrying);
            Assert.That(VisibleText("Too slow!"), Is.True);
            yield return Evidence("p2-03-too-slow");
            yield return WaitFor(() => !countdown.IsRetrying);
            Assert.That(seconds.text, Is.EqualTo("8 s"));
            Assert.That(ReadArrows(popup).Zip(start, (after, before) => after != before).All(differs => differs), Is.True);
            Assert.That(players.First.Mode, Is.EqualTo(InputMode.UI));
            Assert.That(GameContext.Run.AllTasksChosen, Is.False);
            yield return Evidence("p2-04-fresh-attempt");
            Tap(Key.Escape);
            Assert.That(players.First.Mode, Is.EqualTo(InputMode.Gameplay));
        }

        [UnityTest]
        public IEnumerator SharedSessionBlocksOtherStationsCancelsFromEitherSideAndRestartsBothSequences()
        {
            yield return JoinSharedTeam();
            var server = Station("Station_Server");
            var socket = Station("Station_Socket");
            var host = Object.FindFirstObjectByType<TaskPopupHost>();
            Open(server, players.First);
            Assert.That(host.IsOpen, Is.False);
            Assert.That(server.PromptText, Does.Contain("P1 ready"));
            yield return Evidence("p3-01-waiting-for-helper");
            Assert.That(socket.PromptText, Does.Contain("P1 is waiting at Build the project"));
            Open(socket, players.Second);
            Assert.That(host.IsOpen, Is.False, "The partner cannot start another station while one waits.");
            Assert.That(players.Second.Mode, Is.EqualTo(InputMode.Gameplay));
            Open(server, players.Second);
            Assert.That(VisibleText("Waiting for your partner to choose"), Is.True);
            Assert.That(socket.PromptText, Does.Contain("Finish Build the project first"));
            Tap(Key.Escape);
            Assert.That(host.IsOpen, Is.False);
            Assert.That(GameContext.Run.TryGetChoice(TaskFor(server), out _), Is.False);
            yield return null;

            Open(server, players.First);
            Open(server, players.Second);
            Assert.That(VisibleText("Waiting for your partner to choose"), Is.True);
            Tap(Key.E);
            var owner = Object.FindFirstObjectByType<ChallengePopup>();
            var helper = Object.FindFirstObjectByType<CoopHelperPopup>();
            string[] ownerBefore = ReadArrows(owner);
            string[] helperBefore = ReadArrows(helper);
            Assert.That(ownerBefore, Has.Length.EqualTo(5));
            Assert.That(helperBefore.Zip(ownerBefore, (a, b) => a != b).All(diff => diff), Is.True);
            yield return Evidence("p3-02-ai-parallel");
            var clock = Object.FindFirstObjectByType<ChallengeCountdown>();
            yield return WaitFor(() => clock.IsRetrying, 10f);
            Assert.That(VisibleText("Too slow!"), Is.True);
            Assert.That(players.First.Mode, Is.EqualTo(InputMode.UI));
            Assert.That(players.Second.Mode, Is.EqualTo(InputMode.UI));
            yield return Evidence("p3-03-shared-timeout");
            yield return WaitFor(() => !clock.IsRetrying);
            var ownerAfter = ReadArrows(Object.FindFirstObjectByType<ChallengePopup>());
            var helperAfter = ReadArrows(Object.FindFirstObjectByType<CoopHelperPopup>());
            Assert.That(ownerAfter, Is.Not.EqualTo(ownerBefore));
            Assert.That(helperAfter, Is.Not.EqualTo(helperBefore));
            Assert.That(ownerAfter.Zip(helperAfter, (a, b) => a != b).All(diff => diff), Is.True);
            yield return Evidence("p3-04-both-restarted");
            PadTap(GamepadButton.East);
            Assert.That(host.IsOpen, Is.False);
            Assert.That(GameContext.Run.TryGetChoice(TaskFor(server), out _), Is.False);
        }

        [UnityTest]
        public IEnumerator ParallelHelpersCompleteEveryStationAndAFullCoopRun()
        {
            yield return JoinSharedTeam();
            var host = Object.FindFirstObjectByType<TaskPopupHost>();
            var socket = Station("Station_Socket");
            var server = Station("Station_Server");
            var ac = Station("Station_AC");
            var observed = new List<string>();
            GameEvents.ChoiceChanged += Record;
            try
            {
                Open(socket, players.First);
                Open(socket, players.Second);
                Tap(Key.E);
                var timing = Object.FindFirstObjectByType<ChallengePopup>();
                var needle = Reference<RectTransform>(timing, "timingNeedle");
                var zone = Reference<RectTransform>(timing, "timingZone");
                yield return Evidence("p3-05-socket-balance");
                yield return WaitFor(() => needle.anchorMin.x > zone.anchorMin.x + 0.02f &&
                    needle.anchorMin.x < zone.anchorMax.x - 0.02f);
                Tap(Key.E);
                Assert.That(observed, Is.Empty);
                Assert.That(VisibleText("Waiting for your partner"), Is.True);
                yield return Evidence("p3-06-owner-finished");
                yield return FinishBalance(host);
                Assert.That(observed, Is.EqualTo(new[] { "Charge the laptops:0" }));
                VerifyOverlay("Top socket");
                yield return null;

                Open(server, players.First);
                Open(server, players.Second);
                Tap(Key.E);
                var owner = Object.FindFirstObjectByType<ChallengePopup>();
                var helper = Object.FindFirstObjectByType<CoopHelperPopup>();
                var ownerKeys = ReadArrows(owner);
                var helperKeys = ReadArrows(helper);
                Assert.That(ownerKeys.Zip(helperKeys, (a, b) => a != b).All(diff => diff), Is.True);
                foreach (string key in helperKeys) PadTap(PadArrow(key));
                Assert.That(observed, Has.Count.EqualTo(1));
                Assert.That(VisibleText("Waiting for your partner"), Is.True);
                yield return Evidence("p3-07-helper-finished");
                foreach (string key in ownerKeys) Tap(Arrow(key));
                Assert.That(observed.Last(), Is.EqualTo("Build the project:0"));
                Assert.That(observed, Has.Count.EqualTo(2));
                VerifyOverlay("Prompt the AI");
                yield return null;

                Open(server, players.First);
                Open(server, players.Second);
                Tap(Key.DownArrow);
                Tap(Key.E);
                yield return Evidence("p3-08-dual-mash");
                float mashDeadline = Time.realtimeSinceStartup + 7f;
                while (host.IsOpen && Time.realtimeSinceStartup < mashDeadline)
                {
                    Tap(Key.E);
                    if (host.IsOpen) PadTap(GamepadButton.South);
                    yield return new WaitForSecondsRealtime(0.105f);
                }
                Assert.That(host.IsOpen, Is.False);
                Assert.That(observed, Has.Count.EqualTo(3));
                Assert.That(observed.Last(), Is.EqualTo("Build the project:1"));
                VerifyOverlay("Code it myself");
                yield return null;

                Open(server, players.First);
                Open(server, players.Second);
                Tap(Key.E);
                Assert.That(host.IsOpen, Is.False);
                Assert.That(observed, Has.Count.EqualTo(4));
                Assert.That(observed.Last(), Is.EqualTo("Build the project:1"));
                yield return null;

                Open(ac, players.First);
                Assert.That(host.IsOpen, Is.False);
                Assert.That(ac.PromptText, Does.Contain("(1/2)"));
                Open(ac, players.Second);
                yield return Evidence("p3-09-dial-balance");
                Tap(Key.E);
                Assert.That(observed, Has.Count.EqualTo(4));
                yield return FinishBalance(host);
                Assert.That(observed, Has.Count.EqualTo(5));
                Assert.That(observed.Last(), Is.EqualTo("Set the AC:0"));
                VerifyOverlay("Cold");
                yield return null;

                Open(Station("Station_Board"), players.First);
                Open(Station("Station_Board"), players.Second);
                Assert.That(VisibleText("P1 is choosing"), Is.True);
                Tap(Key.E);
                Assert.That(host.IsOpen, Is.False);
                Assert.That(observed, Has.Count.EqualTo(6));
                Tap(Key.F1);
                yield return Evidence("p3-10-team-overlay");
                Tap(Key.F1);
                var door = Object.FindFirstObjectByType<SubmitDoor>();
                Place(players.First, door.transform.position + Vector3.left * 0.26f);
                Place(players.Second, door.transform.position + Vector3.right * 0.26f);
                yield return WaitFor(() => door.PromptText == "Submit the project");
                door.Interact(new InteractionContext(players.Second, players.Second.transform));
                PadTap(GamepadButton.DpadRight);
                PadTap(GamepadButton.South);
                Assert.That(flow.State, Is.EqualTo(GameFlowState.Ending));
                yield return Evidence("p3-11-shared-ending");
                var oldTeam = players;
                PadTap(GamepadButton.South);
                yield return WaitFor(() => !oldTeam);
                yield return WaitFor(() => Object.FindFirstObjectByType<LocalPlayers>()?.Second);
                if (SessionState.GetBool("GameChangers.C04Evidence", false))
                {
                    // ALL-3: 30 s after every feature with no warnings or errors. Plain logs are allowed.
                    int frame = Time.frameCount;
                    var problems = new List<string>();
                    Application.LogCallback count = (message, _, type) =>
                    {
                        if (type != LogType.Log) problems.Add($"{type}: {message}");
                    };
                    Application.logMessageReceived += count;
                    try { yield return new WaitForSecondsRealtime(30f); }
                    finally { Application.logMessageReceived -= count; }
                    Assert.That(Time.frameCount, Is.GreaterThan(frame + 30));
                    Assert.That(problems, Is.Empty);
                }
            }
            finally { GameEvents.ChoiceChanged -= Record; }

            void Record(GameChangers.Model.TaskDefinition task, int option) => observed.Add($"{task.DisplayName}:{option}");
        }

        [UnityTest]
        public IEnumerator StationOpensOnlyWhenBothPlayersAreReady()
        {
            yield return JoinSharedTeam();
            var host = Object.FindFirstObjectByType<TaskPopupHost>();
            var boardStation = Station("Station_Board");
            var sharedDim = Reference<GameObject>(host, "coopBackdrop");
            Assert.That(sharedDim, Is.Not.Null);
            Assert.That(sharedDim.activeSelf, Is.False);

            // P2 walks up and presses A: ready, but nothing opens. Walking away drops the ready.
            Place(players.First, boardStation.transform.position + Vector3.down * 3f);
            Place(players.Second, boardStation.transform.position);
            yield return WaitFor(() => VisibleText("P2 · A:"));
            PadTap(GamepadButton.South);
            Assert.That(host.IsWaitingForPartner(players.Second), Is.True);
            Assert.That(host.IsOpen, Is.False);
            Assert.That(players.First.Mode, Is.EqualTo(InputMode.Gameplay));
            Assert.That(players.Second.Mode, Is.EqualTo(InputMode.Gameplay));
            Assert.That(boardStation.PromptText, Does.Contain("P2 ready"));
            Place(players.Second, boardStation.transform.position + Vector3.down * 3f + Vector3.right * 1.5f);
            yield return WaitFor(() => !host.IsWaitingForPartner(players.Second));

            // Both ready: P2 (first to press) owns the board, P1 watches, one shared dim at co-op scale.
            Open(boardStation, players.Second);
            Open(boardStation, players.First);
            Assert.That(host.HasPopup(players.Second), Is.True);
            Assert.That(host.HasPopup(players.First), Is.True);
            Assert.That(VisibleText("P2 is choosing"), Is.True);
            var board = Object.FindObjectsByType<TaskPopupBase>(FindObjectsSortMode.None)
                .Single(popup => !(popup is CoopHelperPopup));
            Assert.That(sharedDim.activeSelf, Is.True, "Co-op popups share one full-screen dim.");
            Assert.That(Reference<GameObject>(board, "backdrop").activeSelf, Is.False, "The popup's own dim must hide in co-op.");
            using (var hostData = new SerializedObject(host))
                Assert.That(board.transform.localScale.x, Is.EqualTo(hostData.FindProperty("coopPopupScale").floatValue).Within(0.001f));
            Assert.That(players.First.Mode, Is.EqualTo(InputMode.UI));
            Assert.That(players.Second.Mode, Is.EqualTo(InputMode.UI));

            Tap(Key.Escape);
            Assert.That(host.IsOpen, Is.False, "Esc on either side closes the station for both.");
            Assert.That(sharedDim.activeSelf, Is.False);
            Assert.That(GameContext.Run.TryGetChoice(TaskFor(boardStation), out _), Is.False);
        }

        private IEnumerator JoinSharedTeam()
        {
            yield return LoadMain();
            Assert.That(Object.FindFirstObjectByType<TaskPopupHost>().RequireHelper, Is.True);
            gamepad = InputSystem.AddDevice<Gamepad>();
            Tap(Key.DownArrow);
            Tap(Key.E);
            PadTap(GamepadButton.South);
            Tap(Key.E);
            PadTap(GamepadButton.South); // both pick a student
            yield return WaitFor(() => players.Second && flow.State == GameFlowState.Explore);
        }

        private IEnumerator FinishBalance(TaskPopupHost host)
        {
            var helper = Object.FindObjectsByType<CoopHelperPopup>(FindObjectsSortMode.None)
                .Single(popup => Reference<RectTransform>(popup, "balanceIndicator").gameObject.activeInHierarchy);
            var needle = Reference<RectTransform>(helper, "balanceIndicator");
            var zone = Reference<RectTransform>(helper, "balanceZone");
            float center = (zone.anchorMin.y + zone.anchorMax.y) * 0.5f;
            float limit = Time.realtimeSinceStartup + 6f;
            bool held = false;
            while (host.IsOpen && needle && Time.realtimeSinceStartup < limit)
            {
                bool next = held ? needle.anchorMin.y <= center + 0.055f : needle.anchorMin.y < center - 0.055f;
                if (next != held)
                {
                    held = next;
                    Pad(held ? new GamepadState().WithButton(GamepadButton.South) : default);
                }
                yield return null;
            }
            Pad(default);
            Assert.That(host.IsOpen, Is.False, "The helper did not fill the balance meter.");
        }

        private void VerifyOverlay(string choice)
        {
            var overlay = Object.FindFirstObjectByType<GameChangers.DebugTools.DebugOverlay>();
            Tap(Key.F1);
            var type = overlay.GetType();
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic;
            Assert.That(type.GetField("visible", flags).GetValue(overlay), Is.EqualTo(true));
            string text = (string)type.GetMethod("BuildText", flags).Invoke(overlay, null);
            Assert.That(text, Does.Contain("chosen: " + choice));
            Tap(Key.F1);
        }

        private static GameChangers.Model.TaskDefinition TaskFor(TaskStation station) =>
            Reference<GameChangers.Model.TaskDefinition>(station, "task");

        private static void SetHelperRequirement(bool required)
        {
            using var data = new SerializedObject(Object.FindFirstObjectByType<TaskPopupHost>());
            data.FindProperty("requireHelper").boolValue = required;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GamepadButton PadArrow(string key) => key switch
        {
            "↑" => GamepadButton.DpadUp,
            "↓" => GamepadButton.DpadDown,
            "←" => GamepadButton.DpadLeft,
            _ => GamepadButton.DpadRight
        };

        private static string[] ReadArrows(TaskPopupBase popup)
        {
            using var data = new SerializedObject(popup);
            var slots = data.FindProperty("sequenceSlots");
            var arrows = new List<string>();
            for (int i = 0; i < slots.arraySize; i++)
            {
                var slot = (TMP_Text)slots.GetArrayElementAtIndex(i).objectReferenceValue;
                if (slot.gameObject.activeInHierarchy) arrows.Add(slot.text);
            }
            return arrows.ToArray();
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

        private IEnumerator FinishStations(InputReader input, InputReader gamepadOwner = null)
        {
            // In co-op the partner must press at the same station too; they watch while the owner chooses.
            Open(Station("Station_Socket"), input);
            if (gamepadOwner) Open(Station("Station_Socket"), gamepadOwner);
            Tap(Key.E);
            var timing = Object.FindFirstObjectByType<ChallengePopup>();
            var needle = Reference<RectTransform>(timing, "timingNeedle");
            var zone = Reference<RectTransform>(timing, "timingZone");
            yield return WaitFor(() => needle.anchorMin.x > zone.anchorMin.x + 0.02f && needle.anchorMin.x < zone.anchorMax.x - 0.02f);
            Tap(Key.E);
            yield return WaitFor(() => !Object.FindFirstObjectByType<TaskPopupHost>().IsOpen);
            yield return null;

            Open(Station("Station_Server"), input);
            if (gamepadOwner) Open(Station("Station_Server"), gamepadOwner);
            Tap(Key.E);
            var sequence = Object.FindFirstObjectByType<ChallengePopup>();
            using (var data = new SerializedObject(sequence))
            {
                var slots = data.FindProperty("sequenceSlots");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = (TMP_Text)slots.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (slot.gameObject.activeInHierarchy)
                        Tap(Arrow(slot.text));
                }
            }
            yield return WaitFor(() => !Object.FindFirstObjectByType<TaskPopupHost>().IsOpen);
            yield return null;

            Open(Station("Station_AC"), gamepadOwner ? gamepadOwner : input);
            if (gamepadOwner)
            {
                Open(Station("Station_AC"), input);
                Assert.That(gamepadOwner.Mode, Is.EqualTo(InputMode.UI));
                Assert.That(input.Mode, Is.EqualTo(InputMode.UI), "The watching partner is frozen too.");
                PadTap(GamepadButton.South);
            }
            else
                Tap(Key.E);
            yield return WaitFor(() => !Object.FindFirstObjectByType<TaskPopupHost>().IsOpen);
            Assert.That(GameContext.Run.AllTasksChosen, Is.True);
        }

        private static TaskStation Station(string name) => GameObject.Find(name).GetComponent<TaskStation>();
        private static void Open(TaskStation station, InputReader input) =>
            station.Interact(new InteractionContext(input, input.transform));

        private static bool VisibleText(string content) =>
            Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).Any(text => text.text.Contains(content));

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

        private static readonly IEqualityComparer<Vector3> VectorComparer =
            new UnityEngine.TestTools.Utils.Vector3EqualityComparer(0.05f);

        private static IEnumerator WaitFor(Func<bool> predicate, float timeoutSeconds = 5f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (!predicate() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(predicate(), Is.True, "Timed out waiting for the expected scene state.");
        }

        private static IEnumerator Evidence(string name)
        {
            if (!SessionState.GetBool("GameChangers.C04Evidence", false)) yield break;
            string project = Path.GetDirectoryName(Application.dataPath);
            string folder = Path.Combine(Path.GetDirectoryName(project), "wave4", "C04-evidence");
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
            KeyboardState(new KeyboardState(key));
            KeyboardState(default);
        }

        private void KeyboardState(KeyboardState state)
        {
            InputSystem.QueueStateEvent(keyboard, state);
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

        private static Key Arrow(string arrow) => arrow switch
        {
            "↑" => Key.UpArrow,
            "↓" => Key.DownArrow,
            "←" => Key.LeftArrow,
            "→" => Key.RightArrow,
            _ => throw new ArgumentException(nameof(arrow))
        };
    }
}
#endif
