# ROADMAP.md

Step-by-step plan. Each step is small, isolated, and ends with a result you can check in the engine.
Design: `ARCHITECTURE.md`. Codex rules: `AGENTS.md`.

## How to use this file

- Work strictly in order. One step per Codex prompt.
- A step is `[x]` only after its **in-engine check** passes.
- Each step lists:
  - **Codex builds:** the code and text assets for that step. Codex touches nothing else.
  - **Editor setup:** editor work by the human (scenes, prefabs, SO assets, inspector wiring).
  - **Done when:** the in-engine check.
- Exact Codex prompts are written per step during development. They are not stored here.

## Status

- **Current step:** Step 18 human checks and Step 10 (the release .exe is built by `GameChangers/Build/Windows Release`: run it on the demo laptop, blind playtest, tag). Step 16 waits for a listening check. Step 15 (art) is open.
- **Current milestone:** M3, juice and demo hardening (M2 content and M4 co-op verified by a human on 2026-11-29)

---

## Milestone 1: Vertical slice (one socket, full loop)

Goal: walk around the room, do the socket task, travel to the Future to see the fire (or no fire), change the choice, submit at the door, get 1 of 2 endings, restart with a new random mapping.

### [x] Step 1: Foundation
- **Codex builds:** `GameChangers.Runtime.asmdef`, `GameChangers.Tests.EditMode.asmdef`, an empty `GameChangers.Core.GameEvents` static class with the `SubsystemRegistration` reset pattern, and one smoke test.
- **Editor setup:** create `Scenes/Main.unity` (2D URP). Static camera with Pixel Perfect Camera. Sorting layers `Floor`, `Objects`, `FX`. Physics layers `Player`, `Walls`, `Interactable`. `Renderer2D.asset`: Transparency Sort Mode = Custom Axis (0, 1, 0). Placeholder room sprites in `Layer_Now`. Add `Main` to Build Settings.
- **Done when:**
  - [x] the project compiles with zero errors and zero warnings from `_Game`
  - [x] Play shows the room filling the screen, pixels crisp (no blur)

