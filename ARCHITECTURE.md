# ARCHITECTURE.md

Technical design of the game. Content and story are in `IDEA.md`.

Status: v1.2, 2026-11-28. Covers the vertical slice (Milestone 1) and the extension points for the full game.
v1.2: content follows the v3 diagram (3 stations with 3/2/3 options, 6 endings). See IDEA.md §8-§10 and §5.13 below.

---

## 1. Decisions this design is built on

| # | Decision |
|---|---|
| D1 | Core loop: the player may change any task's choice at any time. The run ends only when the player **submits at the door**. |
| D2 | Single player has no timer. Co-op challenges can use a countdown and restart on timeout. |
| D3 | **One shared room.** Two visual layers: `Now` and `Future`. Travel = screen fade + layer swap. |
| D4 | Time travel trigger: a **pink beanbag**. It has no task. |
| D5 | Future is **view-only**. Tasks and the door work only in the Now. |
| D6 | Randomness: per run, a task with `randomizeMapping` shuffles its options onto its consequences. In v3 only the outlet shuffles; the AI and AC stations are fixed. Endings are **fixed rules over consequences**, never over raw options. |
| D7 | Each co-op player uses a gamepad, the whole keyboard, or one side of a shared keyboard. Each of these is its own Input System scheme (`ControlLayout`). |
| D8 | Single player or two local players, selected at the intro (see §10). |
| D9 | Art: one sprite per object. No tilemap required. |
| D10 | 1 developer, code written by Codex. Codex also works **inside the Unity editor** through its editor integration: it creates and wires scenes, prefabs and assets through editor tools, never by hand-editing Unity YAML text. The human runs the in-engine check for every step. |
| D11 | Restart reloads the scene. Local mode and both players' devices carry over in memory. `PlayerPrefs` stores ending progress. |
| D12 | The camera follows the solo player or co-op midpoint with light smoothing, clamped to the room. In the Future the player walks around to see the consequences. |
| D13 | A task has **2 to 6 options** (`TaskDefinition.MinOptions` = 2, `MaxOptions` = 6). The option count is data, never a constant in gameplay code. |

## 2. Tech baseline

- Unity `6000.3.9f1`, URP with the **2D Renderer** (`Assets/Settings/Renderer2D.asset`).
- Input System only (`activeInputHandler: 1` in ProjectSettings). `UnityEngine.Input` is never used.
- Pixel Perfect Camera (URP). The camera follows the player, clamped to the room bounds (`CameraFollow`). The room is bigger than one screen.
- UI: uGUI + TextMeshPro. UI does **not** use the uGUI `EventSystem` for navigation. All UI reads input through `InputReader` (§5.3).
- Tests: Unity Test Framework, EditMode tests for pure logic only.
- `Assets/InputSystem_Actions.inputactions` is the project-wide default asset. The game reads `GameControls.inputactions` instead.

## 3. Folder structure

```
Game-Changers/                      repo root (Codex working directory)
├─ CLAUDE.md  ARCHITECTURE.md  IDEA.md
├─ tools/audio/                     music and sound generator (Python)
└─ Hackathon2026/                   Unity project
   └─ Assets/
      ├─ _Game/                     everything we own lives here
      │  ├─ Scripts/
      │  │  ├─ GameChangers.Runtime.asmdef
      │  │  ├─ Audio/               AudioService, SoundBank, CueLimiter
      │  │  ├─ Juice/               StationJuice, EndingShake, FootstepAudio
      │  │  ├─ Core/                GameEvents, GameContext, GameBootstrap, GameConfig
      │  │  ├─ Model/               TaskDefinition, ConsequenceDefinition, RunSetup, Run
      │  │  ├─ Input/               InputReader, InputMode
      │  │  ├─ Player/              PlayerMotor, PlayerInteractor, CharacterDefinition/Roster, CharacterCast, CastPlanner (pure), SleepingCharacter, PartySelection, SleeperTalk, SleepTalk (pure), SleepTalkTable
│  │  ├─ CameraRig/           CameraFollow
      │  │  ├─ Interaction/         Interactable, InteractionContext, InteractionPrompt
      │  │  ├─ Tasks/               TaskStation, TaskPopupHost, TaskPopupBase
      │  │  │  ├─ Popups/           ChoiceListPopup, ChallengePopup, DialPopup, CoopHelperPopup
      │  │  │  └─ Challenges/       MashMeter, KeySequenceModel, TimingNeedle, ChargeGauge (pure logic) + settings types
      │  │  ├─ TimeTravel/          TimeLayer, TimeTravelSystem, TimeTravelSpot, RoomLayerSwitcher, NapBudget (pure)
      │  │  ├─ Future/              ConsequenceView, ComboView (stretch)
      │  │  ├─ Endings/             EndingDefinition, EndingEvaluator, EndingProgress (found + records), SubmitDoor, EndingScreen, RunTime
      │  │  ├─ Flow/                GameFlowState, GameFlowController, RunClock (pure)
      │  │  ├─ UI/                  ScreenFader, ConfirmDialog, IntroScreen (mode menu), EndingGallery, CharacterSelectScreen
      │  │  ├─ DebugTools/          DebugOverlay
      │  │  └─ Demo/                DemoControls (hold for main menu, release reset combo), HoldTimer (pure)
      │  ├─ Editor/                 GameChangers.Editor.asmdef: editor-only tools (namespace GameChangers.EditorTools)
      │  ├─ Tests/
      │  │  ├─ EditMode/            GameChangers.Tests.EditMode.asmdef + tests
      │  │  └─ PlayMode/            scene tests driven by virtual keyboard and gamepad (InputTestFixture)
      │  ├─ Data/                   ScriptableObject assets (created in the editor)
      │  │  ├─ Audio/              SoundBank.asset
      │  │  ├─ GameConfig.asset
      │  │  ├─ Tasks/  Consequences/  Endings/
      │  ├─ Input/                  GameControls.inputactions
      │  ├─ Prefabs/                Player/  Interactables/  Popups/  UI/
      │  ├─ Art/
      │  │  ├─ Audio/              Sfx/ and Music/ (generated WAVs)
      │  │  ├─ Animations/         OutletFire (two-frame flame loop on the Future table)
      │  │  └─ Sprites/             Characters/  Now/  Future/  UI/
      │  │     └─ Placeholders/V3/  generated placeholder sprites (swap = replace the PNG, keep the .meta)
      │  └─ Scenes/                 Main.unity
      └─ (sandbox folders, untouched)
```

