#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Interaction;
using GameChangers.Input;
using GameChangers.Player;
using GameChangers.TimeTravel;
using GameChangers.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode
{
    public sealed class RecordsAndSleepersPlayModeTests : InputTestFixture
    {
        private const string EvidenceFlag = "GameChangers.C09Evidence";

        private Keyboard keyboard;
        private LocalPlayers players;
        private GameFlowController flow;
        private readonly Dictionary<string, int?> found = new Dictionary<string, int?>();
        private readonly Dictionary<string, float?> bests = new Dictionary<string, float?>();

        public override void Setup()
        {
            base.Setup();
            InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            keyboard = InputSystem.AddDevice<Keyboard>();
            found.Clear();
            bests.Clear();
        }

        public override void TearDown()
        {
            foreach (var entry in found)
            {
                if (entry.Value.HasValue) PlayerPrefs.SetInt(entry.Key, entry.Value.Value);
                else PlayerPrefs.DeleteKey(entry.Key);
            }
            foreach (var entry in bests)
            {
                if (entry.Value.HasValue) PlayerPrefs.SetFloat(entry.Key, entry.Value.Value);
                else PlayerPrefs.DeleteKey(entry.Key);
            }
            if (found.Count > 0) PlayerPrefs.Save();
            base.TearDown();
        }

        [UnityTearDown]
        public IEnumerator UnloadGameplayScene()
        {
            Scene scene = SceneManager.GetSceneByName("Main");
            if (!scene.isLoaded) yield break;
            var empty = SceneManager.CreateScene("RecordsTestCleanup");
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator SleepersMumbleAboutTheRunAndTheFuture()
        {
            yield return StartSolo();
            var table = AssetDatabase.LoadAssetAtPath<SleepTalkTable>("Assets/_Game/Data/Characters/SleepTalk.asset");
            var talk = Object.FindObjectsByType<SleeperTalk>(FindObjectsSortMode.None)
                .Single(sleeper => sleeper.name == "Sleeper_Blue");
            var bed = Reference<SleepingCharacter>(talk, "bed");
            Assert.That(talk.CanInteract(TimeLayer.Now), Is.True);
            Assert.That(talk.CanInteract(TimeLayer.Future), Is.True, "Sleepers talk in both times.");
            Assert.That(talk.PromptText, Is.EqualTo("Poke " + bed.Character.DisplayName));

            var context = new InteractionContext(players.First, players.First.transform);
            talk.Interact(context);
            var nowPool = table.nowStart.Concat(table.Find(table.byCharacter, bed.Character.Id) ?? Array.Empty<string>());
            Assert.That(nowPool, Has.Member(talk.LastLine), "Nothing is set yet, so they mumble a start line.");
            Assert.That(bed.IsStirring, Is.True);
            Assert.That(FlavorText(), Does.Contain(bed.Character.DisplayName).And.Contain(talk.LastLine));
            yield return Evidence("c09-01-sleeper-now");

            var buildProject = GameContext.Run.Tasks.Single(task => task.Id == "build_project");
            GameContext.Run.SetChoice(buildProject, 0);
            Assert.That(GameContext.TimeTravel.Travel(), Is.True);
            yield return WaitFor(() => !GameContext.TimeTravel.IsTraveling);
            talk.Interact(context);
            var futurePool = GameContext.Run.ActiveConsequences
                .SelectMany(consequence => table.Find(table.futureByConsequence, consequence.Id) ?? Array.Empty<string>())
                .Concat(table.Find(table.byCharacter, bed.Character.Id) ?? Array.Empty<string>());
            Assert.That(futurePool, Has.Member(talk.LastLine), "In the Future they react to what the choices did.");
            yield return Evidence("c09-02-sleeper-future");

            talk.Interact(context);
            Assert.That(table.annoyed, Has.Member(talk.LastLine), "The third poke in a row makes them grumpy.");
        }

        [UnityTest]
        public IEnumerator SleepTalkSitsAboveThePromptInsideItsBubble()
        {
            yield return StartSolo();
            var talk = Object.FindObjectsByType<SleeperTalk>(FindObjectsSortMode.None).Single(s => s.name == "Sleeper_Blue");
            var view = Object.FindFirstObjectByType<FlavorMessageView>();
            var prompt = References<RectTransform>(view, "reserveAbove").Single();
            Place(players.First, talk.transform.position + new Vector3(0f, 0.55f, 0f));
            yield return WaitFor(() => prompt.gameObject.activeInHierarchy && PromptText(prompt).Contains("Poke"));

            Tap(Key.E);
            yield return null;
            Assert.That(talk.LastLine, Is.Not.Null, "E pokes the sleeper in focus.");
            AssertAbove(view, prompt);
            AssertTextFits(view);
            Assert.That(prompt.gameObject.activeInHierarchy, Is.True, "The prompt stays readable under the message.");
            yield return Evidence("c09-06-message-above-prompt");
        }

        [UnityTest]
        public IEnumerator InCoopTheMessageClimbsAboveBothPrompts()
        {
            yield return LoadMain();
            var gamepad = InputSystem.AddDevice<Gamepad>();
            Tap(Key.DownArrow);
            Tap(Key.E);
            PadTap(gamepad, GamepadButton.South);
            Tap(Key.E);
            PadTap(gamepad, GamepadButton.South);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));

            var view = Object.FindFirstObjectByType<FlavorMessageView>();
            var first = References<RectTransform>(view, "reserveAbove").Single();
            var second = References<RectTransform>(view, "stackAbove").Single();
            var fridge = Object.FindObjectsByType<FlavorInteractable>(FindObjectsSortMode.None).Single(f => f.name == "Flavor_Fridge");
            var talk = Object.FindObjectsByType<SleeperTalk>(FindObjectsSortMode.None).Single(s => s.name == "Sleeper_Blue");
            Place(players.First, talk.transform.position + new Vector3(0f, 0.55f, 0f));
            Place(players.Second, fridge.transform.position + new Vector3(0f, 0.65f, 0f));
            yield return WaitFor(() => second.gameObject.activeInHierarchy && PromptText(second).Contains("fridge") &&
                first.gameObject.activeInHierarchy && PromptText(first).Contains("Poke"));

            Tap(Key.E);
            yield return null;
            AssertAbove(view, first);
            AssertAbove(view, second);
            AssertTextFits(view);
            yield return Evidence("c09-07-coop-message");

            PadTap(gamepad, GamepadButton.South);
            yield return null;
            Assert.That(FlavorText(), Does.Not.Contain("(asleep)"), "P2 opened the fridge: its line replaces the sleeper's.");
            AssertAbove(view, second);
            AssertTextFits(view);
        }

        [UnityTest]
        public IEnumerator ARunAllowsTwoNapsAndTheBeanbagSaysSo()
        {
            yield return StartSolo();
            var spot = Object.FindFirstObjectByType<TimeTravelSpot>();
            var travel = GameContext.TimeTravel;
            Assert.That(spot.PromptText, Does.EndWith("(2 naps left)"));

            for (int nap = 1; nap <= 2; nap++)
            {
                Assert.That(travel.Travel(), Is.True, $"nap {nap}");
                yield return WaitFor(() => !travel.IsTraveling);
                Assert.That(travel.CurrentLayer, Is.EqualTo(TimeLayer.Future));
                Assert.That(spot.PromptText, Is.EqualTo("Wake up in the Now"));
                Assert.That(travel.Travel(), Is.True, "Waking up is always allowed.");
                yield return WaitFor(() => !travel.IsTraveling);
                if (nap == 1)
                    Assert.That(spot.PromptText, Does.EndWith("(1 nap left)"));
            }

            Assert.That(travel.NapsLeft, Is.Zero);
            Assert.That(spot.PromptText, Is.EqualTo("No naps left this run"));
            Assert.That(FlavorText(), Does.Contain("No more naps"));
            spot.Interact(new InteractionContext(players.First, players.First.transform));
            Assert.That(travel.IsTraveling, Is.False);
            Assert.That(travel.Travel(), Is.False);
            Assert.That(travel.CurrentLayer, Is.EqualTo(TimeLayer.Now));
            yield return Evidence("c09-03-no-naps");
        }

        [UnityTest]
        public IEnumerator TheGalleryShowsRecordsForFoundEndingsAndRiddlesForTheRest()
        {
            yield return LoadMain();
            var all = GameContext.Config.AllEndings;
            EndingProgress.ResetAll(all);
            var first = all.OrderBy(ending => ending.GalleryOrder).First();
            EndingProgress.MarkFound(first);
            EndingProgress.RecordTime(first, 125f);

            // Menu: Single Player → Co-op → Endings.
            Tap(Key.DownArrow);
            Tap(Key.DownArrow);
            Tap(Key.E);
            var gallery = Object.FindFirstObjectByType<EndingGallery>();
            Assert.That(gallery.IsOpen, Is.True);
            Assert.That(gallery.Cards, Has.Count.EqualTo(6));
            Assert.That(Reference<TMP_Text>(gallery, "heading").text, Does.Contain("1 / 6 found"));

            var shown = gallery.Cards[0];
            Assert.That(shown.GetComponent<Image>().color, Is.EqualTo(Color.white));
            Assert.That(Texts(shown), Has.Some.Contains("2:05"));
            Assert.That(Texts(shown), Has.No.Member("?"));

            foreach (var card in gallery.Cards.Skip(1))
            {
                Assert.That(card.GetComponent<Image>().color, Is.Not.EqualTo(Color.white), card.name);
                Assert.That(Texts(card), Has.Member("?"));
            }
            var hints = all.Where(ending => ending != first).Select(ending => ending.GalleryHint);
            Assert.That(gallery.Cards.Skip(1).SelectMany(Texts), Is.SupersetOf(hints));
            yield return null;
            yield return Evidence("c09-04-gallery");

            Tap(Key.Escape);
            Assert.That(gallery.IsOpen, Is.False);
            EndingProgress.ResetAll(all);
            Tap(Key.E);
            Assert.That(Reference<TMP_Text>(gallery, "heading").text, Does.Contain("0 / 6 found"),
                "The gallery is rebuilt on every visit.");
        }

        [UnityTest]
        public IEnumerator TheEndingShowsTheSubmitTimeAndSetsTheRecord()
        {
            yield return StartSolo();
            var all = GameContext.Config.AllEndings;
            EndingProgress.ResetAll(all);
            yield return new WaitForSecondsRealtime(1.2f);
            foreach (var task in GameContext.Run.Tasks.Where(task => !task.IsOptional))
                GameContext.Run.SetChoice(task, 0);
            GameEvents.RaiseSubmitRequested(players.First);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.ConfirmSubmit));
            Tap(Key.RightArrow);
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Ending));

            var screen = Object.FindFirstObjectByType<EndingScreen>();
            string progress = Reference<TMP_Text>(screen, "progress").text;
            Assert.That(progress, Does.Contain("1 / 6 endings found").And.Contain("Submitted in 0:01").And.Contain("First record"));
            var reached = all.Single(EndingProgress.IsFound);
            Assert.That(EndingProgress.BestSeconds(reached), Is.EqualTo(flow.RunSeconds).Within(0.01f));
            float frozen = flow.RunSeconds;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(flow.RunSeconds, Is.EqualTo(frozen), "The clock stops on the ending.");
            yield return Evidence("c09-05-ending-time");
        }

        private IEnumerator StartSolo()
        {
            yield return LoadMain();
            Tap(Key.E);
            Tap(Key.E);
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Explore));
        }

        private IEnumerator LoadMain()
        {
            PartySelection.Clear();
            yield return SceneManager.LoadSceneAsync("Main");
            yield return null;
            players = Object.FindFirstObjectByType<LocalPlayers>();
            flow = Object.FindFirstObjectByType<GameFlowController>();
            Assert.That(flow.State, Is.EqualTo(GameFlowState.Intro));
            foreach (var ending in GameContext.Config.AllEndings)
            {
                string key = "ending_found_" + ending.Id;
                found[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
                string bestKey = "ending_best_" + ending.Id;
                bests[bestKey] = PlayerPrefs.HasKey(bestKey) ? PlayerPrefs.GetFloat(bestKey) : (float?)null;
            }
        }

        private static string FlavorText()
        {
            var view = Object.FindFirstObjectByType<FlavorMessageView>();
            var text = Reference<TMP_Text>(view, "text");
            return text.gameObject.activeInHierarchy ? text.text : string.Empty;
        }

        private static void AssertAbove(FlavorMessageView view, RectTransform prompt)
        {
            var message = new Vector3[4];
            var below = new Vector3[4];
            view.Panel.GetWorldCorners(message);
            prompt.GetWorldCorners(below);
            Assert.That(view.Panel.gameObject.activeInHierarchy, Is.True, "The message is showing.");
            Assert.That(message[0].y, Is.GreaterThanOrEqualTo(below[1].y - 0.01f),
                $"The message must sit above {prompt.name}, not on it.");
        }

        private static void AssertTextFits(FlavorMessageView view)
        {
            var label = Reference<TMP_Text>(view, "text");
            label.ForceMeshUpdate();
            Assert.That(label.textBounds.size.y, Is.LessThanOrEqualTo(label.rectTransform.rect.height + 0.5f),
                "The text stays inside its bubble.");
        }

        private static string PromptText(RectTransform prompt) =>
            prompt.GetComponentInChildren<TMP_Text>(true).text;

        private static T[] References<T>(Object owner, string field) where T : Object
        {
            using var data = new SerializedObject(owner);
            var array = data.FindProperty(field);
            var result = new T[array.arraySize];
            for (int index = 0; index < result.Length; index++)
                result[index] = (T)array.GetArrayElementAtIndex(index).objectReferenceValue;
            return result;
        }

        private static void Place(InputReader input, Vector3 position)
        {
            input.transform.position = position;
            var body = input.GetComponent<Rigidbody2D>();
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        private static void PadTap(Gamepad pad, GamepadButton button)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button));
            InputSystem.Update();
            InputSystem.QueueStateEvent(pad, default(GamepadState));
            InputSystem.Update();
        }

        private static IEnumerable<string> Texts(GameObject card) =>
            card.GetComponentsInChildren<TMP_Text>(true).Select(text => text.text);

        private static T Reference<T>(Object owner, string field) where T : Object
        {
            using var data = new SerializedObject(owner);
            return (T)data.FindProperty(field).objectReferenceValue;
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
            string folder = Path.Combine(Path.GetDirectoryName(project), "Hackathon2026", "Logs", "C09-evidence");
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
    }
}
#endif
