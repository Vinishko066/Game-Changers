"""Synthesize the project's mono PCM audio and record reproducibility hashes."""

import hashlib
import math
from pathlib import Path
import random
import struct
import wave


RATE = 44100
FADE = round(0.005 * RATE)
ROOT = Path(__file__).resolve().parents[2]
AUDIO = ROOT / 'Hackathon2026/Assets/_Game/Art/Audio'
MANIFEST = ROOT / 'wave5/C06-evidence/audio-manifest.md'


def silence(seconds):
    return [0.0] * round(seconds * RATE)


def layer(buffer, start, length, frequency, gain=1, end=None, color=0,
          noise=0, decay=2, wobble=0, seed=0):
    """Add an enveloped oscillator or filtered-noise voice, wrapping tails."""
    rng = random.Random(seed)
    offset = round(start * RATE)
    frames = round(length * RATE)
    phase = 0.0
    filtered = 0.0
    glide = 0 if end is None else end - frequency
    for sample in range(frames):
        position = sample / frames
        t = sample / RATE
        phase += math.tau * (frequency + glide * position) / RATE
        phase_modulated = phase + wobble * math.sin(math.tau * 5 * t)
        signal = math.sin(phase_modulated)
        if color:
            signal += color * (0.55 * math.sin(2 * phase_modulated)
                               + 0.25 * math.sin(3 * phase_modulated))
        if noise:
            filtered += 0.35 * (rng.uniform(-1, 1) - filtered)
            signal = signal * (1 - noise) + filtered * noise
        edge = min(1.0, sample / FADE, (frames - 1 - sample) / FADE)
        buffer[(offset + sample) % len(buffer)] += (
            signal * gain * edge * math.exp(-decay * position))


def chord(buffer, start, length, frequencies, **voice):
    for frequency in frequencies:
        layer(buffer, start, length, frequency, **voice)


def effects():
    result = {}

    def effect(name, length, level=-8):
        buffer = silence(length)
        result[name] = (buffer, level)
        return buffer

    layer(effect('ui_navigate', .04, -14), 0, .04, 1150, decay=4)
    for name, notes in [('ui_confirm', (520, 780)), ('ui_back', (660, 410))]:
        sound = effect(name, .15)
        for index, note in enumerate(notes):
            layer(sound, index * .058, .09, note, color=.35, decay=3)

    sound = effect('popup_open', .2)
    layer(sound, 0, .19, 240, end=1200, gain=.65, noise=.7, decay=.9)
    layer(sound, .125, .07, 920, gain=.38, color=.7, decay=5)
    layer(effect('popup_close', .18), 0, .18, 920, end=175, noise=.62)
    layer(effect('focus', .05, -22), 0, .05, 880, decay=5)
    sound = effect('talk', .12, -12)
    for harmonic, gain in [(1, .75), (2, .5), (4, .32), (7, .16)]:
        layer(sound, 0, .12, 165 * harmonic, end=195 * harmonic,
              gain=gain, wobble=.35, decay=1.8)

    layer(effect('challenge_step', .06), 0, .06, 740, end=590, color=.6, decay=3.5)
    layer(effect('challenge_wrong', .25), 0, .25, 115, end=77, color=1.3, wobble=.8)
    sound = effect('challenge_success', .5, -5)
    for index, note in enumerate((523, 659, 784)):
        layer(sound, index * .105, .285, note, color=.35, decay=2.5)
    sound = effect('challenge_fail', .6, -6)
    for index, note in enumerate((392, 294, 196)):
        layer(sound, index * .15, .29, note, end=note * .84, color=.8, decay=2)
    layer(effect('countdown_tick', .08, -13), 0, .08, 1340, end=825, noise=.4, decay=6)

    sound = effect('commit_socket', .4)
    layer(sound, .02, .09, 190, end=95, color=1, decay=5)
    for index in range(7):
        layer(sound, .09 + index * .038, .065, 250 + 49 * index,
              gain=(7 - index) / 8, noise=.92, seed=index, decay=4)
    sound = effect('commit_server', .5)
    for index in range(5):
        layer(sound, index * .05, .055, 760 + 65 * index, gain=.65,
              noise=.66, color=.5, seed=index + 10, decay=5)
    layer(sound, .27, .21, 880, color=.35, decay=2.6)
    sound = effect('commit_ac', .45)
    layer(sound, 0, .105, 1120, color=.3, decay=2.2)
    layer(sound, .075, .375, 190, end=62, gain=.68, noise=.85)

    for name, a, b in [('travel_to_future', 185, 695), ('travel_to_now', 695, 135)]:
        sound = effect(name, 1.2, -5)
        layer(sound, 0, 1.2, a, end=b, gain=.52, noise=.76, decay=.6)
        for index, multiple in enumerate((1, 1.5, 2.01, 3.01)):
            layer(sound, .07 + index * .045, .96, a * multiple, end=b * multiple,
                  gain=.25, wobble=.2 * index, decay=1.8)

    sound = effect('door_knock', .4)
    for offset, note in ((.02, 165), (.19, 142)):
        layer(sound, offset, .18, note, end=68, noise=.38, color=.58, decay=6)

    sound = effect('ending_good', 2.5, -4)
    for index, note in enumerate((523, 659, 784, 1046)):
        layer(sound, index * .22, .66, note, color=.8, decay=2.4)
    chord(sound, .67, 1.8, (262, 330, 392, 523), gain=.35, color=.35, decay=2.4)
    sound = effect('ending_bad', 2.5, -5)
    for index, note in enumerate((349, 311, 262, 185)):
        layer(sound, index * .38, 1.13 if index == 3 else .46, note,
              end=note * .83, color=1.25, wobble=.42, decay=1.3)
    sound = effect('ending_secret', 3, -5)
    for index, note in enumerate((196, 277, 330, 466, 698)):
        layer(sound, index * .27, 1.86, note * .8, end=note, gain=.65,
              color=.24, wobble=.65, decay=1.6)

    for index in range(1, 5):
        layer(effect(f'footstep_{index}', .07, -18), 0, .07, 92 + 13 * index,
              end=36 + 4 * index, noise=.69, seed=629 + index, decay=5)
    return result


