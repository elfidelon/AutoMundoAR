"""«Ruta AutoMundo»: música de fondo de la app, sintetizada por código (sin muestras).
Lazo de 16 compases a 104 BPM (La menor: Am F C G) que se repite sin cortes.
Uso: .tools/venv/bin/python .tools/gen_musica.py Assets/AutoMundo/Audio/musica.wav
Todo se calcula de forma circular (FFT y np.roll), así que el final empata con el principio.
"""
import sys, wave
import numpy as np

SR = 44100
BPM = 104
COMPAS = 4 * 60 / BPM
COMPASES = 16
N = int(round(SR * COMPAS * COMPASES))
rng = np.random.default_rng(11)
t_total = np.arange(N) / SR


def hz(midi):
    return 440.0 * 2 ** ((midi - 69) / 12)


def pista():
    return np.zeros(N)


def pegar(destino, sonido, inicio):
    """Suma un sonido envolviéndolo al principio si se pasa del final (lazo perfecto)."""
    ini = int(round(inicio * SR)) % N
    fin = ini + len(sonido)
    if fin <= N:
        destino[ini:fin] += sonido
    else:
        corte = N - ini
        destino[ini:] += sonido[:corte]
        destino[:fin - N] += sonido[corte:]


def filtro(senal, corte, q=0.7, tipo='bajo'):
    """Filtro suave en frecuencia (circular)."""
    espectro = np.fft.rfft(senal)
    f = np.fft.rfftfreq(len(senal), 1 / SR)
    r = f / corte
    if tipo == 'bajo':
        h = 1 / np.sqrt(1 + r ** 4)
    else:
        h = r ** 2 / np.sqrt(1 + r ** 4)
    return np.fft.irfft(espectro * h, len(senal))


def eco(senal, retardo, mezcla, repeticiones=4, caida=0.45):
    salida = senal.copy()
    paso = int(round(retardo * SR))
    for k in range(1, repeticiones + 1):
        salida += np.roll(senal, paso * k) * mezcla * caida ** (k - 1)
    return salida


def envolvente(n, ataque, caida, sostener=0.0):
    t = np.arange(n) / SR
    env = np.minimum(1, t / max(ataque, 1e-4))
    return env * (sostener + (1 - sostener) * np.exp(-t / caida))


# Acordes (MIDI): Am, F, C, G
ACORDES = [
    (57, [57, 60, 64, 69]),
    (53, [53, 57, 60, 65]),
    (48, [52, 55, 60, 64]),
    (55, [55, 59, 62, 67]),
]

pad, bajo, arpegio, melodia = pista(), pista(), pista(), pista()
bombo, caja, platillo = pista(), pista(), pista()