Namespaces match folders: `GameChangers.Core`, `GameChangers.Model`, `GameChangers.Input`, `GameChangers.Player`, `GameChangers.CameraRig`, `GameChangers.Interaction`, `GameChangers.Tasks`, `GameChangers.TimeTravel`, `GameChangers.Future`, `GameChangers.Endings`, `GameChangers.Flow`, `GameChangers.UI`, `GameChangers.DebugTools`, `GameChangers.EditorTools` (editor only).

## 4. Scene layout (`Main.unity`)

```
Main
├─ Systems              GameBootstrap, GameFlowController, TimeTravelSystem
├─ Main Camera          Camera + PixelPerfectCamera + CameraFollow (target = Player)
├─ Room
│  ├─ Shared            LOGIC ONLY: wall/furniture colliders, interactable triggers,
│  │                    PlayerSpawn. No SpriteRenderers.
│  │   ├─ Station_Socket     (TaskStation)
│  │   ├─ Beanbag            (TimeTravelSpot)
│  │   └─ Door               (SubmitDoor)
│  ├─ Layer_Now         VISUALS ONLY: sprites of the room in the Now
│  └─ Layer_Future      VISUALS ONLY: sprites of the room in the Future + ConsequenceViews
├─ Player               prefab: PlayerInput, InputReader, PlayerMotor, PlayerInteractor; child Visual (sprite)
├─ (Room/Sleepers)      visual-only students who were not picked; shown in both times (the NPC student is disabled)
└─ UI                   Canvas (Screen Space - Overlay)
   ├─ InteractionPrompt
   ├─ FlavorMessageView
   ├─ TaskPopupHost     (popup instances spawn under it)
   ├─ IntroScreen       logo, Single Player / Co-op / Endings buttons, EndingGallery, waiting Back button
   ├─ CharacterSelect   panel; the CharacterSelectScreen component sits on UI itself
   ├─ ConfirmDialog
   ├─ EndingScreen      ResultCard with the Replay button
   ├─ DemoControls      quit bar and reset toast
   ├─ ScreenFader       (top-most)
   └─ DebugOverlay
```

**The layer rule:** `Shared` has colliders and logic, no visuals. `Layer_Now` / `Layer_Future` have visuals, no colliders, no logic other than view scripts. So both times always share the same layout, and swapping a layer never breaks collision.

Rendering conventions:
- Sorting layers (bottom → top): `Floor`, `Objects`, `FX`. UI is a Canvas.
- **Floor and walls are background:** sorting layer `Floor` (floor = order 0, walls = order 1), any pivot, no Y-sorting. Only free-standing objects (furniture, characters, props) go on `Objects` with a bottom-center pivot.
- Top-down depth = **Y-sorting**: objects lower on screen draw in front. Example: the player walks "behind" a desk when above it and "in front" when below it. Set in `Renderer2D.asset`: Transparency Sort Mode = Custom Axis, axis = (0, 1, 0). Sprites on `Objects` use Sprite Sort Point = Pivot, pivot at the bottom-center.
- One pixels-per-unit (PPU) value for all sprites. Assumed **32**. Change it once in the art import settings if the artist works in another size.
- Physics layers: `Player`, `Walls`, `Interactable`.

## 5. Systems

### 5.1 Module map

```
                 ┌──────────────┐
                 │  GameConfig  │ (SO: tasks, endings, seed)
                 └──────┬───────┘
                        │ read by
┌──────────┐     ┌──────▼───────┐       ┌──────────────────┐
│  Input   │     │ GameBootstrap│──────▶│   GameContext    │ (static read-only access:
│InputReader│    └──────────────┘ fills │ Config, Run,     │  Config, Run, TimeTravel)
└────┬─────┘                            │ TimeTravel       │
     │ intents                          └────────▲─────────┘
┌────▼─────┐  Interact(ctx)  ┌──────────────┐    │ reads
│  Player  │────────────────▶│ Interactable │────┘
│Motor/    │                 │  TaskStation │──▶ TaskPopupHost ──▶ Popup (mini-game)
│Interactor│                 │  Beanbag     │──▶ TimeTravelSystem       │ result
└──────────┘                 │  Door        │──▶ GameEvents.Submit…     ▼
                             └──────────────┘               Run.SetChoice + ChoiceChanged
                                                                        │
            GameEvents (static, typed C# events) ◀──────────────────────┘
                 │
   ┌─────────────┼───────────────┬──────────────────┬──────────────┐
   ▼             ▼               ▼                  ▼              ▼
GameFlow   ConsequenceView  RoomLayerSwitcher  InteractionPrompt  EndingScreen
Controller (Future visuals) (Now/Future roots) (UI)               (UI)
```

Arrows point from caller to callee. Views only listen. Views never write state.

### 5.2 Core

