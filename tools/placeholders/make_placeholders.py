"""Generate deterministic, labeled RGBA placeholders for the V3 art manifest."""

import argparse
from pathlib import Path
import struct
import zlib


DEFAULT_OUTPUT = (
    Path(__file__).resolve().parents[2]
    / "Hackathon2026/Assets/_Game/Art/Sprites/Placeholders/V3"
)

NOW = (158, 158, 158, 255)
S1 = (255, 140, 26, 255)
S2 = (61, 125, 255, 255)
S3 = (38, 198, 176, 255)
GOOD = (76, 175, 80, 255)
SECRET = (156, 39, 176, 255)
BAD = (229, 57, 53, 255)
UI = (236, 239, 241, 255)

# Relative path, width, height, kind, fill RGBA.
MANIFEST = [
    ("Now/Obj_Outlet3.png", 32, 48, "object", NOW),
    ("Now/Obj_Charger.png", 16, 16, "object", NOW),
    ("Now/Obj_ServerRack.png", 48, 96, "object", NOW),
    ("Now/Obj_WaterCooler.png", 32, 64, "object", NOW),
    ("Now/Obj_Desk.png", 96, 48, "object", NOW),
    ("Now/Obj_Laptop.png", 32, 24, "object", NOW),
    ("Now/Obj_NpcStudent.png", 32, 48, "object", NOW),
    ("Now/Obj_AcUnit.png", 64, 32, "object", NOW),
    ("Now/Obj_AcRemote.png", 16, 24, "object", NOW),
    ("Now/Obj_Window.png", 64, 48, "object", NOW),
    ("Now/Obj_Fridge.png", 48, 80, "object", NOW),
    ("Now/Obj_MeetingTable.png", 128, 64, "object", NOW),
    ("Now/Obj_Chair.png", 28, 28, "object", NOW),
    ("Now/Obj_Whiteboard.png", 96, 64, "object", NOW),
    ("Now/Obj_CoffeeMachine.png", 32, 40, "object", NOW),
    ("Now/Obj_TrashBin.png", 24, 28, "object", NOW),
    ("Now/Obj_Plant.png", 24, 36, "object", NOW),
    ("Now/Obj_PizzaBoxes.png", 40, 24, "object", NOW),
    ("Now/Obj_RedBullCan.png", 12, 20, "object", (40, 70, 200, 255)),
    ("Future/Fut_S1_Fire_Flames.png", 96, 96, "object", S1),
    ("Future/Fut_S1_Fire_GlowOverlay.png", 768, 448, "overlay", (255, 120, 0, 80)),
    ("Future/Fut_S1_Fire_CharredCharger.png", 16, 16, "object", S1),
    ("Future/Fut_S1_PowerOut_DarkOverlay.png", 768, 448, "overlay", (0, 0, 20, 170)),
    ("Future/Fut_S1_PowerOut_DeadMonitor.png", 32, 24, "object", S1),
    ("Future/Fut_S1_PowerOut_ColdKettle.png", 16, 24, "object", S1),
    ("Future/Fut_S1_PowerOut_Noodles.png", 16, 16, "object", S1),
    ("Future/Fut_S1_Power_MonitorGlow.png", 32, 24, "object", S1),
    ("Future/Fut_S1_Power_BatteryFull.png", 16, 16, "object", S1),
    ("Future/Fut_S2_Ai_Steam.png", 48, 64, "object", S2),
    ("Future/Fut_S2_Ai_EmptyCooler.png", 32, 64, "object", S2),
    ("Future/Fut_S2_Ai_DeadPlant.png", 24, 32, "object", S2),
    ("Future/Fut_S2_Ai_NoWaterSign.png", 32, 24, "object", S2),
    ("Future/Fut_S2_Trashed_PizzaBoxes.png", 48, 32, "object", S2),
    ("Future/Fut_S2_Trashed_Papers.png", 64, 32, "object", S2),
    ("Future/Fut_S2_Trashed_BrokenChair.png", 32, 32, "object", S2),
    ("Future/Fut_S2_Trashed_CoffeeCups.png", 24, 16, "object", S2),
    ("Future/Fut_S2_Trashed_SnappedKeyboard.png", 32, 16, "object", S2),
    ("Future/Fut_S3_Cold_Frost.png", 64, 48, "object", S3),
    ("Future/Fut_S3_Cold_Icicles.png", 64, 16, "object", S3),
    ("Future/Fut_S3_Cold_NpcBlanket.png", 32, 48, "object", S3),
    ("Future/Fut_S3_Hot_HeatHazeOverlay.png", 768, 448, "overlay", (255, 80, 40, 60)),
    ("Future/Fut_S3_Hot_MeltedChocolate.png", 16, 16, "object", S3),
    ("Future/Fut_S3_Hot_NpcSweating.png", 32, 48, "object", S3),
    ("Future/Fut_S3_Off_AcOffDisplay.png", 64, 32, "object", S3),
    ("Future/Fut_S3_Off_WindowOpen.png", 64, 48, "object", S3),
    ("Future/Fut_S3_Off_NpcNormal.png", 32, 48, "object", S3),
    ("Future/Fut_S3_Unset_NpcDefault.png", 32, 48, "object", S3),
    ("Endings/End_I_WinWithAi.png", 640, 360, "ending", GOOD),
    ("Endings/End_II_WinGetJob.png", 640, 360, "ending", GOOD),
    ("Endings/End_III_ButterflyTornado.png", 640, 360, "ending", SECRET),
    ("Endings/End_IV_LoseWellFed.png", 640, 360, "ending", BAD),
    ("Endings/End_V_BeatenUp.png", 640, 360, "ending", BAD),
    ("Endings/End_VI_BasicLose.png", 640, 360, "ending", BAD),
    ("UI/Ui_SocketCloseup.png", 256, 256, "ui", UI),
    ("UI/Ui_AiLaptopScreen.png", 320, 200, "ui", UI),
    ("UI/Ui_AcRemoteCloseup.png", 160, 256, "ui", UI),
    ("UI/Ui_BoardCloseup.png", 320, 200, "ui", UI),
]