def music(future):
    beat = .6
    buffer = silence(14 * 4 * beat)
    progression = (0, 7, 9, 5, 0, 7, 9, 5, 0, 7, 9, 5, 2, 7)
    minor_chords = {0, 7} if future else {2, 9}
    phrase = (0, 2, 1, 2, 0, 3, 2, 1)
    for bar, offset in enumerate(progression):
        if future and offset == 9:
            offset = 8
        third = 3 if offset in minor_chords else 4
        harmony = (0, third, 7, 12)
        root = 130.8128 * 2 ** (offset / 12)
        start = bar * 4 * beat
        for index, degree in enumerate(phrase):
            when = start + index * beat / 2
            note = root * 2 ** (harmony[degree] / 12)
            layer(buffer, when, .41 if future else .23, note * (1.995 if future else 4),
                  gain=.26, color=.15 if future else .68, wobble=.16 if future else 0)
        for index in (0, 2):
            layer(buffer, start + index * beat, .77, root / 2, gain=.41,
                  color=.21 if future else .52)
        for degree in harmony[:3]:
            note = root * 2 ** (degree / 12)
            layer(buffer, start + .28, 2.44, note * (.997 if future else 1),
                  gain=.11, color=.12, decay=1.8)
        for index in range(8):
            layer(buffer, start + index * beat / 2, .08, 180 if index % 4 == 0 else 850,
                  end=47 if index % 4 == 0 else 460, gain=.14 if future else .22,
                  noise=.24 if index % 4 == 0 else .94, seed=800 + 8 * bar + index, decay=5)
    return buffer