### [x] Step 2: Input
- **Codex builds:** `Input/GameControls.inputactions` (maps `Player`, `UI`, `Debug`, keyboard bindings only), `InputMode`, `InputReader`, the `InputModeChanged` event.
- **Editor setup:** an empty `Player` object with `PlayerInput` (actions = GameControls, Behavior = Invoke C# Events) + `InputReader`.
- **Done when:**
  - [x] with a temporary debug toggle on `InputReader`, WASD/arrows log a Move vector; E/Space log Interact; Esc logs Cancel
  - [x] no `UnityEngine.Input` or `Keyboard.current` usage outside `InputReader`

### [x] Step 3: Player (movement, follow camera, interaction)
- **Codex builds:** `PlayerMotor`, `CameraRig/CameraFollow`, `Interactable`, `InteractionContext`, `TimeLayer` + `TimeLayerMask` (enums only), `PlayerInteractor`, `InteractionPrompt`, the `InteractionFocusChanged` event, `DebugLogInteractable`, and the `InputReader.OnDisable` guard (from the Step 2 review).
- **Editor setup:** enlarge the placeholder room to 24 × 14 units. Wall/furniture colliders in `Room/Shared` on `Walls`. Player visual, `Rigidbody2D`, feet collider, no-friction material; save `Prefabs/Player/Player.prefab`. `PlayerSpawn` marker. `CameraFollow` on the camera. UI Canvas + `InteractionPrompt`. 2 test interactables.
- **Done when:**
  - [x] the player moves in 8 directions at constant speed, with no diagonal speed-up
  - [x] walls and furniture block movement; sliding along a wall is smooth, with no sticking
  - [x] Y-sorting: the player is drawn behind the desk when above it, and in front when below it
  - [x] the camera follows smoothly, never shows outside the room, and the player doesn't jitter
  - [x] near an object its prompt shows; walking away hides it; between two objects the closer one wins
  - [x] E logs the focused object's name, once per press

### [-] Step 4: merged into Step 3 (2026-11-28)

### [x] Step 5: Run model + config + debug overlay
- **Codex builds:** `ConsequenceDefinition`, `TaskDefinition`, `GameConfig`, `RunSetup`, `Run`, `GameContext`, `GameBootstrap`, `DebugOverlay` (F1 + F9 stub), and EditMode tests for `RunSetup` / `Run` (seeded mapping is deterministic; `randomizeMapping = false` keeps the order; `SetChoice` overwrites; `HasConsequence`; `AllTasksChosen`).
- **Editor setup:** assets `Consequences/LaptopsCharged`, `Consequences/RoomOnFire`, `Tasks/ChargeLaptops` (labels "Top socket" / "Bottom socket"), `GameConfig`. A `Systems` object with `GameBootstrap`.
- **Done when:**
  - [x] Test Runner → EditMode: all green
  - [x] F1 shows the seed and "Top socket → X, Bottom socket → Y"
  - [x] restarting Play several times shows the mapping changing; with a fixed seed in `GameConfig`, it never changes

### [x] Step 6: Task pop-up framework + socket mini-game
- **Codex builds:** `TaskStation`, `TaskPopupHost`, `TaskPopupBase`, `Popups/SocketTaskPopup`, the `PopupOpened` / `PopupClosed` / `ChoiceChanged` events, `GameFlowState` + `GameFlowController` (states `Explore` and `Popup` only).
- **Editor setup:** `Station_Socket` in `Shared` (socket + charger sprites in `Layer_Now`). The socket popup prefab (panel, 2 socket images, a selection highlight, a hint text). `TaskPopupHost` on the canvas. `GameFlowController` on `Systems`.
- **Done when:**
  - [x] E at the socket opens the popup; the player cannot move while it is open
  - [x] ↑/↓ moves the highlight; E/Enter plugs in and closes; Esc closes without changing anything
  - [x] F1 shows the new choice; reopening shows the current choice highlighted; picking the other socket overwrites it
  - [x] the room shows no change in the Now (by design)

### [x] Step 7: Time travel
- **Codex builds:** `TimeTravelSystem`, `TimeTravelSpot`, `RoomLayerSwitcher`, `UI/ScreenFader`, the `TravelStarted` / `TimeLayerChanged` / `TravelFinished` events, the `Traveling` flow state, and the `PlayerInteractor` filter by time layer.
- **Editor setup:** the pink `Beanbag` in `Shared` (sprites in both layers). `Layer_Future` with a "default Future" room (placeholder: tinted copies of the Now sprites). `ScreenFader` at the top of the canvas. Wire `TimeTravelSystem` into `GameBootstrap`.
- **Done when:**
  - [x] E on the beanbag: fade out → Future room → fade in; again: back to Now
  - [x] the player keeps the same position across travel and cannot move during the fade
  - [x] in the Future the socket shows no prompt; the beanbag does
  - [x] spamming E on the beanbag never breaks the fade or double-travels

### [x] Step 8: Future consequences
- **Codex builds:** `Future/ConsequenceView`.
- **Editor setup:** in `Layer_Future`: a fire object with `ConsequenceView(RoomOnFire)` and a "laptops charged" object with `ConsequenceView(LaptopsCharged)`.
- **Done when:**
  - [x] before any choice, the Future shows the default room only
  - [x] the choice mapped to `RoomOnFire` (check F1) → Future shows fire; the other choice → fire gone, laptops charged
  - [x] changing the choice while standing in the Now updates the Future the next time you travel

### [x] Step 9: Submit, endings, restart
- **Codex builds:** `EndingDefinition`, `EndingEvaluator` (+ EditMode tests: priority order, `requiresAll`, `forbids`, fallback), `EndingProgress`, `SubmitDoor`, `UI/ConfirmDialog`, `EndingScreen`, the `SubmitRequested` / `FlowStateChanged` / `EndingReached` events, the `ConfirmSubmit` and `Ending` flow states, the restart (scene reload), and the F9 reset in `DebugOverlay`.
- **Editor setup:** `Endings/Win` (requires `LaptopsCharged`), `Endings/BasicLose` (fallback). `Door` in `Shared`. `ConfirmDialog` and `EndingScreen` on the canvas.
- **Done when:**
  - [x] the door says "Finish all tasks first" before the socket is done
  - [x] after the socket: door → "Submit your project?" → No returns to play; Yes shows the ending
  - [x] a safe socket → Win; a faulty socket → Basic Lose with "Try again"
  - [x] the ending screen shows "You found X of 2 endings", and X persists across restarts and editor Play sessions
  - [x] Submit on the ending screen restarts with a new mapping (check F1); F9 resets X to 0
  - [x] EditMode tests green

### [ ] Step 10: Slice wrap-up
- **Codex builds:** the `Intro` flow state + `IntroScreen` (title, one line of premise, "Press E to start"). Built and since grown into the logo + Single Player / Co-op / Endings menu, the endings gallery and the student select.
- **Editor setup:** the NPC student sprite at the desk (+ a Future variant via `ConsequenceView` if wanted). Make a Windows build. The NPC was later removed (wave 6); the build menu is `GameChangers/Build/Windows Release`.
- **Done when:**
  - [ ] the full loop works in the **built .exe**, not only in the editor
  - [ ] someone who hasn't seen the game finishes a run without help
  - [ ] **Milestone 1 done.** Tag it in git: `m1-slice`

---

## Milestone 2: Content (v3 diagram: 3 stations, 18 records, 6 endings)

Design: IDEA §8-§10, ARCHITECTURE D13 and §5.13.
Built on assumptions until the team answers: Q30-Q33 in `CLAUDE.md`. Steps 11 and 12 are safe under any answer.

### [x] Step 11: 3-option tasks + a third socket
- **Codex builds:** `TaskDefinition` with 2-3 options (`MinOptions`/`MaxOptions`, `OptionCount`, validation: equal lengths, distinct consequences); `RunSetup` with a Fisher-Yates shuffle over any pool length; `SocketTaskPopup` with 3 sockets; updated and new EditMode tests (3-option shuffle is a valid permutation, deterministic per seed, `randomizeMapping = false` keeps order).
- **Editor setup:** consequence `PowerOut`. `ChargeLaptops` gets 3 labels (Top / Middle / Bottom) and pool `RoomOnFire`, `PowerOut`, `LaptopsCharged`. The socket popup prefab gets a middle socket. Future views for `PowerOut` (dark overlay, dead monitors, cold kettle).
- **Done when:**
  - [x] F1 shows 3 sockets → 3 different outcomes, and the mapping changes between runs
  - [x] each socket's outcome shows correctly in the Future (fire / dark / lit)
  - [x] EditMode tests green

### [x] Step 12: Station 2, "AI / Server"
- **Codex builds:** `ChoiceListPopup` (generic vertical list, `task.OptionCount` entries). Mini-games are in Steps 12b, 12c and 13b.
- **Editor setup:** consequences `AiDrankWater`, `RoomTrashed`. Task `BuildProject` (fixed mapping). Station on the server rack. Future views: steam + empty cooler + dead plant / trashed room props.
- **Done when:**
  - [x] the station works like the socket; its Future layer stacks with any socket outcome without overlap

### [x] Step 12b: Station 2 challenges (Mash + Key Sequence)
- **Brief:** `wave3/C01.md`. Design: IDEA §8.7, ARCHITECTURE §5.7.
- **Codex builds:** `ChallengePopup` (option list, then the challenge for the chosen option; skips the challenge when the option is already set), pure `MashMeter` and `KeySequenceModel` with EditMode tests, settings types. No `InputReader` change.
- **Editor setup:** a `ChallengePopup` prefab (copy of `AiChoicePopup` plus a mash bar and 4 arrow slots) set as the popup of `BuildProject`.
- **Done when:**
  - [x] "Code it myself" needs a mash to fill the bar, and the bar drains if you stop
  - [x] "Prompt the AI" needs the 4-key sequence, and a wrong key resets it
  - [x] Esc in a challenge returns to the list. Esc in the list closes with no change
  - [x] picking the option that is already set completes at once
  - [x] EditMode tests green

### [x] Step 12c: Station 1 challenge (Timing Bar)
- **Codex builds:** `TimingNeedle` (pure, with tests), `ChallengeKind.Timing` in `ChallengePopup`.
- **Editor setup:** the socket popup becomes a `ChallengePopup` with a timing bar (green zone about 25%).
- **Done when:**
  - [x] a hit plugs in, a miss resets the needle, and the socket outcomes still match F1
  - [x] EditMode tests green

### [x] Step 13b: Station 3 challenge (Charge & Release dial)
- **Codex builds:** `InputReader.SubmitReleased` + `SubmitHeld`, `TaskPopupBase.OnSubmitReleased`, `ChargeGauge` (pure, with tests), a selector challenge in `ChallengePopup`.
- **Editor setup:** the AC popup with a dial gauge and 3 labeled zones.
- **Done when:**
  - [x] hold E: the gauge rises and the zone label follows it. Release locks Cold / Off / Hot
  - [x] a quick tap = Cold, a mid hold = Off, a long hold = Hot
  - [x] EditMode tests green
- **Cut order if late:** 13b first (use the plain list), then 12c, then the Key Sequence. Mash stays.

### [x] Step 13: Station 3, "Room temperature" (AC remote)
- **Codex builds:** nothing new if `ChoiceListPopup` fits (a remote skin is just a prefab).
- **Editor setup:** consequences `RoomCold`, `RoomHot`, `AcOffWindowOpen`. Task `SetTemperature` (fixed mapping). AC unit + remote. Future views: frost + NPC in a blanket / heat haze + NPC sweating / AC "OFF" + open window. Add the task to `GameConfig`.
- **Done when:**
  - [x] the door requires all 3 stations
  - [x] any of the 18 records shows 3 stacked layers in the Future with no overdraw between zones

### [x] Step 14: All 6 endings
- **Codex builds:** an EditMode table test: all 18 records → the expected ending (IDEA §9.5). `EndingTone.Mixed` only if Q33 says so.
- **Editor setup:** endings `WinWithAi`, `WinGetJob` (renamed slice `Win`), `ButterflyTornado`, `LoseWellFed`, `BeatenUp`, fallback `BasicLose` (ARCHITECTURE §5.13). Placeholder art + text from IDEA §9.6.
- **Done when:**
  - [x] each of the 6 endings is reachable (plan with F1)
  - [x] "You found X of 6 endings" is correct; F9 resets it
  - [x] EditMode tests green

### [ ] Step 15: Art pass
- **Editor setup:** the final sprites for both layers, ending art, the NPC variants (art made by the artist). Little or no code.
- **Done when:** [ ] no placeholder art visible in a full run

---

## Milestone 3: Juice and demo hardening

**Juice** = small feedback that makes actions feel good. Example: plugging in the charger plays a click and a few sparks.

### [ ] Step 16: Audio and juice
- **Codex builds:** `AudioService` (plays clips on events), a `Juice/` folder with listener components (sparks on `ChoiceChanged`, a whoosh on travel, a light screen shake on the ending).
- **Done when:** [ ] every player action has a sound or visual response

### [x] Step 17: Gamepad support
- **Codex builds:** Gamepad bindings in `GameControls.inputactions`; prompt text that follows the active device ("E" vs "A").
- **Done when:** [x] a full run is possible on an Xbox controller alone, and on the keyboard alone

### [ ] Step 18: Demo hardening
- **Codex builds:** fullscreen/resolution handling, a hold-to-quit key, F9 reset in release builds behind a key combo.
- **Done when:**
  - [ ] the release build runs on the demo laptop
  - [ ] 3 consecutive judges can play without a restart of the .exe
  - [ ] **Milestone 3 done.** Tag: `m3-demo`

---

## Milestone 4: Local co-op

- [x] Phase 1: Mode selection, device pairing, shared camera, per-player popups, shared travel, and door attendance.
- [x] Phase 2: Co-op-only countdowns, in-place retries, and longer key sequences.
- [x] Phase 3: Required parallel helpers, one active station session, and a single team commit.

---

## Milestone 5: Stretch (only if time remains)

- [ ] Arduino controller (Leonardo/Pro Micro as an HID gamepad = no code; Uno = serial bridge)
- [ ] A code visible only in the Future, used in the Now (safe)
- [ ] Ending foreshadowing in the Future (`ComboView`, IDEA §10.3)
- [ ] Lose line per record on the fallback ending (IDEA §9.5)
- [ ] Actions inside the Future room

---

## Progress log

Newest first. One line per finished step: date, step, note.

- 2026-11-29: Holding Esc / Start for 2 s now returns to the main menu instead of quitting (bar "Hold Esc / Start: main menu"; does nothing on the menu itself). The release build is now `Builds/The Hackathon Effect/The Hackathon Effect.exe` with the product name "The Hackathon Effect". `DemoControlsPlayModeTests` 4/4.

- 2026-11-29: Message bar fix after playtest feedback: spoken/flavor lines no longer overlap the interaction prompts. The bubble is light (prompts stay dark), sits above the P1 prompt and above P2's in co-op, grows with the text, and sleeper lines put the name on its own line. New PlayMode checks for solo and co-op layout; `RecordsAndSleepersPlayModeTests` 6/6.

- 2026-11-29: Wave 7 (C09): hackathon clock with a fastest-submit record per ending (ending screen + gallery), gallery shows hidden endings darkened behind "?" with riddles, unpicked students mumble context lines when poked (Now progress / Future consequences / per student / grumpy), and a run allows 2 naps into the Future (prompt countdown, hints in the menu and select). EditMode 241/241, PlayMode 48/48 (9 fixtures), content preview 0 changes, console 0 errors. Human playtest pending.

- 2026-11-29: Full project check after the team's menu commits (logo menu with Single Player / Co-op / Endings gallery, Back on the student select, Replay button, titles baked into ending art I-IV, animated Future fire, new table/laptop/drink sprites). EditMode 223/223, PlayMode 44/44 (8 fixtures), content preview 0 changes, console 0 errors. Fix: the build no longer hides the cursor for good; it shows when the mouse moves, since the menus have mouse buttons. Docs updated to match.

- 2026-11-29: The Now music is now a brighter 150 BPM hard-techno sibling of the Future loop: same length, so travel keeps the beat. The Future file is unchanged. Audio tests green.
- 2026-11-29: The Future music is now an original 150 BPM hard-techno loop (generated, deterministic, about 2.5 dB louder than the Now). Audio tests green.
- 2026-11-29: Wave 6 (C08): co-op stations open only when both players are ready at them (owner + helper/watcher, both frozen); NPC hidden; room tidied with a lounge (3 beanbags + TV); 5 selectable students, unpicked ones sleep on the beanbags/desk; the Now TV plays 4 generated channels. EditMode 223/223, PlayMode 42/42, Preview 0 changes. Human playtest pending.
- 2026-11-29: C06 added synthesized audio, UI and challenge cues, Now/Future music, station effects, ending panel shake, and footsteps.
- 2026-11-29: Step 18 code built (wave 5, C07): hold Esc / Start 2 s to quit, Ctrl+Shift+F9 resets found endings in every build (toast), cursor hidden in builds, full-screen window at native resolution, single instance, Alt+Enter. Windows release build via `GameChangers/Build/Windows Release` succeeded (0 errors). Step 17 ticked after a human run on a real controller. C06 audio verified: 27 WAVs match the manifest, full suites 235/235 before C07.
- 2026-11-29: C05 solo gamepad built: Single Player starts on the device that chose it and follows the last used device; all prompts and hints relabel E/Esc to A/B live. EditMode 199/199 (with C06 tests), PlayMode baseline 27/27 + 2 new. Step 17 box waits for a human run on a real controller.
- 2026-11-29: Human playtest passed: Steps 11, 12, 12b, 12c, 13b, 13, 14 and co-op Phases 1-3 ticked. Wave 5 briefed: C05 solo gamepad, C06 audio and juice (after C05).
- 2026-11-28: C04 Phase 3 parallel helpers verified: one station session, owner + helper, shared countdown, single team commit. Co-op popups now share one full-screen dim and scale to 0.8. EditMode 188/188, PlayMode 27/27. Boxes stay unticked until a human plays co-op.
- 2026-11-28: C04 Phase 2 co-op countdowns, fresh retries, and five-arrow sequences verified.
- 2026-11-28: C04 Phase 1 local co-op foundation verified in Main with keyboard and virtual gamepad.

- 2026-11-28: Steps 12b, 12c, 13b built by Codex (waves C01-C03). 154 EditMode + 20 PlayMode tests pass; Codex proved all 3 stations in Play Mode. Boxes stay unticked until a human plays them.
- 2026-11-28: Effort challenges decided (IDEA §8.7): Mash + Key Sequence on Station 2, Timing on Station 1, Charge & Release on Station 3. Steps 12b, 12c, 13b added.
- 2026-11-28: Wave 2 added the smaller room, shared collisions, flavor interactions, and an optional whiteboard. Ending source and art are pending.
- 2026-11-28: Docs v1.2: v3 diagram (3/2/3 options, 6 endings). Milestone 2 re-planned; M3 steps renumbered 16-18.
- 2026-11-28: Step 9 done. Full loop playable in the editor. 24 EditMode tests.
- 2026-11-28: Step 8 done. Future shows fire / charged laptops. Design for Step 9: EndingTone, flow drives ConfirmDialog/EndingScreen directly.
- 2026-11-28: Step 7 done. New rule: floor and walls are background (sorting layer Floor). ConsequenceView design fixed (holder + child targets).
- 2026-11-28: Step 6 done. Socket pop-up works; choices saved and overwritten.
- 2026-11-28: Step 5 done. 18 EditMode tests. Nit for Step 9: clear GameContext if GameBootstrap fails after a reload.
- 2026-11-28: Step 3 done. Module `Run` renamed to `Model` (namespace clash with class `Run`).
- 2026-11-28: Step 2 done. Steps 3 and 4 merged; camera now follows the player (ARCHITECTURE D12).
- 2026-11-28: Step 1 done. Layers: Player=8, Walls=9, Interactable=10. Side walls use center pivot (fix with final art).
- 2026-11-28: Docs v1.1: Codex does editor setup through the Unity editor tools.
- 2026-11-28: ARCHITECTURE.md, ROADMAP.md, AGENTS.md v1 created.
