#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameChangers.Audio;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Juice;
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
    public sealed class StationJuicePlayModeTests : InputTestFixture
    {
        private Keyboard keyboard;
        private LocalPlayers players;

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
        }

        public override void TearDown()
        {
            // Release paired PlayerInputs before restoring the host Input System.
            if (players && players.First) players.First.gameObject.SetActive(false);
            if (players && players.Second) players.Second.gameObject.SetActive(false);
            base.TearDown();
        }

        [UnityTearDown]
        public IEnumerator UnloadMain()
        {
            var scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("StationJuiceCleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator CommittingEachStationPlaysItsClipAndOnlyItsParticles()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            var service = MainComponents<AudioService>().Single();
            var socket = Station("Station_Socket");
            var server = Station("Station_Server");
            var ac = Station("Station_AC");
            var sparks = new[] { Sparks(socket), Sparks(server), Sparks(ac) };

            Open(socket);
            Tap(Key.E);
            var timing = MainComponents<ChallengePopup>().Single();
            var needle = Reference<RectTransform>(timing, "timingNeedle");
            var zone = Reference<RectTransform>(timing, "timingZone");
            yield return WaitFor(() => needle.anchorMin.x > zone.anchorMin.x + 0.02f &&
                                          needle.anchorMin.x < zone.anchorMax.x - 0.02f);
            Tap(Key.E);
            yield return CheckCommit(service, socket, sparks, 0, "commit_socket", "p2-01-socket-sparks");
            yield return new WaitForSecondsRealtime(0.5f);

            Open(server);
            Tap(Key.E);
            var sequence = MainComponents<ChallengePopup>().Single();
            using (var data = new SerializedObject(sequence))
            {
                var slots = data.FindProperty("sequenceSlots");
                for (int index = 0; index < slots.arraySize; index++)
                {
                    var slot = (TMP_Text)slots.GetArrayElementAtIndex(index).objectReferenceValue;
                    if (!slot.gameObject.activeInHierarchy) continue;
                    Tap(slot.text switch
                    {
                        "↑" => Key.UpArrow,
                        "↓" => Key.DownArrow,
                        "←" => Key.LeftArrow,
                        _ => Key.RightArrow
                    });
                }
            }
            yield return CheckCommit(service, server, sparks, 1, "commit_server", "p2-02-server-juice");
            yield return new WaitForSecondsRealtime(0.5f);

            Open(ac);
            Tap(Key.E);
            yield return CheckCommit(service, ac, sparks, 2, "commit_ac", "p2-03-ac-juice");
        }

        [UnityTest]
        public IEnumerator EndingMovesThePanelAndRestoresItsExactPosition()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            var shake = MainComponents<EndingShake>().Single();
            var panel = Reference<RectTransform>(shake, "panel");
            var screen = MainComponents<EndingScreen>().Single();
            var ending = GameContext.Config.AllEndings.First(item => item.Tone == EndingTone.Bad);
            Vector2 start = panel.anchoredPosition;

            GameEvents.RaiseEndingReached(ending);
            screen.Show(ending, 1, GameContext.Config.AllEndings.Count, players.First, () => { });
            yield return WaitFor(() => panel.anchoredPosition != start, 0.25f);
            yield return new WaitForSecondsRealtime(0.09f);
            yield return Evidence("p2-04-ending-shake");
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(panel.anchoredPosition, Is.EqualTo(start));
        }

        [UnityTest]
        public IEnumerator FootstepsPlayOnMovementAndStopWhenIdleOrInAPopup()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            var motor = players.First.GetComponent<Rigidbody2D>();
            motor.position = new Vector2(0f, -3.5f);
            var footsteps = players.First.GetComponent<FootstepAudio>();
            Assert.That(footsteps, Is.Not.Null);
            var source = footsteps.GetComponent<AudioSource>();
            Keys(new KeyboardState(Key.D));
            yield return WaitFor(() => source.isPlaying && source.clip && source.clip.name.StartsWith("footstep_"));

            Keys(default);
            yield return null;
            Assert.That(source.isPlaying, Is.False);

            Keys(new KeyboardState(Key.A));
            yield return WaitFor(() => source.isPlaying);
            Open(Station("Station_Server"));
            yield return null;
            Assert.That(players.First.Move, Is.EqualTo(Vector2.zero));
            Assert.That(source.isPlaying, Is.False);
            yield return new WaitForSecondsRealtime(0.35f);
            Assert.That(source.isPlaying, Is.False);
            Keys(default);
        }

        [UnityTest]
        public IEnumerator CoopIdleWithBothPlayersHasNoWarningsOrErrors()
        {
            yield return LoadMain();
            var gamepad = InputSystem.AddDevice<Gamepad>();
            Tap(Key.DownArrow);
            Tap(Key.E);
            InputSystem.QueueStateEvent(gamepad, new GamepadState().WithButton(GamepadButton.South));
            InputSystem.Update();
            InputSystem.QueueStateEvent(gamepad, default(GamepadState));
            InputSystem.Update();
            // Both pick a student: P1 on the keyboard, P2 on the gamepad.
            Tap(Key.E);
            InputSystem.QueueStateEvent(gamepad, new GamepadState().WithButton(GamepadButton.South));
            InputSystem.Update();
            InputSystem.QueueStateEvent(gamepad, default(GamepadState));
            InputSystem.Update();
            yield return WaitFor(() => players.Second);
            Assert.That(players.Second.GetComponent<FootstepAudio>(), Is.Not.Null);
            Assert.That(MainComponents<GameFlowController>().Single().State, Is.EqualTo(GameFlowState.Explore));

            var problems = new List<string>();
            int frame = Time.frameCount;
            Application.logMessageReceived += CountProblem;
            try { yield return new WaitForSecondsRealtime(30f); }
            finally { Application.logMessageReceived -= CountProblem; }
            Assert.That(Time.frameCount, Is.GreaterThan(frame + 30));
            Assert.That(problems, Is.Empty);

            void CountProblem(string message, string stack, LogType type)
            {
                if (type is LogType.Warning or LogType.Error or LogType.Assert or LogType.Exception)
                    problems.Add(message);
            }
        }

        private IEnumerator LoadMain()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            players = MainComponents<LocalPlayers>().Single();
            Assert.That(players, Is.Not.Null);
            Assert.That(MainComponents<GameFlowController>().Single().State, Is.EqualTo(GameFlowState.Intro));
        }

        private static IEnumerator CheckCommit(AudioService service, TaskStation station, ParticleSystem[] sparks,
            int active, string clip, string evidence)
        {
            yield return WaitFor(() => sparks[active].particleCount > 0 && service.GetComponents<AudioSource>()
                .Any(source => source.isPlaying && source.clip && source.clip.name == clip));
            Assert.That(GameContext.Run.TryGetChoice(station.Task, out _), Is.True);
            for (int index = 0; index < sparks.Length; index++)
                if (index != active) Assert.That(sparks[index].particleCount, Is.Zero);
            yield return new WaitForSecondsRealtime(0.1f);
            yield return Evidence(evidence);
        }

        private void Open(TaskStation station) =>
            station.Interact(new InteractionContext(players.First, players.First.transform));

        private static TaskStation Station(string name) => MainComponents<TaskStation>().Single(station => station.name == name);

        private static IEnumerable<T> MainComponents<T>() where T : Component => SceneManager.GetSceneByName("Main")
            .GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>());

        private static ParticleSystem Sparks(TaskStation station) =>
            Reference<ParticleSystem>(station.GetComponent<StationJuice>(), "sparks");

        private static T Reference<T>(Object target, string field) where T : Object
        {
            Assert.That(target, Is.Not.Null, field);
            using var data = new SerializedObject(target);
            var value = (T)data.FindProperty(field).objectReferenceValue;
            Assert.That(value, Is.Not.Null, field);
            return value;
        }

        private static IEnumerator Evidence(string name)
        {
            if (!SessionState.GetBool("GameChangers.C06Evidence", false)) yield break;
            string repo = Path.GetDirectoryName(Path.GetDirectoryName(Application.dataPath));
            string folder = Path.Combine(repo, "Hackathon2026", "Logs", "C06-evidence");
            Directory.CreateDirectory(folder);
            yield return new WaitForEndOfFrame();
            var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(folder, name + ".png"), screenshot.EncodeToPNG()); }
            finally { Object.Destroy(screenshot); }
        }

        private static IEnumerator WaitFor(Func<bool> predicate, float timeout = 6f)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (!predicate() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(predicate(), Is.True, "Timed out waiting for the expected scene feedback.");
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
    }
}
#endif
