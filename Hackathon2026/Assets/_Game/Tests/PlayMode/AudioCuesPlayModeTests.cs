#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Audio;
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

namespace GameChangers.Tests.PlayMode
{
    public sealed class AudioCuesPlayModeTests : InputTestFixture
    {
        private Keyboard keyboard;
        private AudioService audioService;
        private InputReader player;

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
        }

        private IEnumerator StartSolo()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            audioService = MainComponents<AudioService>().Single();
            var players = MainComponents<LocalPlayers>().Single();
            var flow = MainComponents<GameFlowController>().Single();
            Assert.That(audioService, Is.Not.Null);
            Assert.That(players, Is.Not.Null);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            player = players.First;
            Tap(Key.E);
            Tap(Key.E); // confirm the highlighted student
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
        }

        [UnityTearDown]
        public IEnumerator UnloadMain()
        {
            var scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AudioCuesCleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator StationOpenAndWrongSequenceKeyPlayTheirClips()
        {
            yield return StartSolo();
            var server = MainComponents<TaskStation>().Single(station => station.name == "Station_Server");
            server.Interact(new InteractionContext(player, player.transform));
            yield return WaitFor(() => Playing("popup_open", false) != null, 0.18f);

            Tap(Key.E);
            var popup = MainComponents<ChallengePopup>().Single();
            using var fields = new SerializedObject(popup);
            var slots = fields.FindProperty("sequenceSlots");
            var first = (TMP_Text)slots.GetArrayElementAtIndex(0).objectReferenceValue;
            Assert.That(first.gameObject.activeInHierarchy, Is.True);
            Tap(first.text == "↑" ? Key.DownArrow : Key.UpArrow);
            yield return WaitFor(() => Playing("challenge_wrong", false) != null, 0.2f);
        }

        [UnityTest]
        public IEnumerator TravelPlaysWhooshAndCrossfadesToFuture()
        {
            yield return StartSolo();
            yield return WaitFor(() => Playing("music_now", true) != null);
            var previous = Playing("music_now", true);
            var travel = MainComponents<TimeTravelSystem>().Single();
            Assert.That(travel.Travel(), Is.True);
            yield return WaitFor(() => Playing("travel_to_future", false) != null, 0.25f);
            yield return WaitFor(() => Playing("music_future", true) != null);
            var next = Playing("music_future", true);
            Assert.That(next, Is.Not.SameAs(previous));
            yield return WaitFor(() => !previous.isPlaying);
            Assert.That(next.isPlaying, Is.True);
            Assert.That(next.volume, Is.EqualTo(0.35f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator EndingPlaysItsStingerAndDucksTheLoop()
        {
            yield return StartSolo();
            yield return WaitFor(() => Playing("music_now", true) != null);
            var music = Playing("music_now", true);
            float normalVolume = music.volume;
            var ending = GameContext.Config.AllEndings.First(candidate => candidate.Tone == EndingTone.Bad);
            GameEvents.RaiseEndingReached(ending);
            yield return WaitFor(() => Playing("ending_bad", false) != null, 0.3f);
            Assert.That(music.isPlaying, Is.True);
            Assert.That(music.volume, Is.EqualTo(normalVolume * 0.3f).Within(0.001f));
        }

        private AudioSource Playing(string clip, bool loop) => audioService.GetComponents<AudioSource>()
            .FirstOrDefault(source => source.loop == loop && source.isPlaying && source.clip && source.clip.name == clip);

        private static IEnumerable<T> MainComponents<T>() where T : Component => SceneManager.GetSceneByName("Main")
            .GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>());

        public override void TearDown()
        {
            // PlayerInput must unregister while the test Input System is still installed.
            if (player) player.gameObject.SetActive(false);
            base.TearDown();
        }

        private void Tap(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            InputSystem.Update();
            InputSystem.QueueStateEvent(keyboard, default(KeyboardState));
            InputSystem.Update();
        }

        private static IEnumerator WaitFor(Func<bool> predicate, float timeout = 4f)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (!predicate() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(predicate(), Is.True, "Timed out waiting for audio playback.");
        }
    }
}
#endif