def hard_techno():
    """Original hard-techno loop for the Future: 150 BPM, distorted rumble kick, rave lead.

    Genre-style only (driving kick, offbeat hats, minor riff, hoover stabs); no melody is copied.
    16 bars: 1-4 kick + rumble + hats, 5-8 add claps and the riff, 9-16 full with hoover stabs.
    """
    bpm = 150
    beat = 60 / bpm
    bars = 16
    buffer = silence(bars * 4 * beat)
    a2 = 110.0
    riff = (0, 0, 12, 0, 3, 0, 10, 7, 0, 0, 12, 0, 15, 12, 10, 7)  # semitones over A, one bar of 16ths
    roots = (0, 0, -2, -4)  # A, A, G, F: the riff follows the bass every bar
    for bar in range(bars):
        start = bar * 4 * beat
        root = a2 * 2 ** (roots[bar % 4] / 12)
        for step in range(4):
            when = start + step * beat
            # distorted kick: pitch drop plus click
            layer(buffer, when, .32, 170, end=42, gain=1.25, color=.35, decay=3.2)
            layer(buffer, when, .012, 3200, gain=.35, noise=.6, decay=9, seed=2000 + bar * 4 + step)
            # rumble: dark low tail on the offbeat 16ths
            for sub in (1, 2, 3):
                layer(buffer, when + sub * beat / 4, beat / 4 * .95, root / 2 * 1.002, gain=.22 - .04 * sub,
                      color=.9, noise=.25, decay=2.5, seed=2100 + bar * 16 + step * 4 + sub)
            # offbeat open hat
            layer(buffer, when + beat / 2, .11, 7000, gain=.16, noise=.97, decay=4, seed=2300 + bar * 4 + step)
        for sixteenth in range(16):
            layer(buffer, start + sixteenth * beat / 4, .025, 9000, gain=.07 if sixteenth % 2 else .1,
                  noise=.98, decay=7, seed=2400 + bar * 16 + sixteenth)
        if bar >= 4:
            for clap in (1, 3):
                for flam in range(3):
                    layer(buffer, start + clap * beat + flam * .009, .16, 1400, end=900, gain=.22,
                          noise=.92, decay=4.5, seed=2600 + bar * 8 + clap * 3 + flam)
            for sixteenth, semitone in enumerate(riff):
                note = root * 2 * 2 ** (semitone / 12)
                layer(buffer, start + sixteenth * beat / 4, beat / 4 * .8, note, gain=.15, color=1.4,
                      decay=3.5, wobble=.05)
                layer(buffer, start + sixteenth * beat / 4, beat / 4 * .8, note * 1.007, gain=.08, color=1.4, decay=3.5)
        if bar >= 8 and bar % 2 == 0:
            # hoover stab: detuned minor chord that bends down over two beats
            for semitone in (0, 3, 7, 12):
                for detune in (.994, 1.0, 1.006):
                    layer(buffer, start, 2 * beat, root * 2 * 2 ** (semitone / 12) * detune * 1.06,
                          end=root * 2 * 2 ** (semitone / 12) * detune, gain=.045, color=1.2, wobble=.5, decay=1.2)
        if bar == bars - 1:
            # snare roll back into the loop start
            for hit in range(8):
                layer(buffer, start + 2 * beat + hit * beat / 4, .08, 1800, gain=.08 + .02 * hit,
                      noise=.9, decay=5, seed=2800 + hit)
    # drive the whole mix like an overdriven master bus
    peak = max(map(abs, buffer)) or 1.0
    return [math.tanh(2.2 * sample / peak) for sample in buffer]


