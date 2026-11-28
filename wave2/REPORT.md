Status: DONE

Parts A–G are complete. The Part A follow-up assigned the document art and passed done check 4.

## Commits

- Part A is the commit titled `wave2 A: Endings from ENDINGS.docx` that contains this report update.
- `0ea9b6455551837efcafc1b69c5e60a3ac8079c4` — wave2 B: Optional tasks and up to 6 options
- `dd12448221010435eafed8ac7c62dbbd2fe9aa5a` — wave2 C: Flavor objects
- `bee7f09df2ac90cc96d17d6a799ec4cdb8a40866` — wave2 D: Placeholder sprites for the new objects
- `cef64150a0e87a866ad7eea5d3d86da02940f09d` — wave2 E: Content builder for the whiteboard
- `3ead726e4254231f45e89906ffaecdea7672f92c` — wave2 F: Editor and scene work
- `4dc02f0742d588ba4bac4ef76dc58fbeb1cc01c6` — wave2 G: Docs

## Files changed per part

### A · Endings from ENDINGS.docx

- `IDEA.md`
- `Hackathon2026/Assets/_Game/Editor/Content/V3ContentBuilder.cs`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_I_WinWithAi.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_I_WinWithAi.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/WinWithAi.asset`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_II_WinGetJob.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_II_WinGetJob.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/WinGetJob.asset`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_III_ButterflyTornado.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_III_ButterflyTornado.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/ButterflyTornado.asset`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_IV_LoseWellFed.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_IV_LoseWellFed.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/LoseWellFed.asset`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_V_BeatenUp.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_V_BeatenUp.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/BeatenUp.asset`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_VI_BasicLose.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Endings/End_VI_BasicLose.png.meta`
- `Hackathon2026/Assets/_Game/Data/Endings/BasicLose.asset`
- `wave2/REPORT.md`

### B · Optional tasks and up to six options

- `ARCHITECTURE.md`
- `Hackathon2026/Assets/_Game/Scripts/DebugTools/DebugOverlay.cs`
- `Hackathon2026/Assets/_Game/Scripts/Model/Run.cs`
- `Hackathon2026/Assets/_Game/Scripts/Model/TaskDefinition.cs`
- `Hackathon2026/Assets/_Game/Tests/EditMode/RunTests.cs`
- `Hackathon2026/Assets/_Game/Tests/EditMode/TaskDefinitionTests.cs`
- `Hackathon2026/Assets/_Game/Tests/EditMode/V3ContentAssetTests.cs`

### C · Flavor interaction code

- `ARCHITECTURE.md`
- `Hackathon2026/Assets/_Game/Scripts/Core/GameEvents.cs`
- `Hackathon2026/Assets/_Game/Scripts/Interaction/FlavorInteractable.cs`
- `Hackathon2026/Assets/_Game/Scripts/Interaction/FlavorInteractable.cs.meta`
- `Hackathon2026/Assets/_Game/Scripts/UI/FlavorMessageView.cs`
- `Hackathon2026/Assets/_Game/Scripts/UI/FlavorMessageView.cs.meta`
- `Hackathon2026/Assets/_Game/Tests/EditMode/FlavorInteractableTests.cs`
- `Hackathon2026/Assets/_Game/Tests/EditMode/FlavorInteractableTests.cs.meta`

### D · Placeholder art

- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Chair.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Chair.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_CoffeeMachine.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_CoffeeMachine.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_MeetingTable.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_MeetingTable.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_PizzaBoxes.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_PizzaBoxes.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Plant.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Plant.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_RedBullCan.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_RedBullCan.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_TrashBin.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_TrashBin.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Whiteboard.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/Now/Obj_Whiteboard.png.meta`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/UI/Ui_BoardCloseup.png`
- `Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/UI/Ui_BoardCloseup.png.meta`
- `tools/placeholders/README.md`
- `tools/placeholders/make_placeholders.py`

### E · Whiteboard content builder

- `Hackathon2026/Assets/_Game/Editor/Content/V3ContentBuilder.cs`

### F · Editor scene, prefab and assets

- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine1.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine1.asset.meta`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine2.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine2.asset.meta`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine3.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine3.asset.meta`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine4.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine4.asset.meta`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine5.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine5.asset.meta`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine6.asset`
- `Hackathon2026/Assets/_Game/Data/Consequences/BoardLine6.asset.meta`
- `Hackathon2026/Assets/_Game/Data/GameConfig.asset`
- `Hackathon2026/Assets/_Game/Data/Tasks/WriteOnBoard.asset`
- `Hackathon2026/Assets/_Game/Data/Tasks/WriteOnBoard.asset.meta`
- `Hackathon2026/Assets/_Game/Prefabs/Popups/BoardPopup.prefab`
- `Hackathon2026/Assets/_Game/Prefabs/Popups/BoardPopup.prefab.meta`
- `Hackathon2026/Assets/_Game/Scenes/Main.unity`

### G · Documentation

- `IDEA.md`
- `ROADMAP.md`

## Before / after values

Measured in the live Unity Editor. World size and position are in Unity units.

| Item | Before | After |
|---|---|---|
| Room | 24 × 14 outer dimensions, 23 × 13 clear floor | 17.6 × 11 clear interior, 18.7 × 12.1 outer dimensions |
| Wall centers and thickness | Top/bottom (0, ±6.75), left/right (±11.75, 0), thickness 0.5 | Top/bottom (0, ±5.775), left/right (±9.075, 0), thickness 0.55 |
| Desk / meeting table | Desk sprite 3 × 1.5 | Table sprite 4.4 × 2.2, centered (0, 0), with six chairs and a `SortingGroup` for the table and its props |
| Player sprite and spawn | 0.984 × 1.65, spawn (0, −3) | Same sprite size, spawn (0, −3.322) |
| World scale | 1.00 | 1.10, using the measured 1.65-unit player height and the 1.50-unit reference |
| `CameraFollow.roomBounds` | (−12, −7, 24, 14) | (−8.8, −5.5, 17.6, 11) |
| Pixel Perfect Camera | 480 × 270 at 32 PPU, crop None | 528 × 297 at 32 PPU, Windowbox. Play Mode measured a 16.5 × 9.281 world-unit viewport at both target resolutions. |

## Collider audit

Before Part F, non-trigger `Walls` boxes existed for all four walls, the desk (2.5 × 0.5), beanbag (1.2 × 0.5), and NPC (0.6 × 0.3). The window, AC unit, outlet, charger, server rack, water cooler, fridge, door, and tabletop props had no dedicated solid box. The old desk also had a test trigger. Player × Walls was already enabled.

After Part F, each box below is under `Room/Shared` on `Walls` and is a non-trigger. Furniture boxes cover the bottom 40% of the sprite height at full sprite width. Chairs use the full seat and walls use the full sprite. The player still uses a Dynamic `Rigidbody2D` with zero gravity, Interpolate, and Continuous collision detection.

| Visible item in Now and Future | Shared collider | World size | World center |
|---|---|---|---|
| `Beanbag` | `Col_Beanbag` | 1.595 × 0.383 | (-4.202, -4.605) |
| `Chair_E` | `Col_Chair_E` | 0.963 × 0.963 | (4.048, -0.003) |
| `Chair_NE` | `Col_Chair_NE` | 0.963 × 0.963 | (1.232, 1.614) |
| `Chair_NW` | `Col_Chair_NW` | 0.963 × 0.963 | (-1.232, 1.614) |
| `Chair_SE` | `Col_Chair_SE` | 0.963 × 0.963 | (1.232, -2.929) |
| `Chair_SW` | `Col_Chair_SW` | 0.963 × 0.963 | (-1.232, -2.929) |
| `Chair_W` | `Col_Chair_W` | 0.963 × 0.963 | (-4.048, -0.003) |
| `Door` | `Col_Door` | 1.54 × 0.308 | (0, -5.346) |
| `Obj_AcUnit` | `Col_Obj_AcUnit` | 2.2 × 0.44 | (-3.74, 4.51) |
| `Obj_Charger` | `Col_Obj_Charger` | 0.55 × 0.22 | (5.896, 3.85) |
| `Obj_CoffeeMachine` | `Col_Obj_CoffeeMachine` | 1.1 × 0.55 | (7.458, 1.76) |
| `Obj_Fridge` | `Col_Obj_Fridge` | 1.65 × 1.1 | (-7.172, -4.235) |
| `Obj_MeetingTable` | `Col_Obj_MeetingTable` | 4.4 × 0.88 | (0, -0.66) |
| `Obj_NpcStudent` | `Col_Obj_NpcStudent` | 1.1 × 0.66 | (0, 0.638) |
| `Obj_Outlet3` | `Col_Obj_Outlet3` | 1.1 × 0.66 | (5.082, 4.015) |
| `Obj_PizzaBoxes` | `Col_Obj_PizzaBoxes` | 1.375 × 0.33 | (5.082, -4.675) |
| `Obj_Plant` | `Col_Obj_Plant` | 0.825 × 0.495 | (7.755, -3.878) |
| `Obj_ServerRack` | `Col_Obj_ServerRack` | 1.65 × 1.32 | (-7.26, 0.968) |
| `Obj_TrashBin` | `Col_Obj_TrashBin` | 0.825 × 0.385 | (7.458, -1.018) |
| `Obj_WaterCooler` | `Col_Obj_WaterCooler` | 1.1 × 0.88 | (-7.26, -1.54) |
| `Obj_Whiteboard` | `Col_Obj_Whiteboard` | 3.3 × 0.77 | (0.341, 3.905) |
| `Obj_Window` | `Col_Obj_Window` | 2.2 × 0.66 | (-7.26, 4.125) |
| `Wall_Bottom` | `Col_Wall_Bottom` | 18.7 × 0.55 | (0, -5.775) |
| `Wall_Left` | `Col_Wall_Left` | 0.55 × 11 | (-9.075, 0) |
| `Wall_Right` | `Col_Wall_Right` | 0.55 × 11 | (9.075, 0) |
| `Wall_Top` | `Col_Wall_Top` | 18.7 × 0.55 | (0, 5.775) |
| Two laptops and the AC remote | `Col_Obj_MeetingTable` | 4.4 × 0.88 | (0, −0.66) |