| Type | Kind | Responsibility |
|---|---|---|
| `GameConfig` | ScriptableObject | Lists `TaskDefinition[] tasks`, `EndingDefinition[] endings` (priority order), `EndingDefinition fallbackEnding`, `int seed` (0 = random each run). |
| `GameBootstrap` | MonoBehaviour, `[DefaultExecutionOrder(-1000)]` | In `Awake`: builds the `Run` from `GameConfig`, fills `GameContext`. The only writer of `GameContext`. Serialized refs: `GameConfig`, `TimeTravelSystem`. |
| `GameContext` | static class | Read-only access to the run's shared objects: `Config`, `Run`, `TimeTravel`. Reset on `SubsystemRegistration`. |
| `GameEvents` | static class | All cross-system events (§6). Typed C# events plus `Raise…` methods. Reset on `SubsystemRegistration`. |

Why static C# events and not ScriptableObject event channels: SO channels need manual inspector wiring for every listener. Codex cannot do that wiring, and a missed link fails silently. Static typed events need no wiring and are checked at compile time. The cost is global state, so §8 limits who may raise which event.

### 5.3 Input

- `Assets/_Game/Input/GameControls.inputactions`. Action maps:
  - `Player`: `Move` (Vector2), `Interact` (Button).
  - `UI`: `Navigate` (Vector2), `Submit` (Button), `Cancel` (Button). Mini-games add actions here when they need them (e.g. `Mash`).
  - `Debug`: `ToggleOverlay` (F1), `ResetProgress` (F9). Always enabled in editor and development builds.
- Keyboard uses WASD or arrows, E, Space, or Enter to interact and submit, and Esc to cancel. Gamepad uses the left stick or D-pad, South to interact and submit, and East to cancel. On a shared keyboard the left player has WASD, E or Space, and Esc; the right player has arrows, Enter, and Backspace. Debug bindings are keyboard-only.
- `InputReader` publishes per-player action values and events. `LocalPlayers` handles intro gamepad actions, the co-op lobby, device pairing, and restart continuity.
- `GameFlowController` assigns each reader its mode from the shared phase and the owner of any popup or dialog. Each interaction and modal receives its reader explicitly.

### 5.4 Player

- `PlayerMotor`: top-down movement. `Rigidbody2D` Dynamic, gravity 0, rotation frozen, interpolate on. Sets `linearVelocity` from `InputReader.Move` in `FixedUpdate`. Speed is 0 when the mode is not `Gameplay`.
- `PlayerInteractor`: each `FixedUpdate` runs a non-allocating `Physics2D.OverlapCircle` on the `Interactable` layer around the player's feet. From the hits available in the current `TimeLayer`, it picks the closest one as the **focus**. It uses a query instead of trigger callbacks because the player body has several colliders, and trigger callbacks would arrive twice. Raises `GameEvents.InteractionFocusChanged(this, focus)`. On `InteractPressed`, calls `focus.Interact(context)`.
- `CameraFollow` (`GameChangers.CameraRig`, on Main Camera): follows the solo target or co-op midpoint in `LateUpdate` with `SmoothDamp`, clamped so the view never leaves `roomBounds` (a serialized world-space `Rect`). On an axis where the room is smaller than the view, it centers on the room.

### 5.5 Interaction

- `Interactable` (abstract MonoBehaviour): `string PromptText`, `TimeLayerMask AvailableIn`, `bool CanInteract(TimeLayer)`, `abstract void Interact(InteractionContext ctx)`. It needs a trigger `Collider2D` on the `Interactable` layer.
- `InteractionContext` (struct): `InputReader Input`, `Transform Actor`.
- `InteractionPrompt` (UI view): shows "E: Charge the laptops" for the current focus and hides when the focus is null. Co-op has two color-coded, device-labeled prompts.
- Concrete interactables: `TaskStation` (Now only), `TimeTravelSpot` (Now + Future), `SubmitDoor` (Now only), and `FlavorInteractable` (Now only). Flavor lines advance per object and reset on scene reload.

### 5.6 Run model (pure logic, no MonoBehaviour)

Namespace `GameChangers.Model`. Not `GameChangers.Run`: a namespace with the same name as the `Run` class breaks compilation (CS0118).

```
ConsequenceDefinition : ScriptableObject   e.g. "RoomOnFire", "LaptopsCharged"
  string id, string displayName

TaskDefinition : ScriptableObject          e.g. "ChargeLaptops"
  string id, string displayName
  string[] optionLabels                    2..6 entries: "Top socket", "Middle socket", "Bottom socket"
  ConsequenceDefinition[] consequencePool  same length, all distinct: { RoomOnFire, PowerOut, LaptopsCharged }
  int OptionCount => optionLabels.Length
  bool randomizeMapping = true             false = option i always gives pool[i]
  bool isOptional = false                   true = the task can stay unset on submission
  TaskPopupBase popupPrefab

RunSetup        built once per run from GameConfig + System.Random(seed)
  ConsequenceDefinition GetConsequence(TaskDefinition task, int option)
  // randomizeMapping: Fisher-Yates shuffle of a copy of the pool (any length 2..6).
  // Tasks are processed in GameConfig order, so one seed always gives the same mapping.

Run
  RunSetup Setup
  bool TryGetChoice(TaskDefinition task, out int option)
  void SetChoice(TaskDefinition task, int option)       // overwrite allowed (D1)
  bool AllTasksChosen                                  // Each non-optional task has a choice.
  bool HasConsequence(ConsequenceDefinition c)
  IReadOnlyCollection<ConsequenceDefinition> ActiveConsequences
```

Example run: the seed shuffles `ChargeLaptops` so that "Top socket" → `RoomOnFire`. The player picks Top. `Run.HasConsequence(RoomOnFire)` is now true. The Future layer shows fire. The player goes back and picks Bottom. Fire is gone.

`Run` and `RunSetup` are plain C# so they can be unit-tested without the engine.

### 5.7 Tasks (pop-ups / mini-games)

