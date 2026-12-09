"""Synthesizes the vehicle and crane sound loops and one-shots and the dust puff texture: our own work, no third-party source.

Loops are built from whole cycles and circularly filtered, so they repeat without a seam. Every output is mono 16-bit
44.1 kHz. Run from the project root (needs numpy, scipy and Pillow):

    python .claude/scripts/SynthVehicleFx.py

Writes Assets/Game/Audio/Vehicles/*.wav and Assets/Game/Vehicles/Fx/DustPuff.png. Fixed seeds: the same files every run.
Then import them with VehicleFxSetup.cs (ClaudeVehicleFxSetup.Assets).
"""
import os
import numpy as np
from scipy.io import wavfile
from PIL import Image

SR = 44100
AUDIO_DIR = "Assets/Game/Audio/Vehicles"
FX_DIR = "Assets/Game/Vehicles/Fx"


def periodic_noise(length, low, high, rng, slope=0.0):
    """Noise inside a band that repeats exactly every `length` samples."""
    freqs = np.fft.rfftfreq(length, 1.0 / SR)
    mag = np.zeros(len(freqs))
    band = (freqs >= low) & (freqs <= high)
    mag[band] = (freqs[band] / max(low, 1.0)) ** (-slope)
    spec = mag * np.exp(1j * rng.uniform(0, 2 * np.pi, len(freqs)))
    x = np.fft.irfft(spec, length)
    return x / np.max(np.abs(x))


def lowpass(x, cutoff):
    """Smooth circular low-pass; keeps a periodic signal periodic."""
    spec = np.fft.rfft(x)
    freqs = np.fft.rfftfreq(len(x), 1.0 / SR)
    spec *= 1.0 / (1.0 + (freqs / cutoff) ** 4)
    return np.fft.irfft(spec, len(x))


def highpass(x, cutoff):
    spec = np.fft.rfft(x)
    freqs = np.fft.rfftfreq(len(x), 1.0 / SR)
    spec *= 1.0 - 1.0 / (1.0 + (freqs / cutoff) ** 4)
    return np.fft.irfft(spec, len(x))


def normalize(x, peak=0.8):
    return x / np.max(np.abs(x)) * peak


def engine(seconds, firing, decay, jitter, grit, noise, cutoff, seed):
    """An engine loop: harmonics of the firing rate, an uneven firing pattern, combustion noise, saturation."""
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    cycles = int(round(firing * seconds / 2)) * 2  # even, so the half-rate wobble below is whole too
    f0 = cycles / seconds
    t = np.arange(length) / SR
    x = np.zeros(length)
    for k in range(1, 48):
        x += k ** (-decay) * np.sin(2 * np.pi * k * f0 * t + rng.uniform(0, 2 * np.pi))
    # Cylinders that do not fire evenly: slow amplitude wobble at half and quarter of the firing rate.
    wobble = 1.0 + jitter * np.sin(2 * np.pi * (f0 / 2) * t + rng.uniform(0, 6.28))
    wobble += 0.5 * jitter * np.sin(2 * np.pi * (f0 / 4 if cycles % 4 == 0 else f0 / 2) * t + rng.uniform(0, 6.28))
    x = np.tanh(grit * normalize(x, 1.0) * wobble)
    pulse = 0.5 + 0.5 * np.cos(2 * np.pi * f0 * t)
    x += noise * periodic_noise(length, 80, 3000, rng, slope=0.6) * pulse
    return normalize(lowpass(x, cutoff))


def roll(seconds, seed):
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    base = periodic_noise(length, 120, 3600, rng, slope=0.7)
    crackle = np.zeros(length)
    crackle[rng.integers(0, length, size=int(seconds * 90))] = rng.uniform(0.4, 1.0, size=int(seconds * 90))
    crackle = highpass(lowpass(crackle, 5000), 600)
    swell = 1.0 + 0.15 * np.sin(2 * np.pi * (4 / seconds) * t) + 0.1 * np.sin(2 * np.pi * (9 / seconds) * t)
    return normalize((base * 0.8 + crackle * 3.0) * swell)


def skid(seconds, seed):
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    x = np.zeros(length)
    for freq, amp in ((1750, 1.0), (2630, 0.55), (3510, 0.3)):
        f = round(freq * seconds) / seconds
        vibrato = 1.0 + 0.012 * np.sin(2 * np.pi * (6 / seconds) * t + rng.uniform(0, 6.28))
        x += amp * np.sin(2 * np.pi * f * np.cumsum(vibrato) / SR + rng.uniform(0, 6.28))
    # cumsum drifts the phase: pull it back to a whole loop by cross-fading the ends
    x = x * 0.5 + 0.9 * periodic_noise(length, 1200, 5500, rng, slope=0.2)
    return normalize(circular_seam(x))