for c in range(COMPASES):
    raiz, notas = ACORDES[c % 4]
    t0 = c * COMPAS
    dur = int(SR * COMPAS)
    tt = np.arange(dur + int(SR * 0.6)) / SR

    # Pad: varias ondas desafinadas, ataque lento.
    env = np.minimum(1, tt / 0.35) * np.clip((COMPAS + 0.6 - tt) / 0.6, 0, 1)
    voz = np.zeros_like(tt)
    for nota in notas:
        for desaf in (-0.11, 0.0, 0.12):
            f = hz(nota + 12) * 2 ** (desaf / 12)
            fase = rng.random() * 6.28
            voz += np.sin(2 * np.pi * f * tt + fase) + 0.3 * np.sin(4 * np.pi * f * tt + fase)
    pegar(pad, voz * env / 12, t0)

    # Bajo: corcheas sobre la raíz, octava abajo en el último tiempo.
    for k in range(8):
        nota = raiz - 12 + (12 if k == 7 else 0)
        n = int(SR * COMPAS / 8 * 0.92)
        ts = np.arange(n) / SR
        f = hz(nota)
        onda = np.sin(2 * np.pi * f * ts) + 0.35 * np.sin(4 * np.pi * f * ts) + 0.12 * np.sin(6 * np.pi * f * ts)
        pegar(bajo, onda * envolvente(n, 0.004, 0.16, 0.35) * np.clip((n - np.arange(n)) / 300, 0, 1), t0 + k * COMPAS / 8)

    # Arpegio en semicorcheas desde el compás 5.
    if c >= 4:
        patron = [0, 2, 1, 3, 2, 1, 3, 2]
        for k in range(16):
            nota = notas[patron[k % 8]] + 24
            n = int(SR * 0.32)
            ts = np.arange(n) / SR
            f = hz(nota)
            onda = np.sin(2 * np.pi * f * ts) + 0.25 * np.sin(4 * np.pi * f * ts)
            vel = 0.85 if k % 4 == 0 else 0.6
            pegar(arpegio, onda * envolvente(n, 0.002, 0.09) * vel, t0 + k * COMPAS / 16)

    # Melodía corta en los compases 9 a 16.
    if c >= 8:
        frases = {
            0: [(0, 76, 1), (1, 74, 0.5), (1.5, 72, 0.5), (2, 72, 1.5)],
            1: [(0, 72, 1), (1, 69, 1), (2, 72, 0.5), (2.5, 74, 1.5)],
            2: [(0, 76, 1), (1, 79, 0.5), (1.5, 76, 0.5), (2, 74, 1.5)],
            3: [(0, 74, 1), (1, 71, 1), (2, 74, 2)],
        }
        for golpe, nota, largo in frases[c % 4]:
            n = int(SR * largo * COMPAS / 4)
            ts = np.arange(n) / SR
            f = hz(nota)
            vibrato = 1 + 0.004 * np.sin(2 * np.pi * 5.2 * ts) * np.minimum(1, ts / 0.25)
            fase = 2 * np.pi * np.cumsum(f * vibrato) / SR
            onda = np.sin(fase) + 0.18 * np.sin(2 * fase) + 0.06 * np.sin(3 * fase)
            env = np.minimum(1, ts / 0.03) * np.clip((n - np.arange(n)) / (SR * 0.08), 0, 1) * (0.75 + 0.25 * np.exp(-ts / 0.3))
            pegar(melodia, onda * env, t0 + golpe * COMPAS / 4)

    # Batería: bombo en 1 y 3 (y un extra), caja en 2 y 4, platillo cerrado en corcheas.
    for golpe in (0, 2, 2.5) if c % 2 else (0, 2):
        n = int(SR * 0.4)
        ts = np.arange(n) / SR
        f = 45 + 80 * np.exp(-ts / 0.035)
        golpe_b = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-ts / 0.16)
        pegar(bombo, golpe_b, t0 + golpe * COMPAS / 4)
    if c >= 2:
        for golpe in (1, 3):
            n = int(SR * 0.25)
            ts = np.arange(n) / SR
            ruido = rng.uniform(-1, 1, n) * np.exp(-ts / 0.06)
            tono = np.sin(2 * np.pi * 190 * ts) * np.exp(-ts / 0.05) * 0.6
            pegar(caja, ruido + tono, t0 + golpe * COMPAS / 4)
    for k in range(8):
        n = int(SR * 0.06)
        ts = np.arange(n) / SR
        pegar(platillo, rng.uniform(-1, 1, n) * np.exp(-ts / 0.018) * (1.0 if k % 2 else 0.6), t0 + k * COMPAS / 8)

# Filtros y efectos (todo circular).
pad = filtro(pad, 1800)
bajo = filtro(bajo, 420)
arpegio = eco(filtro(arpegio, 3200), COMPAS * 3 / 16, 0.45)
melodia = eco(filtro(melodia, 4200), COMPAS * 3 / 8, 0.3, 3)
caja = filtro(filtro(caja, 5200), 160, tipo='alto')
platillo = filtro(platillo, 7000, tipo='alto')

# El pad y el bajo bajan un poco con cada bombo (bombeo suave).
duck = np.ones(N)
for c in range(COMPASES):
    for golpe in range(4):
        ini = int(round((c * COMPAS + golpe * COMPAS / 4) * SR)) % N
        n = int(SR * 0.22)
        curva = 1 - 0.35 * np.exp(-np.arange(n) / (SR * 0.07))
        idx = (ini + np.arange(n)) % N
        duck[idx] = np.minimum(duck[idx], curva)


def nivel(x, objetivo):
    return x / (np.sqrt(np.mean(x ** 2)) + 1e-9) * objetivo


mezcla = (
    nivel(pad, 0.10) * duck
    + nivel(bajo, 0.16) * duck
    + nivel(arpegio, 0.06)
    + nivel(melodia, 0.07)
    + nivel(bombo, 0.13)
    + nivel(caja, 0.05)
    + nivel(platillo, 0.022)
)
mezcla = np.tanh(mezcla * 1.6) / 1.6
mezcla = mezcla / np.max(np.abs(mezcla)) * 0.89

destino = sys.argv[1] if len(sys.argv) > 1 else 'musica.wav'
with wave.open(destino, 'wb') as w:
    w.setnchannels(1)
    w.setsampwidth(2)
    w.setframerate(SR)
    w.writeframes((mezcla * 32767).astype('<i2').tobytes())
print(destino, f'{N / SR:.1f} s')