Future replacement sprites for the window, AC unit, charger, water cooler, chair, plant, pizza boxes, and NPC overlay the corresponding shared footprint. The writing surface and text are part of the whiteboard. The remaining Future effects and tabletop clutter are decorative. All task, travel, submit, and flavor triggers are separate from the solid boxes.

## ENDINGS.docx mapping

The document lists five named records and the other 13 combinations. All 18 match the existing game table. The six PNGs in `Assets/_Game/Art/Sprites/Endings/` are byte-identical to the files extracted from the archive. Unity imported them at their original dimensions and assigned them to the assets below.

| Ending | Record | Document image | Unity asset | Assigned art file | Original and imported pixels |
|---|---|---|---|---|---|
| I | 3 + 4 + 6 | `word/media/image4.png` | `WinWithAi.asset` | `End_I_WinWithAi.png` | 530 × 450 |
| II | 3 + 5 + 6 | `word/media/image6.png` | `WinGetJob.asset` | `End_II_WinGetJob.png` | 495 × 450 |
| III | 1 + 4 + 8 | `word/media/image2.png` | `ButterflyTornado.asset` | `End_III_ButterflyTornado.png` | 540 × 450 |
| IV | 2 + 5 + 7 | `word/media/image5.png` | `LoseWellFed.asset` | `End_IV_LoseWellFed.png` | 595 × 405 |
| V | 1 + 5 + 7 | `word/media/image3.png` | `BeatenUp.asset` | `End_V_BeatenUp.png` | 595 × 405 |
| VI | Other 13 | `word/media/image1.png` | `BasicLose.asset` | `End_VI_BasicLose.png` | 1672 × 941 |

The document supplies the illustrations as the scenes. It gives Ending VI a title and an illustration, with an empty body. The skeleton dialogue begins in a separate section.

### Done check 4 · Source comparison

The document's `Ending I` and `Ending II` labels are represented by the numbered rows in `IDEA.md` §9.6. All six rows were compared to the XML extraction, and Unity verified their title, body, and assigned Sprite.

| Ending | `ENDINGS.docx` | `IDEA.md` §9.6 |
|---|---|---|
| I | **Ending I — Win with AI, don't get a job**<br>"Huh. We actually finished everything. The project works, the servers are alive... and I think my fingers just froze to the keyboard. Anyway, apparently AI did such a good job that nobody needs to hire me." | **Win with AI, don't get a job**<br>"Huh. We actually finished everything. The project works, the servers are alive... and I think my fingers just froze to the keyboard. Anyway, apparently AI did such a good job that nobody needs to hire me." |
| II | **Ending II — Win without AI, get a job**<br>"Wait... we actually did it? No AI, no shortcuts, just pure human suffering. Look at that! The project works! And someone left a job offer on the desk. Finally, my questionable life decisions are paying off." | **Win without AI, get a job**<br>"Wait... we actually did it? No AI, no shortcuts, just pure human suffering. Look at that! The project works! And someone left a job offer on the desk. Finally, my questionable life decisions are paying off." |

