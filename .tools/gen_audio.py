import math, random, struct, wave, sys
SR = 44100
def guardar(ruta, m):
    pico = max(abs(x) for x in m) or 1
    with wave.open(ruta, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes(b''.join(struct.pack('<h', int(x / pico * 0.85 * 32767)) for x in m))
def motor(dur=2.0, f0=48.0):
    random.seed(7); n = int(SR * dur); m = []; ruido = 0.0
    fases = [random.random() * 6.28 for _ in range(12)]
    for i in range(n):
        t = i / SR
        tono = sum(math.sin(2 * math.pi * f0 * h * t + fases[h]) / h ** 1.05 for h in range(1, 12))
        golpe = 0.72 + 0.28 * math.sin(2 * math.pi * 24 * t) * math.sin(2 * math.pi * 3 * t)
        ruido = 0.93 * ruido + 0.07 * random.uniform(-1, 1)
        m.append(math.tanh(1.5 * tono * golpe) + ruido * 1.3)
    cruce = int(SR * 0.08)
    for i in range(cruce):
        a = i / cruce
        m[i] = m[i] * a + m[n - cruce + i] * (1 - a)
    return m[:n - cruce]
def notas(lista, dur, decaimiento):
    m = [0.0] * int(SR * (dur * len(lista) + 0.5))
    for k, f in enumerate(lista):
        ini = int(SR * dur * k)
        for i in range(len(m) - ini):
            t = i / SR
            m[ini + i] += math.exp(-t * decaimiento) * (math.sin(2 * math.pi * f * t) + 0.35 * math.sin(4 * math.pi * f * t))
    return m
carpeta = sys.argv[1]
guardar(carpeta + '/motor.wav', motor())
guardar(carpeta + '/logro.wav', notas([784, 988, 1319], 0.09, 7))
guardar(carpeta + '/error.wav', notas([196, 165], 0.11, 12))