def hard_techno_now():
    """The Now's sibling of hard_techno(): same 150 BPM and 16 bars, so travel crossfades in place.

    Brighter and lighter: bouncy offbeat bass instead of the rumble, a cleaner high riff over
    A-D-C-G, rising arpeggio stabs, claps from bar 2 and less drive. Original material, genre-style only.
    """
    bpm = 150
    beat = 60 / bpm
    bars = 16
    buffer = silence(bars * 4 * beat)
    a2 = 110.0
    riff = (0, 7, 12, 7, 3, 7, 15, 12, 0, 7, 12, 7, 10, 12, 7, 3)
    roots = (0, 5, 3, -2)  # A, D, C, G
    for bar in range(bars):
        start = bar * 4 * beat
        root = a2 * 2 ** (roots[bar % 4] / 12)
        for step in range(4):
            when = start + step * beat
            layer(buffer, when, .26, 160, end=48, gain=1.1, color=.25, decay=3.6)
            layer(buffer, when, .01, 3800, gain=.3, noise=.6, decay=9, seed=3000 + bar * 4 + step)
            # offbeat bass, the bounce of hard dance
            layer(buffer, when + beat / 2, beat / 2 * .8, root / 2, gain=.32, color=.7, decay=3, seed=3100 + bar * 4 + step)
            layer(buffer, when + beat / 2, .1, 8000, gain=.13, noise=.97, decay=4, seed=3200 + bar * 4 + step)
        for sixteenth in range(16):
            layer(buffer, start + sixteenth * beat / 4, .02, 10000, gain=.06 if sixteenth % 2 else .085,
                  noise=.98, decay=7, seed=3300 + bar * 16 + sixteenth)
        if bar >= 2:
            for clap in (1, 3):
                for flam in range(2):
                    layer(buffer, start + clap * beat + flam * .008, .14, 1600, end=1000, gain=.18,
                          noise=.9, decay=5, seed=3400 + bar * 8 + clap * 2 + flam)
        if bar >= 4:
            for sixteenth, semitone in enumerate(riff):
                note = root * 4 * 2 ** (semitone / 12)
                layer(buffer, start + sixteenth * beat / 4, beat / 4 * .7, note, gain=.11, color=.7, decay=4)
                layer(buffer, start + sixteenth * beat / 4, beat / 4 * .7, note * 1.005, gain=.05, color=.7, decay=4)
        if bar >= 8 and bar % 4 == 0:
            # rising arpeggio stab: minor triad climbing over one beat
            for index, semitone in enumerate((0, 3, 7, 12, 15, 19)):
                layer(buffer, start + index * beat / 6, beat * .6, root * 2 * 2 ** (semitone / 12),
                      gain=.06, color=1.0, decay=2.4)
        if bar == bars - 1:
            for hit in range(8):
                layer(buffer, start + 2 * beat + hit * beat / 4, .07, 2000, gain=.06 + .015 * hit,
                      noise=.9, decay=5, seed=3800 + hit)
    peak = max(map(abs, buffer)) or 1.0
    return [math.tanh(1.6 * sample / peak) for sample in buffer]


TV_STYLES = {
    # name: beats per minute, bars, chord roots (semitones from C3), chord shape, lead color, lead octave
    'lofi': (76, 8, (0, 9, 5, 7), (0, 4, 7, 11), .2, 2),
    'chiptune': (144, 16, (0, 0, 5, 7, 9, 9, 5, 7), (0, 4, 7, 12), 1.1, 4),
    'jazz': (112, 12, (2, 7, 0, 9, 2, 7, 0, 0), (0, 3, 7, 10), .35, 2),
    'synthwave': (100, 12, (9, 5, 0, 7), (0, 3, 7, 12), .9, 2),
}