The ending image preserves its aspect ratio. The TMP body wraps and uses Auto Size 18–32. Part F measured a 600-character test body at 1920×1080 and 1280×720. In Part A, each document body fit the existing text area when measured with the configured font and wrapping settings.

## Done checks

| # | Check | Result and evidence |
|---|---|---|
| 1 | Compile and warnings | PASS. Unity 6000.3.9f1 reported 0 compiler errors and 0 compiler warnings for the final project. |
| 2 | Full EditMode suite and v3 assets | PASS. 92 passed, 0 failed, 0 skipped in F, G, and the Part A follow-up. All 24 `V3ContentAssetTests` passed, including all 18 ending records and all three board cases. |
| 3 | Build v3 content and Preview | PASS. The Part A Build updated 18 fields across six endings and reported zero errors or warnings. The following Preview reported `0 create, 0 update, 0 rename, 0 warnings`. |
| 4 | Document text and ending art | PASS. All six entries in `IDEA.md` §9.6 match the document, and Unity confirmed all six ending asset-to-Sprite references. See the source comparison above. |
| 5 | Furniture, wall and layer audit | PASS. Unity verified 26 enabled, non-trigger `Walls` colliders in `Room/Shared`, 11 separate `Interactable` triggers, matching sprite geometry across layers, and an enabled Player × Walls matrix. The shared solids stayed active after time travel. |
| 6 | Room, table, chairs and camera | PASS. The 1.10-scaled room is 17.6 × 11 and the table is 4.4 × 2.2. Six chairs are placed. The camera bounds match the interior. Measured gaps between freestanding furniture footprints met the scaled 1.32-unit target. The outlet and charger, the tabletop group, and the door at the wall are intentionally grouped. |
| 7 | F1 and submission with the board unset | PASS. In Play Mode an Input System F1 press showed four tasks with `Write on the board (optional)`. Completing the three required stations then interacting with the door opened `ConfirmSubmit` while the board choice was unset. |
| 8 | Scope per commit | PASS. The Wave 2 commits cover the listed files. The Part A commit contains ending art, metadata, content, and documentation. The Wave 2 sandbox paths had an empty diff. |
| 9 | Ten-second Play Mode smoke test | PASS. After exercising flavor interactions, all required stations, the door, the board, and time travel, the game advanced 3,246 frames over 10.07 seconds with 0 new console errors. The script reached all 11 shared interaction triggers from their approach positions. Board option 2 was visible in both time layers. |

### Per-part EditMode results

| Part | Passed | Failed | Skipped |
|---|---:|---:|---:|
| B | 87 | 0 | 3 |
| C | 89 | 0 | 3 |
| D | 89 | 0 | 3 |
| E | 89 | 0 | 3 |
| F | 92 | 0 | 0 |
| G | 92 | 0 | 0 |
| A follow-up | 92 | 0 | 0 |

The three early skips were the board cases waiting on generated content. Both existing task popups already read `Task.OptionCount` and reject tasks that exceed their slot count. The placeholder generator created 9 files and skipped 48 existing files without `--force`. The Wave 2 roadmap entry leaves every checklist item as it was.

## Human checks for Stefan

- Walk into each piece of furniture and wall in the Now and the Future. Confirm the player never passes through.
- Press the fridge seven times. Confirm that it shows all six lines and then repeats the last line.
- Write “Hire us pls” on the board. Confirm that the Future shows “Hire us pls” followed by “UPDATE: no,” and that the ending stays the same.
- Confirm that all six endings show the document’s art and supplied text, readable at 1280×720.

## Unsure / deviations

- The scripted Play Mode checks positioned the player at interaction approaches. A keyboard walkthrough of the full room remains a human check.
- Unity Console retains a historical Game View diagnostic from the temporary resolution preset. The preset was removed, and the final Play Mode run and cleanup produced zero new console errors.
- The repository supplied an `obsolete_AGENTS.md` file. The current instructions came from the request and its linked `RTK.md`.
- Part A is committed together with this report. The existing pixel-perfect camera warning is outside the ending update.