def circular_seam(x, fade=2048):
    """Makes a signal loop: cross-fades its tail into its head."""
    x = x.copy()
    ramp = np.linspace(0.0, 1.0, fade)
    head = x[:fade].copy()
    tail = x[-fade:].copy()
    x[:fade] = head * ramp + tail * (1.0 - ramp)
    return x[:-fade]


def nitro(seconds, seed):
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    roar = periodic_noise(length, 250, 7000, rng, slope=0.35)
    rumble = lowpass(periodic_noise(length, 40, 300, rng, slope=0.0), 250)
    flutter = 1.0 + 0.25 * np.sin(2 * np.pi * (round(34 * seconds) / seconds) * t)
    return normalize((roar * 0.9 + rumble * 1.3) * flutter)


def jump(seed):
    rng = np.random.default_rng(seed)
    length = int(0.6 * SR)
    t = np.arange(length) / SR
    thump = np.sin(2 * np.pi * np.cumsum(50 + 90 * np.exp(-t * 22)) / SR) * np.exp(-t * 9)
    spring = np.sin(2 * np.pi * np.cumsum(220 + 380 * (1 - np.exp(-t * 14))) / SR) * np.exp(-t * 12) * 0.35
    air = highpass(rng.standard_normal(length), 1500) * np.exp(-t * 18) * 0.25
    return normalize(thump + spring + air)


def impact(seed, start, body):
    rng = np.random.default_rng(seed)
    length = int(0.8 * SR)
    t = np.arange(length) / SR
    thud = np.sin(2 * np.pi * np.cumsum(38 + (start - 38) * np.exp(-t * 18)) / SR) * np.exp(-t * body)
    noise = lowpass(rng.standard_normal(length), 1800) * np.exp(-t * 30) * 0.8
    debris = np.zeros(length)
    hits = rng.integers(0, int(0.3 * SR), size=26)
    debris[hits] = rng.uniform(0.3, 1.0, size=26)
    debris = highpass(lowpass(debris, 4500), 500) * 4.0 * np.exp(-t * 8)
    x = thud + noise + debris
    x[:64] *= np.linspace(0.0, 1.0, 64)
    return normalize(x)


def hydraulic(seconds, seed):
    """A pump whine with a low motor throb and a hiss of oil; loops."""
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    x = np.zeros(length)
    for k, amp in ((1, 1.0), (2, 0.5), (3, 0.3), (5, 0.15)):
        f = round(210 * k * seconds) / seconds
        x += amp * np.sin(2 * np.pi * f * t + rng.uniform(0, 6.28))
    throb = 1.0 + 0.3 * np.sin(2 * np.pi * (round(11 * seconds) / seconds) * t)
    hiss = highpass(periodic_noise(length, 1500, 7000, rng, slope=0.1), 1200) * 0.25
    rumble = lowpass(periodic_noise(length, 40, 200, rng, slope=0.0), 160) * 0.8
    return normalize(np.tanh(1.6 * (x * 0.4 * throb + rumble)) + hiss)


def winch(seconds, seed):
    """A geared motor with a ratcheting cable drum: a steady click train over a whirr; loops."""
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    clicks_per_second = round(26 * seconds) / seconds
    phase = (t * clicks_per_second) % 1.0
    click = np.exp(-phase * 55.0) * (0.7 + 0.3 * np.sin(2 * np.pi * 3 * t / seconds * np.round(seconds)))
    ring = click * np.sin(2 * np.pi * 900 * t)
    whirr = np.sin(2 * np.pi * (round(130 * seconds) / seconds) * t) * 0.5
    whirr += np.sin(2 * np.pi * (round(260 * seconds) / seconds) * t + 1.0) * 0.3
    noise = periodic_noise(length, 300, 4000, rng, slope=0.5) * 0.25
    return normalize(ring * 1.3 + whirr + noise)


def magnet_hum(seconds, seed):
    """Mains hum and its harmonics with a faint electrical crackle; loops."""
    rng = np.random.default_rng(seed)
    length = int(seconds * SR)
    t = np.arange(length) / SR
    x = np.zeros(length)
    for k, amp in ((1, 1.0), (2, 0.7), (3, 0.55), (4, 0.3), (6, 0.2)):
        f = round(50 * k * seconds) / seconds
        x += amp * np.sin(2 * np.pi * f * t + rng.uniform(0, 6.28))
    x = np.tanh(1.8 * x / np.max(np.abs(x)))
    crackle = np.zeros(length)
    crackle[rng.integers(0, length, size=int(seconds * 14))] = rng.uniform(0.3, 1.0, size=int(seconds * 14))
    crackle = highpass(lowpass(crackle, 7000), 2000) * 2.0
    swell = 1.0 + 0.08 * np.sin(2 * np.pi * (round(3 * seconds) / seconds) * t)
    return normalize(x * swell + crackle * 0.5)