- `TaskStation : Interactable` holds a `TaskDefinition`. `Interact` → `TaskPopupHost.Open(task, ctx.Input)`. It finds the host through a serialized reference.
- `TaskPopupHost` (on the UI canvas): instantiates `task.popupPrefab`, passes in the current choice (if any), and raises `PopupOpened(task)`. When the popup finishes:
  - result → `GameContext.Run.SetChoice(task, option)`, then `GameEvents.RaiseChoiceChanged(task, option)`;
  - cancel → no change.
  Then it destroys the popup and raises `PopupClosed(task)`. **`TaskPopupHost` is the only caller of `Run.SetChoice`.**
- `TaskPopupBase` (abstract MonoBehaviour), the contract of every mini-game:
  ```
  void Begin(TaskDefinition task, int? currentChoice, InputReader input)
  event Action<int> Completed     // option index 0 .. task.OptionCount - 1
  event Action Cancelled
  ```
  A popup knows nothing about `Run`, the Future, or endings. It only turns input into an option index.
- v3: `ChoiceListPopup`, a generic vertical list of `task.OptionCount` buttons. The AI station and the AC dial use `ChallengePopup` (below) and fall back to this list if their challenges are cut.

New mini-game = new `TaskPopupBase` subclass + prefab. Nothing else changes.

**Effort challenges** (IDEA §8.7, decided 2026-11-28):

- A challenge turns effort into a commit. It never picks the outcome by skill. Success → `Complete(option)`. Fail or Esc → the popup returns to its list, or `Cancel()` from the list. Nothing else changes.
- `ChallengePopup : TaskPopupBase`: phase 1 is the option list. Phase 2 runs the challenge configured for the chosen option. If the chosen option is already `CurrentChoice`, or has no challenge, it completes at once.
- Challenge settings are data on the popup prefab: `OptionChallenge[]` (one entry per option; `ChallengeKind` None / Mash / KeySequence / Timing). Code branches on `ChallengeKind`, never on a task or asset.
- Challenge logic is pure C# with EditMode tests: `MashMeter`, `KeySequenceModel` (Step 12b), `TimingNeedle` (12c), `ChargeGauge` (13b). All four are built. They use `System.Random`, never `UnityEngine.Random`.
- A challenge popup stays sealed (rule 6): it reads input only through `TaskPopupBase` hooks. Hold/Charge uses a release hook: `InputReader.SubmitReleased` + `SubmitHeld` and a matching `TaskPopupBase.OnSubmitReleased` (Step 13b).
- `DialPopup : TaskPopupBase` is a selector challenge with no option list: press E inside the popup to start charging, release to lock the zone under the needle. A serialized `zoneOptions` array maps zones to option indices (AC: Cold, Off, Hot = options 0, 2, 1). Esc while charging aborts, Esc while idle closes. Station popups: Socket = `ChallengePopup` (Timing), AI = `ChallengePopup` (KeySequence / Mash), AC = `DialPopup`.
- `ChoiceListPopup` stays as the no-challenge fallback for any station. Authored co-op time limits drive `ChallengeCountdown` and the pure `ChallengeTimer`. A timeout suspends challenge input during the banner and restarts the attempt without writing to the run. Key sequences use five to eight arrows with no adjacent repeats.

**Co-op station sessions** (IDEA §13.2, C04 phase 3):

- `TaskPopupHost.requireHelper` (true in `Main`) turns on sessions. They apply only in co-op and only to challenge popups (`ChallengePopup`, `DialPopup`). Single player and no-challenge popups (whiteboard) take the independent path: one popup per reader, commit on `Completed`.
- `StationSession` (pure, EditMode-tested) is the session state machine: `Picking` → `WaitingForHelper` → `Running` → `Succeeded` or `Cancelled`. `Pick`, `Join`, `FinishOwner`, `FinishHelper`, `Retry` (timeout) and `Cancel` drive it. `TryTakeCommit` hands out the commit once, and never after a cancel. Re-picking the current option or an option with no challenge goes straight to `Succeeded`.
- `TaskPopupHost` keeps one active session. The first reader is the owner, a second reader at the same station is the helper, and any other station returns `BlockedStationPrompt` ("Finish X first"). An owner may start a session while the partner has an independent popup open; the partner joins after closing it.
- Owner: the station's own popup, started through `BeginShared` (pick-only first, then the challenge for `SelectedOption`). Helper: `CoopHelperPopup`, configured by the host with a `HelperChallenge` and, for Key Sequence, the owner's sequence to avoid at every position. Its `Completed(0)` means "helper done". Waiting and reset states reuse `CoopHelperPopup` with text only.
- Helper settings are data: `OptionChallenge.helper` per option on `ChallengePopup`, `DialPopup.helper` for the dial. `HelperChallenge` holds the kind (Mash / KeySequence / HoldBalance), its co-op time limit and the Mash and Hold & Balance tuning. `HoldBalanceModel` is pure and EditMode-tested.
- One shared `CoopSessionCountdown` (a `ChallengeCountdown`) covers both players with the smaller of the two limits. Timeout → `Retry` and both popups are rebuilt with fresh content. Esc from either popup → `Cancel`, no commit. `V3ContentBuilder` refuses to build when the helper prefab, the countdown prefab or a helper kind is missing.

### 5.8 Time travel

- `TimeLayer { Now, Future }`. `TimeLayerMask` is a `[Flags]` version for `Interactable.AvailableIn`.
- `TimeTravelSystem` (Systems object): owns `CurrentLayer`. `Travel()`:
  1. raise `TravelStarted`;
  2. `ScreenFader.FadeOut`;
  3. flip `CurrentLayer`, raise `TimeLayerChanged(layer)`;
  4. `ScreenFader.FadeIn`;
  5. raise `TravelFinished`.
  It ignores calls while a travel is running.
