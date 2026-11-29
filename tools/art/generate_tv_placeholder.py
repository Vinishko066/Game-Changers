"""Generates the placeholder TV sprites (32 PPU pixel art) for the Now/Future TV.

All three PNGs share one canvas, so they stack exactly with the same bottom-centre pivot:
  Obj_Tv.png        body, stand and a dark screen
  Obj_TvScreen.png  white screen pixels only, tinted per channel at runtime
  Obj_TvCrack.png   crack lines over the screen, used for the broken Future TV

Standard library only. Run from the repo root: python tools/art/generate_tv_placeholder.py
"""
import os
import struct
import zlib

W, H = 44, 38
OUT = os.path.join("Hackathon2026", "Assets", "_Game", "Art", "Sprites", "Placeholders", "V3")

CLEAR = (0, 0, 0, 0)
OUTLINE = (24, 22, 30, 255)
BODY = (58, 56, 70, 255)
BODY_LIGHT = (86, 84, 102, 255)
SCREEN_DARK = (18, 26, 30, 255)
STAND = (40, 38, 48, 255)
LED = (230, 70, 80, 255)
WHITE = (255, 255, 255, 255)
CRACK = (210, 230, 235, 255)

SCREEN = (5, 5, 39, 27)  # x0, y0, x1, y1 (exclusive), y down from the top


def blank():
    return [[CLEAR for _ in range(W)] for _ in range(H)]


def rect(img, x0, y0, x1, y1, color):
    for y in range(y0, y1):
        for x in range(x0, x1):
            img[y][x] = color


def body():
    img = blank()
    rect(img, 1, 1, W - 1, 31, OUTLINE)
    rect(img, 2, 2, W - 2, 30, BODY)
    rect(img, 2, 2, W - 2, 4, BODY_LIGHT)
    x0, y0, x1, y1 = SCREEN
    rect(img, x0 - 1, y0 - 1, x1 + 1, y1 + 1, OUTLINE)
    rect(img, x0, y0, x1, y1, SCREEN_DARK)
    img[28][W - 6] = LED
    img[28][W - 7] = LED
    # stand: neck and foot
    rect(img, 19, 31, 25, 34, STAND)
    rect(img, 12, 34, 32, 37, OUTLINE)
    rect(img, 13, 35, 31, 36, STAND)
    return img


def screen():
    img = blank()
    x0, y0, x1, y1 = SCREEN
    rect(img, x0, y0, x1, y1, WHITE)
    return img


def crack():
    img = blank()
    path = [(20, 6), (21, 8), (19, 10), (22, 13), (20, 16), (23, 19), (21, 22), (24, 25)]
    branches = [(22, 13), (25, 12), (28, 11), (31, 9)], [(20, 16), (16, 18), (12, 19), (9, 21)]
    for (ax, ay), (bx, by) in zip(path, path[1:]):
        line(img, ax, ay, bx, by)
    for branch in branches:
        for (ax, ay), (bx, by) in zip(branch, branch[1:]):
            line(img, ax, ay, bx, by)
    return img


def line(img, ax, ay, bx, by):
    steps = max(abs(bx - ax), abs(by - ay), 1)
    for i in range(steps + 1):
        x = round(ax + (bx - ax) * i / steps)
        y = round(ay + (by - ay) * i / steps)
        img[y][x] = CRACK


def write_png(path, img):
    raw = b"".join(b"\x00" + b"".join(struct.pack("4B", *px) for px in row) for row in img)

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xFFFFFFFF)

    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)


def zzz():
    """A 9x9 white letter Z with a dark outline, used by the sleeping students."""
    size = 9
    img = [[CLEAR for _ in range(size)] for _ in range(size)]
    letter = set()
    for x in range(2, 7):
        letter.add((x, 2))
        letter.add((x, 6))
    for step in range(1, 4):
        letter.add((6 - step, 2 + step))
    for (x, y) in letter:
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                if (x + dx, y + dy) not in letter and 0 <= x + dx < size and 0 <= y + dy < size:
                    img[y + dy][x + dx] = OUTLINE
    for (x, y) in letter:
        img[y][x] = WHITE
    return img


def main():
    global W, H
    os.makedirs(OUT, exist_ok=True)
    for name, img in (("Obj_Tv", body()), ("Obj_TvScreen", screen()), ("Obj_TvCrack", crack())):
        path = os.path.join(OUT, name + ".png")
        write_png(path, img)
        print(path)
    W = H = 9
    path = os.path.join(OUT, "Fx_Zzz.png")
    write_png(path, zzz())
    print(path)


if __name__ == "__main__":
    main()
