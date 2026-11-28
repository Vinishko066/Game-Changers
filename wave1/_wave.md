Wave: 1
Goal: Make the v3 game logic work end to end (3 stations with 3 / 2 / 3 options, 18 records, 6 endings, Now → Future consequences), using placeholder art that can be swapped for the custom designs later.

Run order:
- Batch A (parallel): T01, T02
- Batch B (parallel, after T01 and T02 are merged): T03, T04, T05
- Scene wiring by hand after all 5 are merged (list below, in order).

Dependencies:
- T03 -> T01
- T04 -> T01, T02
- T05 -> T01

Shared files:
- None between parallel tasks.
- `ARCHITECTURE.md` is edited by T02 (§3) and T03 (§5.9). They run in different batches, so no conflict.
- `Hackathon2026/Assets/_Game/Editor/` is created by T02 (asmdef + Import/). T04 adds a new file in Content/ only, after T02.

Base branch (important):
- All tasks are written against `origin/main` (2b540f0). Local `main` is 19 commits behind and has no `_Game/` folder. Update local `main` before running the wave (see Questions 1).

Needs scene wiring (workers never edit these; do them in this order):
1. After T01: `Prefabs/Popups/SocketTaskPopup.prefab`: add a middle socket (label + highlight). Arrays `optionLabels` and `highlights` = 3 entries, order top, middle, bottom.
2. After T03: create `Prefabs/Popups/ChoiceListPopup.prefab`: panel, title (TMP), 3 label slots (TMP) + 3 highlights, hint (TMP), `ChoiceListPopup` component wired. Optional background: `Placeholders/V3/UI/Ui_AiLaptopScreen` (one prefab is used by both stations for now).
3. After T04 and step 2: run `GameChangers/Content/Build v3 content`. Check the Console (0 errors). Commit the new and changed `.asset` files.
4. `Main.unity` → `Room/Shared`: add `Station_Server` (TaskStation, task = BuildProject, host = TaskPopupHost) at the server rack, and `Station_AC` (TaskStation, task = SetTemperature) at the remote on the desk. Trigger collider on layer `Interactable`, AvailableIn = Now.
5. `Layer_Now`: place the `Placeholders/V3/Now/Obj_*` sprites per the IDEA §5.2 sketch (outlet + charger, server rack + cooler, desk + laptops + NPC, AC unit, remote, window, fridge). Sorting layer `Objects`.
6. `Layer_Future`: one `ConsequenceView` holder per consequence, children = these placeholder sprites (`Placeholders/V3/Future/`):
   - RoomOnFire: Fut_S1_Fire_Flames, Fut_S1_Fire_CharredCharger, Fut_S1_Fire_GlowOverlay (sorting layer FX)
   - PowerOut: Fut_S1_PowerOut_DarkOverlay (FX, top), Fut_S1_PowerOut_DeadMonitor, Fut_S1_PowerOut_ColdKettle, Fut_S1_PowerOut_Noodles
   - LaptopsCharged (existing holder): add Fut_S1_Power_MonitorGlow, Fut_S1_Power_BatteryFull
   - AiDrankWater: Fut_S2_Ai_Steam, Fut_S2_Ai_EmptyCooler, Fut_S2_Ai_DeadPlant, Fut_S2_Ai_NoWaterSign
   - RoomTrashed: Fut_S2_Trashed_PizzaBoxes, _Papers, _BrokenChair, _CoffeeCups, _SnappedKeyboard
   - RoomCold: Fut_S3_Cold_Frost (window), Fut_S3_Cold_Icicles (AC), Fut_S3_Cold_NpcBlanket
   - RoomHot: Fut_S3_Hot_HeatHazeOverlay (FX), Fut_S3_Hot_MeltedChocolate, Fut_S3_Hot_NpcSweating
   - AcOffWindowOpen: Fut_S3_Off_AcOffDisplay, Fut_S3_Off_WindowOpen, Fut_S3_Off_NpcNormal
   - `TaskUnsetView` (task = SetTemperature): Fut_S3_Unset_NpcDefault. Each station's views stay in its own zone (IDEA §10.1).
7. `EndingScreen` art Image: 16:9 (placeholders are 640×360).
8. Optional: TaskStation prompt texts ("Plug in the charger", "Build the project", "Use the AC remote").

How to swap in custom art later: overwrite the PNG with the same file name, keep its `.meta`. Every scene reference stays. Do not re-run the generator with `--force`.

Questions for me:
1. Local `main` is 19 commits behind `origin/main`. It also has a staged `AGENTS.md` (orchestrator / worker rules) that conflicts with the `AGENTS.md` on `origin/main` (Codex coding rules). Which one wins, or should they be merged into one file? Until then the tasks inline the key rules from both.
2. The orchestrator agent expects `plans/wave-<N>.md`, `tasks/<ID>.md`, `reports/<ID>.md`. This wave follows the planner prompt: `wave1/_wave.md`, `wave1/T0X.md`, reports at `wave1/T0X.report.md`. Point the orchestrator at `wave1/`, or should I move the files?
3. T02 commits 48 PNGs. Unity then creates their `.meta` files. The orchestrator's scope check only allows `.meta` for new scripts. OK to allow `.meta` for new PNGs too?
4. Origin `AGENTS.md` lets Codex wire scenes through the editor tools. The planner prompt forbids it. I followed the planner prompt: all scene work is in the list above. Who does it: you, or a separate Codex editor task later?
5. IDEA Q33: is ending I (win with AI, no job) Good or a new "Mixed" tone? Assumed Good.
6. IDEA Q35: one generic lose screen or 13 per-record lines? Assumed one generic line (PLACEHOLDER in T04).
7. IDEA Q36: Station 2 a plain choice or a mash mini-game? Assumed plain choice.
8. IDEA Q37: AC remote on the desk or a wall thermostat? Assumed remote on the desk.

Assumptions:
- The template's preference fields were empty. Wave goal, features and limits come from your message: placeholder art, task logic, Now ↔ Future link, scenario paths. KEEP AS IS = the working Milestone 1 loop (2-option tasks must keep working).
- First wave: IDs T01-T05.
- IDEA Q32: only the 3 sockets are shuffled. AI and AC are fixed. Ending table fixed.
- IDEA Q30: ignored (absurd is fine: the AC can be set when the power is out).
- The slice's `Win` ending is renamed `WinGetJob` and keeps id `win`, so found-progress survives.
- After T01 a fixed seed in GameConfig may give a different socket mapping than before.
- The content builder overwrites names, labels and texts with the table values. Art is only filled when empty, so custom art survives re-runs.
- Both new stations share one `ChoiceListPopup` prefab for now. Skins later.
- Station display names: "Build the project", "Set the AC".