- `TimeTravelSpot : Interactable` (the pink beanbag) calls `GameContext.TimeTravel.Travel()`.
- `RoomLayerSwitcher` (on `Room`): on `TimeLayerChanged`, activates `Layer_Now` or `Layer_Future`.
- `ScreenFader` (UI): full-screen `CanvasGroup`. Coroutine fades with unscaled time. Duration is serialized (default 0.35 s per half).

### 5.9 Future consequences

- `ConsequenceView` (on a holder object inside `Layer_Future`): holds a `ConsequenceDefinition`, `GameObject[] targets` and `bool invert`. The targets are children of the holder, **never the holder itself**: a component that deactivates its own GameObject can never turn back on. Targets are active while `Run.HasConsequence(c)` is true (or false, when `invert`). It refreshes in `OnEnable` and `Start`, because `Layer_Future` is inactive most of the time and misses events, and on `ChoiceChanged`.
- Props that sit *on* furniture (laptops on a desk) get a `SortingGroup` on their parent, placed just below the furniture's pivot, so the whole group Y-sorts as one object in front of the furniture.
- Several views can be active at once. That gives stacking: fire + wrecked room together.
- The "default Future" room = the Future sprites that have no `ConsequenceView`.
- The NPC's Future look (exhausted, crying) is also a `ConsequenceView`.
- `TaskUnsetView`: shows its targets while a task has no choice yet (the station's default Future look). Same holder + child-targets rule as `ConsequenceView`.
- v3 zone rule: each station's views touch only its own screen zone (IDEA §10.1). Station 3 owns the NPC's look. So any 3 views can stack.
- `ComboView` `STRETCH` (IDEA §10.3): like `ConsequenceView`, but takes `ConsequenceDefinition[] requiresAll`. Shows an ending cue (butterfly on the window) only when the whole record is set.

### 5.10 Endings

```
EndingDefinition : ScriptableObject
  string id                         stable key for PlayerPrefs
  string title, [TextArea] body
  Sprite art
  bool artIncludesTitle             the art already shows the title, so EndingScreen hides its title text
  int galleryOrder                  1-6, the order in the menu's EndingGallery
  string galleryHint                the riddle on the darkened card until the ending is found
  EndingTone tone                   Good | Bad | Secret (drives the ending stinger). Maybe Mixed for ending I (IDEA Q33)
  ConsequenceDefinition[] requiresAll
  ConsequenceDefinition[] forbids

EndingEvaluator (static, pure)
  EndingDefinition Evaluate(Run run, IReadOnlyList<EndingDefinition> ordered, EndingDefinition fallback)
  // first ending in `ordered` whose requiresAll are all active and forbids are all inactive; else fallback
```

- Order in `GameConfig.endings` = priority. Put the secret ending first, the wins next, the softer losses after. `fallbackEnding` = Basic Lose.
- Example (v3): Secret = requires `RoomOnFire`, `AiDrankWater`, `AcOffWindowOpen`. Any record that is not one of the 5 named ones falls to Basic Lose. Full table in §5.13.
- `EndingProgress` (static): `MarkFound(ending)`, `IsFound`, `FoundCount(config)`, `ResetAll()`, all in `PlayerPrefs` (`ending_found_<id>`). Records: `BestSeconds(ending)` and `RecordTime(ending, seconds)` (true for a first or faster time) in `ending_best_<id>`. `ResetAll` clears both. PlayMode fixtures that reach an ending save and restore both keys.
- Run clock: `GameFlowController` ticks a pure `RunClock` with unscaled time in every state except `Intro` and `Ending` (`RunSeconds`). On "Yes" it records the time and passes `RunTime.EndingLine(seconds, previousBest, newRecord)` to `EndingScreen.Show`, which prints it under the found counter.
- `SubmitDoor : Interactable`. If `!Run.AllTasksChosen`, its prompt reads "Finish all tasks first" and `Interact` does nothing. Otherwise `Interact` raises `SubmitRequested`.
- `EndingScreen` (UI widget): `GameFlowController` calls `Show(ending, found, total, input, onContinue)`. It shows the art, the title (unless `artIncludesTitle`), the body (hidden when empty) and "X / N endings found". The hint is "Press E to play again" for every tone. Submit or the Replay button → `onContinue` (called once) → the flow reloads `Main`. `V3ContentBuilder` sets `galleryOrder` and `artIncludesTitle` (true for the official art of I-IV, false for an override such as V's `ThisIsFine.png` or a placeholder).
- `ConfirmDialog` (UI widget, generic): `Show(message, input, onResult)`. Navigate picks Yes/No (default No), Submit confirms, Cancel = No.
- v3: each named ending requires exactly one consequence per station, so endings never overlap and their order does not matter. Only the fallback is special.
- Lose line `STRETCH` (IDEA §9.5, Q35): `EndingScreen` can show a per-record line for the fallback. Data: a `LoseLineTable` SO with 13 rows (3 consequences → text). No code names a record.

### 5.11 Game flow (state machine)

A **state machine** means the game is always in exactly one named state. Each state allows certain inputs and transitions. That stops bugs like "the player walks while a popup is open".

```
            Submit                           popup done/cancel
  ┌───────┐ ───▶ ┌──────────┐ ◀────────────────────────── ┌─────────┐
  │ Intro │      │ Explore  │ ───── PopupOpened ─────────▶│  Popup  │
  └───────┘      │(Now or   │                             └─────────┘
                 │ Future)  │ ───── TravelStarted ───────▶┌───────────┐
                 │          │ ◀──── TravelFinished ────── │ Traveling │
                 │          │                             └───────────┘
                 │          │ ───── SubmitRequested ─────▶┌───────────────┐
                 │          │ ◀──── "No" ──────────────── │ ConfirmSubmit │
                 └──────────┘                             └───────┬───────┘
                                                          "Yes"   │ evaluate
                                                                  ▼
                                                           ┌──────────┐ Submit
                                                           │  Ending  │ ──▶ reload scene
                                                           └──────────┘
```

| State | Input mode | Notes |
|---|---|---|
| `Intro` | UI | `IntroScreen` menu (Single Player / Co-op / Endings gallery), then `CharacterSelectScreen` → Explore. Shown on the first launch only: a restart skips it (a static flag, reset on `SubsystemRegistration`). |
| `Explore` | Gameplay | Walk and interact. The time layer (Now/Future) is a separate axis owned by `TimeTravelSystem`. |
| `Popup` | UI | A task mini-game is open. |
| `Traveling` | None | Fade running. |
| `ConfirmSubmit` | UI | "Submit your project? Yes / No" via `ConfirmDialog`. |
| `Ending` | UI | `EndingScreen` visible. |

`GameFlowController` is the **only** owner of the flow state. It listens to events, changes state, raises `FlowStateChanged` and applies per-player input modes, and on "Yes" calls `EndingEvaluator`, `EndingProgress.MarkFound`, then raises `EndingReached`. It contains no gameplay logic beyond that.

### 5.12 Debug tools

`DebugOverlay` (editor + development builds only). F1 shows the seed, each task's option → consequence mapping, the current choices, active consequences, and the ending the run would get right now. For that preview it may call the pure `EndingEvaluator` (read only). Only `GameFlowController` turns an evaluation into the run's actual ending, calls `EndingProgress.MarkFound` and restarts. F9 resets ending progress, so each judge starts at "0 of N".

### 5.13 v3 content map (data only, no code)

Asset names for the editor. IDs match IDEA §8.

| Task asset | Options (labels) | Consequence pool | randomizeMapping |
|---|---|---|---|
| `Tasks/ChargeLaptops` | Top / Middle / Bottom socket | `RoomOnFire` (1), `PowerOut` (2), `LaptopsCharged` (3) | true |
| `Tasks/BuildProject` | Prompt the AI / Code it myself | `AiDrankWater` (4), `RoomTrashed` (5) | false |
| `Tasks/SetTemperature` | Cold / Hot / Off | `RoomCold` (6), `RoomHot` (7), `AcOffWindowOpen` (8) | false |

| Ending asset | requiresAll | Tone |
|---|---|---|
| `Endings/WinWithAi` (I) | LaptopsCharged, AiDrankWater, RoomCold | Good (or Mixed, Q33) |
| `Endings/WinGetJob` (II) | LaptopsCharged, RoomTrashed, RoomCold | Good |
| `Endings/ButterflyTornado` (III) | RoomOnFire, AiDrankWater, AcOffWindowOpen | Secret |
| `Endings/LoseWellFed` (IV) | PowerOut, RoomTrashed, RoomHot | Bad |
| `Endings/BeatenUp` (V) | RoomOnFire, RoomTrashed, RoomHot | Bad |
| `Endings/BasicLose` (VI) | fallback | Bad |

- Existing slice assets are reused: `LaptopsCharged`, `RoomOnFire`, `BasicLose`. The slice's `Win` becomes `WinGetJob` (rename the asset in the editor, keep its `id` stable or reset progress with F9).
- EditMode test: a table test over all 18 records → expected ending (IDEA §9.5).

## 6. Events (`GameEvents`)

| Event | Payload | Raised only by | Typical listeners |
|---|---|---|---|
| `InteractionFocusChanged` | `PlayerInteractor`, `Interactable` (nullable) | `PlayerInteractor` | `InteractionPrompt` |
| `FlavorLineShown` | `Interactable` source, `string` line | `FlavorInteractable` | `FlavorMessageView` |
| `PopupOpened` / `PopupClosed` | `TaskDefinition`, owning `InputReader` | `TaskPopupHost` | `GameFlowController` |
| `ChoiceChanged` | `TaskDefinition`, `int` | `TaskPopupHost` | `ConsequenceView`, `SubmitDoor`, `DebugOverlay` |
| `TravelStarted` / `TravelFinished` | `TimeLayer` (target) | `TimeTravelSystem` | `GameFlowController` |
| `TimeLayerChanged` | `TimeLayer` | `TimeTravelSystem` | `RoomLayerSwitcher`, `PlayerInteractor` |
| `SubmitRequested` | `InputReader` (of the actor) | `SubmitDoor` | `GameFlowController` |
| `FlowStateChanged` | `GameFlowState` | `GameFlowController` | UI views |
| `EndingReached` | `EndingDefinition` | `GameFlowController` | `AudioService`, `EndingShake`, `DebugOverlay` |
| `UiCueRaised` | `UiCue`, `float` progress (0–1) | task popups, countdown and modal UI | `AudioService` |

Adding an event = add it to this table first.

## 7. Data flow: one full loop

```
[E] at socket ─▶ PlayerInteractor ─▶ TaskStation.Interact
   ─▶ TaskPopupHost.Open ─▶ PopupOpened ─▶ Flow: Popup, input UI
   ─▶ ChallengePopup: ↑ + Submit ─▶ Completed(0)
   ─▶ Run.SetChoice(ChargeLaptops, 0) ─▶ ChoiceChanged
   ─▶ PopupClosed ─▶ Flow: Explore, input Gameplay
[E] at beanbag ─▶ TimeTravelSystem.Travel ─▶ Traveling ─▶ fade ─▶ TimeLayerChanged(Future)
   ─▶ RoomLayerSwitcher shows Layer_Future; ConsequenceView(RoomOnFire) is on ─▶ fire visible
[E] at beanbag ─▶ back to Now ─▶ re-open socket ─▶ choose ↓ ─▶ fire gone in Future
[E] at door ─▶ SubmitRequested ─▶ ConfirmSubmit ─▶ Yes
   ─▶ EndingEvaluator ─▶ EndingProgress.MarkFound ─▶ EndingReached ─▶ EndingScreen
[Submit] ─▶ reload Main ─▶ new seed, new mapping
```

## 8. Decoupling rules (the anti-spaghetti contract)

1. **One writer per piece of state.** `Run` ← `TaskPopupHost` (solo popups, and the co-op session commit once per `StationSession`). Flow state ← `GameFlowController`. Time layer ← `TimeTravelSystem`. `GameContext` ← `GameBootstrap`. Everyone else reads.
2. **Views never mutate.** A view (prompt, consequence view, ending screen, layer switcher) only listens and shows.
3. **Cross-system calls go through events**, except these direct calls by design: `Interactable.Interact`, `TaskPopupHost.Open`, `TimeTravelSystem.Travel`, and `GameFlowController` → `IntroScreen.Show` / `ConfirmDialog.Show` / `EndingScreen.Show` (modal widgets that need an `InputReader`).
4. **Only `InputReader` and the local join and pairing code touch the Input System.** No `Keyboard.current`, no `Gamepad.current` anywhere else.
5. **Content is data.** Tasks, consequences and endings are ScriptableObjects. Code never names a specific task or ending (no `if (task.id == "ChargeLaptops")`).
6. **Mini-games are sealed boxes.** A popup outputs an option index and may raise a `UiCue` for feedback. It never reads `Run`, `GameContext` or other systems. The co-op helper popup outputs `Completed(0)` = "helper done". Only the host knows about sessions.
7. **No `Find*` calls, no singletons** besides the static `GameContext` / `GameEvents`. Scene references are `[SerializeField]` and wired in the editor.
8. **Subscribe in `OnEnable`, unsubscribe in `OnDisable`.** Read `GameContext` in `Start` or later.
9. **Pure logic stays pure.** `RunSetup`, `Run`, `EndingEvaluator` don't use MonoBehaviour or scene objects, and they have EditMode tests.

## 9. Extension recipes (what changes when content grows)

| Add… | Code change | Editor work |
|---|---|---|
| A task with an existing mini-game type | none | `TaskDefinition` + 2-3 `ConsequenceDefinition` assets, a `TaskStation` in `Shared`, sprites in both layers, `ConsequenceView`s in `Layer_Future`, add it to `GameConfig.tasks` |
| A task with a new mini-game | one `TaskPopupBase` subclass (+ UI actions if needed) | the above + a popup prefab |
| An ending | none | `EndingDefinition` asset, place it in `GameConfig.endings` |
| An optional toggle (built) | `TaskDefinition.isOptional` lets the task stay unset at submission | set the optional flag on the task asset |
| A 4th option on a task (built) | `TaskDefinition` supports up to six options | popup must fit the configured options |
| Gamepad | none for new actions; hint text goes through `TaskPopupBase.SetHint` (or `ControlLabels.Format`) | bindings in `GameControls.inputactions` |
| Juice (sound, sparks, shake) | `AudioService` handles presentation events and UI cues. `StationJuice` listens to commits, `EndingShake` animates the panel, and `FootstepAudio` reads local input and velocity. | Assign generated clips in `SoundBank`. Wire each station to its commit clip and Now-layer particle burst, and assign the bank footsteps to both player prefabs. |

## 10. Local co-op

- Co-op lobby: `LocalPlayers` seats whoever picked Co-op as P1 and the next press on a free device as P2. A mouse click seats nobody, so both press a button. Any pair works: two gamepads, a gamepad and the keyboard in either order, or one keyboard. E or Space takes the left side (`KeyboardLeft`), Enter the right side (`KeyboardRight`). Next to a gamepad, the keyboard player gets the whole keyboard.
- A lost gamepad freezes its player and prompts reconnection.
- Solo device rule: in Single Player, `LocalPlayers` starts P1 on the device that chose Single Player and then switches P1 to the last used keyboard or gamepad. It watches `InputSystem.onEvent` and switches outside event processing. It does not use `PlayerInput` auto-switch, whose global listener count breaks across scene reloads. A solo restart keeps the device. `InputReader.UsesGamepad` and `ControlsChanged` drive the labels. `ControlLabels.Format` maps the authored E/Esc to the keys of the player's `ControlLayout`. `TaskPopupBase.SetHint` relabels open popup hints, and `ConfirmDialog` and `EndingScreen` relabel live.
- Co-op ready check: `TaskPopupHost` opens a station only when both readers pressed Interact at it (`StationReadyCheck`, pure, tested). The first press is the owner. The ready state drops when that player presses again, when their `InteractionFocusChanged` leaves the station, or on travel. `BlockedStationPrompt` shows "P1 ready … (1/2)" and "P1 is waiting at …". Challenge stations with `requireHelper` start a `StationSession` and join the partner as the helper at once. Other stations open the owner popup plus a `CoopHelperPopup` watcher ("P1 is choosing"). Esc on either side closes both. Global travel and modals freeze both players. The modal owner receives UI controls.
- The camera follows the midpoint and applies a soft movement limit. The room is 17.6 × 11 world units and the pixel-perfect reference view is 528 × 296 pixels at 32 PPU.
- Both players must overlap the door after the required tasks are complete. `TaskPopupHost` remains the only writer to the team run.
- Co-op popups use a split layout: P1 left, P2 right, scaled by `TaskPopupHost.coopPopupScale` (0.8) and shifted by `coopPopupOffset` (0.25 of the layer width). Each popup hides its own `TaskPopupBase.backdrop`, and the host shows one shared `CoopBackdrop` (black, 35%) while any co-op popup is open. Single player keeps each popup's own dim and full size.
- Challenge stations need both players: one active `StationSession`, an owner and a helper, one shared countdown, one commit (§5.7). No new events. `PopupOpened` / `PopupClosed` fire per reader for the owner and for the helper or watcher.

## 10c. Students, sleepers and TV

- `Data/Characters`: five `CharacterDefinition` assets (walk frames, idle pose) in a `CharacterRoster`. The `Character*` sprites import at 32 PPU with the foot pivot at 8/64, like the hero's walk frames.
- `CharacterSelectScreen` (on the `UI` object, panel `UI/CharacterSelect`) runs after the intro mode menu. It stores the picks in the static `PartySelection`, so a restart keeps them. `CharacterCast` (`Systems`) runs `CastPlanner` to dress P1/P2 through `PlayerWalkVisual.Apply`. It fills `Room/Sleepers` beds in order: three beanbags, then the desk seat.
- Sleep talk: each bed has a logic twin in `Room/Shared` (`Sleeper_Blue/Green/Orange/Desk`): a trigger with `SleeperTalk : Interactable`, available in both times while its bed holds a character. `Interact` builds a `SleepTalkContext` (layer, required tasks chosen, naps left, active consequences, character id, poke streak), asks the pure `SleepTalk.Pick` for a line from `Data/Characters/SleepTalk.asset` (`SleepTalkTable`), calls `SleepingCharacter.Poke` (1.2 s stir, Zs hidden) and raises `FlavorLineShown`. Pools: Now = start / progress / done (+ no-naps), Future = lines per active consequence id (+ a board quote for `board_line_*`), else quiet. A per-character line is always mixed in. Three pokes within 6 s switch to the annoyed pool. A pick never repeats the previous line.
- Message bar: `FlavorMessageView` shows every flavor line (objects, sleepers, nap notices) as a light speech bubble, so it never reads like the dark "E: …" prompts. It sits above the P1 prompt slot (`reserveAbove`, always reserved, so it does not jump) and climbs above the P2 prompt while that shows (`stackAbove`). The panel height follows the text (`GetPreferredValues` + padding), and a longer line stays up about 1 s more per extra line. Sleeper lines put the student's name on its own line (`SleeperTalk.lineFormat`).
- Naps: `TimeTravelSystem.napsPerRun` (2, 0 = unlimited) drives a pure `NapBudget`. A trip from the Now spends a nap, and the trip back is free. With no naps left, `BlockedReason` = "No naps left this run" and `TimeTravelSpot` buzzes (`UiCue.Wrong`). The spot's prompt counts down "(2 naps left)" in the Now and reads "Wake up in the Now" in the Future. After the last nap the system raises a flavor line on arrival in the Future and again back in the Now.
- Menu: `IntroScreen` keeps one `MenuChoice` (Solo, Coop, Endings). Keyboard, the menu gamepad and the mouse buttons all drive it, and the selected button is tinted. The `EventSystem` sends no navigation events, so a key or pad press never also clicks a button. Endings opens `EndingGallery`, which rebuilds its cards on every `Show` and lays out every `EndingDefinition` with art by `galleryOrder` (three per row). Each card is a grid cell with the art inside an `AspectRatioFitter`. A found card shows the art and "Fastest submit m:ss". A hidden card multiplies the art by `hiddenTint`, which must be tiny because the project renders in linear space, and adds a "?" and `galleryHint`. The heading reads "Endings  X / 6 found". Cancel or Back closes it. `CharacterSelectScreen.Show` takes a `back` callback: Esc / B or its Back button returns to the menu, and `LocalPlayers.CancelMenuJoin` removes a P2 who joined. `PlayerBadge.SetVisible` hides the P1/P2 badges again.
- `TvSet` (`Shared/Tv`, Now only) cycles `SoundBank.TvChannels` and calls `AudioService.SetNowMusicOverride`. The Future keeps `music_future`. `music_now` and `music_future` are 25.6 s hard-techno siblings with equal sample counts, and the Future is about 1 dB louder. `AudioService` keeps the playback position only between loops of equal length, so travel crossfades in place, while a TV channel starts from the top. Switching back to the Now resumes the channel. Like `StationJuice`, it calls `AudioService` directly.

## 10b. Demo builds

- `GameControls` has a `System` map that `InputReader` keeps enabled in every mode and build: `QuitHold` (Esc, gamepad Start) and `ResetProgressCombo` (Ctrl+Shift+F9, a TwoModifiers composite). The `Debug` map (F1, F9) stays development-only.
- `DemoControls` (under `UI/DemoControls` in `Main`) reads `InputReader.QuitHeld` for P1 and P2, runs a `HoldTimer` (2 s, unscaled) while `GameFlowController.CanReturnToMenu` (any state but `Intro`), raises `MenuRequested` and calls `GameFlowController.ReturnToMainMenu`, which clears the restart skip and reloads `Main`, so the intro menu shows again. Nothing calls `Application.Quit`; Alt+F4 closes the window. The combo calls `EndingProgress.ResetAll` and shows a toast. In builds the cursor shows while the mouse moves or clicks and hides after `cursorIdleSeconds` (3 s) of rest, since the menus have mouse buttons.
- `GameChangers/Build/Windows Release` (`EditorTools.WindowsBuild`) builds `Builds/The Hackathon Effect/The Hackathon Effect.exe` from the enabled scenes (zip that whole folder for the demo laptop). It applies the demo player settings: product name "The Hackathon Effect" (window title), full-screen window, native resolution, Alt+Enter, single instance. `Windows Development` keeps F1 and F9.

## 11. Known risks and assumptions

- PPU = 32 is assumed until the artist confirms.
- Codex edits scenes and assets through the editor integration. The human still runs every step's in-engine check. A missed inspector reference must fail loudly: validate in `Awake` with `Debug.LogError` and disable the component.
- Folders are created only when a step first puts a file in them. Empty folders get lost in git.