FONT = {
    "A": "010 101 111 101 101",
    "B": "110 101 110 101 110",
    "C": "011 100 100 100 011",
    "D": "110 101 101 101 110",
    "E": "111 100 110 100 111",
    "F": "111 100 110 100 100",
    "G": "011 100 101 101 011",
    "H": "101 101 111 101 101",
    "I": "111 010 010 010 111",
    "J": "001 001 001 101 010",
    "K": "101 101 110 101 101",
    "L": "100 100 100 100 111",
    "M": "101 111 111 101 101",
    "N": "101 111 111 111 101",
    "O": "010 101 101 101 010",
    "P": "110 101 110 100 100",
    "Q": "010 101 101 111 011",
    "R": "110 101 110 101 101",
    "S": "011 100 010 001 110",
    "T": "111 010 010 010 010",
    "U": "101 101 101 101 111",
    "V": "101 101 101 101 010",
    "W": "101 101 111 111 101",
    "X": "101 101 010 101 101",
    "Y": "101 101 010 010 010",
    "Z": "111 001 010 100 111",
    "0": "111 101 101 101 111",
    "1": "010 110 010 010 111",
    "2": "110 001 010 100 111",
    "3": "110 001 010 001 110",
    "4": "101 101 111 001 001",
    "5": "111 100 110 001 110",
    "6": "011 100 110 101 010",
    "7": "111 001 010 010 010",
    "8": "010 101 010 101 010",
    "9": "010 101 011 001 110",
    " ": "000 000 000 000 000",
}


def draw_label(rows, label, width, height, fill):
    text_width = 4 * len(label) - 1
    if text_width > width - 6 or 5 > height - 6:
        label = label.split()[-1]
        text_width = 4 * len(label) - 1

    scale = min(8, (width - 6) // text_width, (height - 6) // 5)
    if scale < 1:
        return

    left = (width - text_width * scale) // 2
    top = (height - 5 * scale) // 2
    red, green, blue, _ = fill
    # Compare luma in thousandths so the threshold is exact.
    luma = 299 * red + 587 * green + 114 * blue
    ink = 0 if luma > 140_000 else 255
    stroke = bytes((ink, ink, ink, 255)) * scale

    for index, character in enumerate(label):
        glyph_left = left + index * 4 * scale
        for y, glyph_row in enumerate(FONT[character].split()):
            row_start = top + y * scale
            for x, pixel in enumerate(glyph_row):
                if pixel == "1":
                    start = 4 * (glyph_left + x * scale)
                    for row in rows[row_start:row_start + scale]:
                        row[start:start + len(stroke)] = stroke


def chunk(kind, data):
    payload = kind + data
    return struct.pack(">I", len(data)) + payload + struct.pack(">I", zlib.crc32(payload))


def make_png(relative_path, width, height, kind, fill):
    pixel = bytes(fill)
    if kind == "overlay":
        rows = [bytearray(pixel * width) for _ in range(height)]
    else:
        border = bytes(tuple(channel // 2 for channel in fill[:3]) + (255,))
        edge = border * width
        middle = border * 2 + pixel * (width - 4) + border * 2
        rows = [
            bytearray(edge if y < 2 or y >= height - 2 else middle)
            for y in range(height)
        ]

    label = Path(relative_path).stem.split("_", 1)[1].replace("_", " ").upper()
    draw_label(rows, label, width, height, fill)
    scanlines = b"".join(b"\x00" + row for row in rows)

    header = struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", header)
        + chunk(b"IDAT", zlib.compress(scanlines, 9))
        + chunk(b"IEND", b"")
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=DEFAULT_OUTPUT, help="override the output directory")
    parser.add_argument("--force", action="store_true", help="overwrite existing files")
    parser.add_argument("--list", action="store_true", help="print paths and sizes without writing")
    args = parser.parse_args()

    if args.list:
        for relative_path, width, height, _, _ in MANIFEST:
            print(f"{relative_path} {width}x{height}")
        return

    created = skipped = 0
    for entry in MANIFEST:
        relative_path = entry[0]
        output = args.out / relative_path
        output.parent.mkdir(parents=True, exist_ok=True)
        try:
            with output.open("wb" if args.force else "xb") as file:
                file.write(make_png(*entry))
        except FileExistsError:
            print(f"skip {relative_path}")
            skipped += 1
        else:
            created += 1

    print(f"created {created}, skipped {skipped}")


if __name__ == "__main__":
    main()
