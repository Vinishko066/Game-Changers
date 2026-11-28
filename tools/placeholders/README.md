# V3 placeholder sprites

Run from the repository root with Python 3.8 or newer.

```sh
python3 tools/placeholders/make_placeholders.py [--list] [--force] [--out DIR]
```

Omit the optional flags to generate missing sprites under
`Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3/`. Use `--list` to
print the paths and sizes without writing, `--out DIR` to choose a different
output directory, or `--force` to overwrite files.

On first import, Unity uses 32 pixels per unit. Sprites whose file names start
with `Obj_` or `Fut_` have a bottom-center pivot unless the stem ends in
`Overlay`. Overlays and all other sprites have a center pivot.

Replace the PNG with a file of the same name. Keep the `.meta`. Do not delete
and re-add. Then re-run the script without `--force`: it skips your file.

## Manifest

Colors are NOW (158, 158, 158), S1 (255, 140, 26), S2 (61, 125, 255),
S3 (38, 198, 176), GOOD (76, 175, 80), SECRET (156, 39, 176),
BAD (229, 57, 53), and UI (236, 239, 241). Alpha is 255 unless specified.

| Path | W×H | Kind | Color |
|---|---|---|---|
| Now/Obj_Outlet3.png | 32×48 | object | NOW |
| Now/Obj_Charger.png | 16×16 | object | NOW |
| Now/Obj_ServerRack.png | 48×96 | object | NOW |
| Now/Obj_WaterCooler.png | 32×64 | object | NOW |
| Now/Obj_Desk.png | 96×48 | object | NOW |
| Now/Obj_Laptop.png | 32×24 | object | NOW |
| Now/Obj_NpcStudent.png | 32×48 | object | NOW |
| Now/Obj_AcUnit.png | 64×32 | object | NOW |
| Now/Obj_AcRemote.png | 16×24 | object | NOW |
| Now/Obj_Window.png | 64×48 | object | NOW |
| Now/Obj_Fridge.png | 48×80 | object | NOW |
| Now/Obj_MeetingTable.png | 128×64 | object | NOW |
| Now/Obj_Chair.png | 28×28 | object | NOW |
| Now/Obj_Whiteboard.png | 96×64 | object | NOW |
| Now/Obj_CoffeeMachine.png | 32×40 | object | NOW |
| Now/Obj_TrashBin.png | 24×28 | object | NOW |
| Now/Obj_Plant.png | 24×36 | object | NOW |
| Now/Obj_PizzaBoxes.png | 40×24 | object | NOW |
| Now/Obj_RedBullCan.png | 12×20 | object | (40, 70, 200) |
| Future/Fut_S1_Fire_Flames.png | 96×96 | object | S1 |
| Future/Fut_S1_Fire_GlowOverlay.png | 768×448 | overlay | (255,120,0) alpha 80 |
| Future/Fut_S1_Fire_CharredCharger.png | 16×16 | object | S1 |
| Future/Fut_S1_PowerOut_DarkOverlay.png | 768×448 | overlay | (0,0,20) alpha 170 |
| Future/Fut_S1_PowerOut_DeadMonitor.png | 32×24 | object | S1 |
| Future/Fut_S1_PowerOut_ColdKettle.png | 16×24 | object | S1 |
| Future/Fut_S1_PowerOut_Noodles.png | 16×16 | object | S1 |
| Future/Fut_S1_Power_MonitorGlow.png | 32×24 | object | S1 |
| Future/Fut_S1_Power_BatteryFull.png | 16×16 | object | S1 |
| Future/Fut_S2_Ai_Steam.png | 48×64 | object | S2 |
| Future/Fut_S2_Ai_EmptyCooler.png | 32×64 | object | S2 |
| Future/Fut_S2_Ai_DeadPlant.png | 24×32 | object | S2 |
| Future/Fut_S2_Ai_NoWaterSign.png | 32×24 | object | S2 |
| Future/Fut_S2_Trashed_PizzaBoxes.png | 48×32 | object | S2 |
| Future/Fut_S2_Trashed_Papers.png | 64×32 | object | S2 |
| Future/Fut_S2_Trashed_BrokenChair.png | 32×32 | object | S2 |
| Future/Fut_S2_Trashed_CoffeeCups.png | 24×16 | object | S2 |
| Future/Fut_S2_Trashed_SnappedKeyboard.png | 32×16 | object | S2 |
| Future/Fut_S3_Cold_Frost.png | 64×48 | object | S3 |
| Future/Fut_S3_Cold_Icicles.png | 64×16 | object | S3 |
| Future/Fut_S3_Cold_NpcBlanket.png | 32×48 | object | S3 |
| Future/Fut_S3_Hot_HeatHazeOverlay.png | 768×448 | overlay | (255,80,40) alpha 60 |
| Future/Fut_S3_Hot_MeltedChocolate.png | 16×16 | object | S3 |
| Future/Fut_S3_Hot_NpcSweating.png | 32×48 | object | S3 |
| Future/Fut_S3_Off_AcOffDisplay.png | 64×32 | object | S3 |
| Future/Fut_S3_Off_WindowOpen.png | 64×48 | object | S3 |
| Future/Fut_S3_Off_NpcNormal.png | 32×48 | object | S3 |
| Future/Fut_S3_Unset_NpcDefault.png | 32×48 | object | S3 |
| Endings/End_I_WinWithAi.png | 640×360 | ending | GOOD |
| Endings/End_II_WinGetJob.png | 640×360 | ending | GOOD |
| Endings/End_III_ButterflyTornado.png | 640×360 | ending | SECRET |
| Endings/End_IV_LoseWellFed.png | 640×360 | ending | BAD |
| Endings/End_V_BeatenUp.png | 640×360 | ending | BAD |
| Endings/End_VI_BasicLose.png | 640×360 | ending | BAD |
| UI/Ui_SocketCloseup.png | 256×256 | ui | UI |
| UI/Ui_AiLaptopScreen.png | 320×200 | ui | UI |
| UI/Ui_AcRemoteCloseup.png | 160×256 | ui | UI |
| UI/Ui_BoardCloseup.png | 320×200 | ui | UI |

Total of 48 files.