def tv_music(style):
    """A short seamless loop per TV channel. Whole bars, tails wrap to the start."""
    bpm, bars, roots, shape, lead_color, octave = TV_STYLES[style]
    beat = 60 / bpm
    buffer = silence(bars * 4 * beat)
    rng = random.Random(len(style) * 97)
    for bar in range(bars):
        offset = roots[bar % len(roots)]
        if style in ('jazz', 'synthwave') and offset in (0, 5):
            shape_here = (0, 4, 7, 11 if style == 'jazz' else 12)
        else:
            shape_here = shape
        root = 130.8128 * 2 ** (offset / 12)
        start = bar * 4 * beat
        # pads / chords
        if style == 'lofi':
            chord(buffer, start + .04, 4 * beat * .95, [root * 2 ** (d / 12) for d in shape_here],
                  gain=.09, color=.1, decay=.9, wobble=.05)
        elif style == 'jazz':
            for hit in (0, 1.5, 2.5):
                chord(buffer, start + hit * beat, beat * .7, [root * 2 ** (d / 12) for d in shape_here],
                      gain=.07, color=.25, decay=3)
        elif style == 'synthwave':
            chord(buffer, start, 4 * beat, [root * 2 ** (d / 12) * 1.003 for d in shape_here],
                  gain=.07, color=.9, decay=.5, wobble=.08)
        # bass
        if style == 'jazz':
            walk = (0, 4, 7, 9)
            for index, step in enumerate(walk):
                layer(buffer, start + index * beat, beat * .9, root / 2 * 2 ** (step / 12),
                      gain=.38, color=.3, decay=2.2)
        elif style == 'synthwave':
            for index in range(8):
                layer(buffer, start + index * beat / 2, beat * .45, root / 2, gain=.3, color=1.0, decay=3)
        elif style == 'chiptune':
            for index in range(4):
                layer(buffer, start + index * beat, beat * .5, root / 2, gain=.3, color=1.3, decay=2)
        else:
            for index in (0, 2.5):
                layer(buffer, start + index * beat, beat * 1.2, root / 2, gain=.34, color=.15, decay=1.6)
        # lead melody
        steps = 8 if style == 'chiptune' else 4
        for index in range(steps):
            if style != 'chiptune' and rng.random() < .3:
                continue
            degree = shape_here[rng.randrange(len(shape_here))] + (12 if rng.random() < .3 else 0)
            when = start + index * 4 * beat / steps
            if style == 'jazz' and index % 2:
                when += beat * .17  # swing
            layer(buffer, when, 4 * beat / steps * (.55 if style == 'chiptune' else 1.1),
                  root * 2 ** (octave - 1) * 2 ** (degree / 12), gain=.17,
                  color=lead_color, decay=2.6, wobble=.12 if style == 'lofi' else 0)
        # drums
        for index in range(8):
            when = start + index * beat / 2
            if index % 4 == 0:
                layer(buffer, when, .12, 150, end=45, gain=.32, noise=.2, decay=5, seed=900 + bar * 8 + index)
            elif index % 4 == 2:
                layer(buffer, when, .1, 300, end=180, gain=.2 if style != 'lofi' else .12,
                      noise=.85, decay=5, seed=950 + bar * 8 + index)
            if style != 'jazz' or index % 2 == 0:
                layer(buffer, when, .05, 900, end=600, gain=.06 if style == 'lofi' else .09,
                      noise=.95, decay=6, seed=990 + bar * 8 + index)
        if style == 'lofi':
            # vinyl crackle
            for index in range(6):
                layer(buffer, start + rng.random() * 4 * beat, .015, 2000, gain=.05, noise=1,
                      decay=8, seed=1200 + bar * 6 + index)
    return buffer


def write_audio(folder, name, samples, max_db):
    for index in range(FADE):
        gain = index / FADE
        samples[index] *= gain
        samples[-1 - index] *= gain
    scale = 32767 * 10 ** (max_db / 20) / max(map(abs, samples))
    pcm = [round(sample * scale) for sample in samples]
    path = folder / f'{name}.wav'
    with wave.open(str(path), 'wb') as output:
        output.setparams((1, 2, RATE, 0, 'NONE', 'not compressed'))
        output.writeframes(struct.pack(f'<{len(pcm)}h', *pcm))
    peak = 20 * math.log10(max(map(abs, pcm)) / 32768)
    checksum = hashlib.sha256(path.read_bytes()).hexdigest()
    return f'| `{path.name}` | {len(pcm) / RATE:.3f} s | {peak:.2f} | `{checksum}` |'


def main():
    sfx = AUDIO / 'Sfx'
    tracks = AUDIO / 'Music'
    for folder in (sfx, tracks, MANIFEST.parent):
        folder.mkdir(parents=True, exist_ok=True)
    rows = ['# C06 audio manifest', '', '| File | Duration | Peak dBFS | SHA-256 |',
            '|---|---:|---:|---|']
    for name, (samples, level) in effects().items():
        rows.append(write_audio(sfx, name, samples, level))
    # The Now plays the brighter hard-techno sibling of the Future loop (user request, wave 6).
    # music(False) is the original calm version.
    rows.append(write_audio(tracks, 'music_now', hard_techno_now(), -5.0))
    # The Future plays an original hard-techno loop (user request, wave 6). music(True) is the old calm version.
    # Peak -5.9 dBFS keeps the dense, driven mix about 2.5 dB louder than the Now loop instead of 5.
    rows.append(write_audio(tracks, 'music_future', hard_techno(), -5.9))
    for style in TV_STYLES:
        rows.append(write_audio(tracks, f'music_tv_{style}', tv_music(style), -3.1))
    MANIFEST.write_bytes(('\n'.join(rows) + '\n').encode('utf-8'))


if __name__ == '__main__':
    main()
