#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameChangers.Audio;
using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Player;
using GameChangers.TimeTravel;
using GameChangers.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode
{
    public sealed class CharacterCastPlayModeTests : InputTestFixture
    {
        private const string EvidenceFlag = "GameChangers.C08Evidence";

        private Keyboard keyboard;
        private Gamepad gamepad;
        private LocalPlayers players;
        private GameFlowController flow;
        private CharacterCast cast;

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            gamepad = null;
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplayScene()
        {
            Scene scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            var empty = SceneManager.CreateScene("CharacterCastTestCleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator SoloPicksAStudentAndTheOtherFourSleep()
        {
            yield return LoadMain();
            Tap(Key.E);
            var select = Object.FindFirstObjectByType<CharacterSelectScreen>();
            Assert.That(select.IsOpen, Is.True, "Choosing the mode opens the student select.");
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            Tap(Key.RightArrow);
            yield return Evidence("c08-01-select-solo");
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));

            var roster = cast.Roster.Characters;
            Assert.That(cast.First, Is.SameAs(roster[1]));
            Assert.That(PartySelection.FirstId, Is.EqualTo(roster[1].Id));
            AssertDressed(players.First, roster[1]);
            var sleeping = cast.Beds.Where(bed => bed.gameObject.activeSelf).Select(bed => bed.Character).ToArray();
            Assert.That(sleeping, Is.EqualTo(new[] { roster[0], roster[2], roster[3], roster[4] }));
            Assert.That(cast.Beds.Last().gameObject.activeSelf, Is.True, "The fourth sleeper takes the desk seat.");
            yield return new WaitForSecondsRealtime(0.3f);
            yield return Evidence("c08-02-sleepers-solo");
        }

        [UnityTest]
        public IEnumerator CoopPicksTwoStudentsWhoCannotMatchAndThreeSleep()
        {
            yield return LoadMain();
            gamepad = InputSystem.AddDevice<Gamepad>();
            Tap(Key.DownArrow);
            Tap(Key.E);
            PadTap(GamepadButton.South);
            yield return WaitFor(() => players.Second);
            var select = Object.FindFirstObjectByType<CharacterSelectScreen>();
            Assert.That(select.IsOpen, Is.True);

            // P1 confirms the hero; P2 tries to move onto the hero and is skipped past it.
            Tap(Key.E);
            PadTap(GamepadButton.DpadLeft);
            yield return Evidence("c08-03-select-coop");
            PadTap(GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));

            var roster = cast.Roster.Characters;
            Assert.That(cast.First, Is.SameAs(roster[0]));
            Assert.That(cast.Second, Is.Not.Null.And.Not.SameAs(roster[0]));
            AssertDressed(players.Second, cast.Second);
            Assert.That(players.Second.GetComponentInChildren<SpriteRenderer>().color, Is.EqualTo(Color.white));
            var sleeping = cast.Beds.Where(bed => bed.gameObject.activeSelf).Select(bed => bed.Character).ToArray();
            Assert.That(sleeping, Has.Length.EqualTo(3));
            Assert.That(sleeping, Has.No.Member(cast.First).And.No.Member(cast.Second));
            Assert.That(cast.Beds.Last().gameObject.activeSelf, Is.False, "In co-op the desk seat stays empty.");
            yield return Evidence("c08-04-sleepers-coop");
        }

        [UnityTest]
        public IEnumerator SoloCanReturnToTheModeMenuWithEscapeOrTheBackButton()
        {
            yield return LoadMain();
            var select = Object.FindFirstObjectByType<CharacterSelectScreen>();
            Tap(Key.E);
            Assert.That(select.IsOpen, Is.True);

            Tap(Key.Escape);
            Assert.That(select.IsOpen, Is.False);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));

            Tap(Key.E);
            Assert.That(select.IsOpen, Is.True);
            using var data = new SerializedObject(select);
            var back = (UnityEngine.UI.Button)data.FindProperty("backButton").objectReferenceValue;
            back.onClick.Invoke();
            Assert.That(select.IsOpen, Is.False);

            Tap(Key.E);
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
            Assert.That(players.Second, Is.Null);
        }

        [UnityTest]
        public IEnumerator CoopBackReleasesTheControllerSoItCanJoinAgain()
        {
            yield return LoadMain();
            gamepad = InputSystem.AddDevice<Gamepad>();
            var select = Object.FindFirstObjectByType<CharacterSelectScreen>();
            Tap(Key.DownArrow);
            Tap(Key.E);
            PadTap(GamepadButton.South);
            Assert.That(select.IsOpen, Is.True);
            var firstJoin = players.Second;
            Assert.That(firstJoin, Is.Not.Null);

            Tap(Key.E); // P1 is ready when P2 goes back.
            PadTap(GamepadButton.East);
            Assert.That(select.IsOpen, Is.False);
            Assert.That(players.Second, Is.Null);
            Assert.That(firstJoin.gameObject.activeSelf, Is.False);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            yield return null;

            Tap(Key.E); // Co-op remains highlighted.
            PadTap(GamepadButton.South);
            Assert.That(select.IsOpen, Is.True);
            Assert.That(players.Second, Is.Not.Null.And.Not.SameAs(firstJoin));
            PadTap(GamepadButton.South);
            Assert.That(select.IsOpen, Is.True, "P1's earlier confirmation must not survive cancellation.");
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
        }

        [UnityTest]
        public IEnumerator TvChannelsReplaceTheNowMusicOnly()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E);
            var tv = Object.FindFirstObjectByType<TvSet>();
            var audio = Object.FindFirstObjectByType<AudioService>();
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>("Assets/_Game/Data/Audio/SoundBank.asset");
            Assert.That(tv.CanInteract(TimeLayer.Now), Is.True);
            Assert.That(tv.CanInteract(TimeLayer.Future), Is.False, "The Future TV is broken.");
            Assert.That(tv.PromptText, Is.EqualTo("Turn on the TV"));
            var context = new InteractionContext(players.First, players.First.transform);

            tv.Interact(context);
            Assert.That(tv.ChannelName, Is.EqualTo("Lo-fi"));
            Assert.That(tv.PromptText, Does.Contain("Lo-fi"));
            yield return WaitFor(() => audio.CurrentMusic == bank.TvChannels[0]);
            yield return Evidence("c08-05-tv-on");

            Assert.That(GameContext.TimeTravel.Travel(), Is.True);
            yield return WaitFor(() => !GameContext.TimeTravel.IsTraveling);
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("music_future"));
            Assert.That(GameContext.TimeTravel.Travel(), Is.True);
            yield return WaitFor(() => !GameContext.TimeTravel.IsTraveling);
            Assert.That(audio.CurrentMusic, Is.SameAs(bank.TvChannels[0]), "Back in the Now the channel keeps playing.");

            for (int press = 1; press < bank.TvChannels.Count; press++)
            {
                tv.Interact(context);
                Assert.That(audio.CurrentMusic, Is.SameAs(bank.TvChannels[press]));
            }
            tv.Interact(context);
            Assert.That(tv.ChannelName, Is.EqualTo("Off"));
            Assert.That(audio.CurrentMusic.name, Is.EqualTo("music_now"));
        }

        private IEnumerator LoadMain()
        {
            PartySelection.Clear();
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            players = Object.FindFirstObjectByType<LocalPlayers>();
            flow = Object.FindFirstObjectByType<GameFlowController>();
            cast = Object.FindFirstObjectByType<CharacterCast>();
            Assert.That(cast, Is.Not.Null, "Main needs a CharacterCast.");
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
        }

        private static void AssertDressed(InputReader player, CharacterDefinition character)
        {
            using var data = new SerializedObject(player.GetComponentInChildren<PlayerWalkVisual>());
            Assert.That(data.FindProperty("downFirstFrame").objectReferenceValue, Is.SameAs(character.DownFirst));
            Assert.That(data.FindProperty("firstFrame").objectReferenceValue, Is.SameAs(character.SideFirst));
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
            string folder = Path.Combine(Path.GetDirectoryName(project), "Hackathon2026", "Logs", "C08-evidence");
            Directory.CreateDirectory(folder);
            yield return new WaitForEndOfFrame();
            var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(folder, name + ".png"), screenshot.EncodeToPNG()); }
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
            InputSystem.QueueStateEvent(gamepad, new GamepadState().WithButton(button));
            InputSystem.Update();
            InputSystem.QueueStateEvent(gamepad, default(GamepadState));
            InputSystem.Update();
        }
    }
}
#endif