def magnet_switch(rising, seed):
    """A relay click and a zap that climbs when the magnet goes on and falls when it goes off."""
    rng = np.random.default_rng(seed)
    length = int(0.45 * SR)
    t = np.arange(length) / SR
    click = highpass(rng.standard_normal(length), 800) * np.exp(-t * 220) * 1.2
    sweep = (150 + 650 * (1 - np.exp(-t * 14))) if rising else (700 - 520 * (1 - np.exp(-t * 14)))
    zap = np.sin(2 * np.pi * np.cumsum(sweep) / SR) * np.exp(-t * (11 if rising else 8)) * 0.6
    hum = np.sin(2 * np.pi * 100 * t) * np.exp(-t * 9) * 0.4
    x = click + zap + hum
    x[:32] *= np.linspace(0.0, 1.0, 32)
    return normalize(x)


def clank(seed, heavy):
    """Metal meeting metal: a thud, inharmonic ringing and a scrape of grit."""
    rng = np.random.default_rng(seed)
    length = int(0.9 * SR)
    t = np.arange(length) / SR
    thud = np.sin(2 * np.pi * np.cumsum(60 + 120 * np.exp(-t * 40)) / SR) * np.exp(-t * (14 if heavy else 22))
    ring = np.zeros(length)
    for freq, amp in ((420, 1.0), (910, 0.7), (1530, 0.5), (2370, 0.3)):
        ring += amp * np.sin(2 * np.pi * freq * t + rng.uniform(0, 6.28)) * np.exp(-t * (9 + freq / 400))
    grit = highpass(lowpass(rng.standard_normal(length), 6000), 1500) * np.exp(-t * 60) * 0.8
    x = thud * 1.2 + ring * (0.7 if heavy else 0.4) + grit
    x[:32] *= np.linspace(0.0, 1.0, 32)
    return normalize(x)


def write_wav(name, x):
    os.makedirs(AUDIO_DIR, exist_ok=True)
    wavfile.write(os.path.join(AUDIO_DIR, name), SR, (np.clip(x, -1, 1) * 32767).astype(np.int16))


def dust_puff(size=128, seed=7):
    """A soft, uneven round puff: white, the shape is all in the alpha."""
    rng = np.random.default_rng(seed)
    ys, xs = np.mgrid[0:size, 0:size] / (size - 1) * 2 - 1
    alpha = np.zeros((size, size))
    for _ in range(14):
        cx, cy = rng.uniform(-0.35, 0.35, 2)
        r = rng.uniform(0.25, 0.5)
        alpha += np.exp(-(((xs - cx) ** 2 + (ys - cy) ** 2) / (r * r)) * 2.2) * rng.uniform(0.4, 1.0)
    alpha = alpha / alpha.max()
    edge = np.clip(1.0 - np.sqrt(xs ** 2 + ys ** 2), 0.0, 1.0)
    alpha = np.clip(alpha * np.minimum(1.0, edge * 2.5), 0.0, 1.0)
    pixels = np.zeros((size, size, 4), dtype=np.uint8)
    pixels[..., :3] = 255
    pixels[..., 3] = (alpha * 255).astype(np.uint8)
    os.makedirs(FX_DIR, exist_ok=True)
    Image.fromarray(pixels, "RGBA").save(os.path.join(FX_DIR, "DustPuff.png"))


def main():
    write_wav("truck_idle.wav", engine(2.0, 22, 1.1, 0.25, 2.0, 0.25, 1800, 11))
    write_wav("truck_load.wav", engine(2.0, 38, 0.9, 0.12, 3.0, 0.40, 3500, 12))
    write_wav("buggy_idle.wav", engine(2.0, 36, 0.8, 0.20, 2.5, 0.20, 3000, 13))
    write_wav("buggy_load.wav", engine(2.0, 70, 0.7, 0.08, 3.5, 0.35, 5500, 14))
    write_wav("tire_roll.wav", roll(1.5, 21))
    write_wav("tire_skid.wav", skid(1.2, 22))
    write_wav("nitro_loop.wav", nitro(1.5, 23))
    write_wav("jump.wav", jump(31))
    write_wav("impact_1.wav", impact(41, 120, 9.0))
    write_wav("impact_2.wav", impact(42, 95, 7.5))
    write_wav("impact_3.wav", impact(43, 140, 11.0))
    write_wav("crane_hydraulic.wav", hydraulic(1.6, 51))
    write_wav("crane_winch.wav", winch(1.5, 52))
    write_wav("magnet_hum.wav", magnet_hum(1.6, 53))
    write_wav("magnet_on.wav", magnet_switch(True, 54))
    write_wav("magnet_off.wav", magnet_switch(False, 55))
    write_wav("magnet_grip.wav", clank(56, True))
    write_wav("magnet_release.wav", clank(57, False))
    dust_puff()
    print("done")


if __name__ == "__main__":
    main()
