# Arma el video demostrativo (1920×1080, 30 fps) con lo que grabó GrabarDemostracion en Docs/Video.
# Uso: .tools/venv/bin/python .tools/armar_video.py
#
# - Celular a la izquierda con los cuadros de Docs/Video/cuadros; a la derecha el título de cada sección.
# - Al empezar cada sección se detiene la imagen 1.8 s para leer el título.
# - Sonidos de la app (Assets/AutoMundo/Audio) en el cuadro exacto de cada toque, con la música de fondo.
# - Si existe Docs/Video/iphone_ar.mov (o .mp4), se inserta después del título de realidad aumentada:
#   es la grabación de pantalla del iPhone escaneando la revista en la computadora.
import subprocess, wave
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

RAIZ = Path(__file__).resolve().parent.parent
VIDEO = RAIZ / "Docs/Video"
AUDIO = RAIZ / "Assets/AutoMundo/Audio"
FUENTES = RAIZ / "Assets/AutoMundo/Fuentes"
SALIDA = VIDEO / "AutoMundoAR_Video_Demostrativo.mp4"
FPS, ANCHO, ALTO = 30, 1920, 1080
PAUSA = int(1.8 * FPS)

MARINO, NOCTURNO, AMBAR, HIELO = (11, 42, 94), (7, 27, 63), (245, 194, 17), (232, 238, 248)
TEL_ALTO = 960
TEL_ANCHO = round(TEL_ALTO * 1080 / 2340)
TEL_X, TEL_Y = 250, (ALTO - TEL_ALTO) // 2

titulo_f = lambda t: ImageFont.truetype(str(FUENTES / "BarlowCondensed-BoldItalic.ttf"), t)
texto_f = lambda t, peso="Regular": ImageFont.truetype(str(FUENTES / f"Barlow-{peso}.ttf"), t)

NOTA_AR = "Grabado en Unity con «Simular página». En el iPhone se escanea la revista en la computadora."
SUBTITULOS = {
    "Inicio de la aplicación": "Logo, bienvenida y nombre del lector: se guarda con PlayerPrefs y se usa en toda la app.",
    "Menú principal": "Iniciar nueva experiencia · Continuar · Logros · Configuración · Créditos · Salir.",
    "Logros al empezar: todos bloqueados": "Ocho logros: cinco a la vista y tres secretos.",
    "Configuración (engrane en todas las pantallas)": "Volumen de la música y de los efectos, música sí/no y nombre. Se guarda al cerrar.",
    "Iniciar nueva experiencia pide confirmación": "Borra todo lo guardado solo si el lector confirma.",
    "Continuar: la revista en la app": "Portada con la barra de páginas descubiertas.",
    "Realidad aumentada: escanear la revista": "Cada página con sello AR muestra su modelo 3D. +20 pts por página nueva.",
    "Interacciones con botones: rotar, zoom, color, sonido, ficha y acción": "Todo con botones, sin gestos. +10 pts por cada interacción nueva.",
    "Easter egg 1: cinco toques al claxon del clásico": "El auto despega, vibra el teléfono y se gana un logro secreto.",
    "Diez páginas, diez modelos con su acción": "F1, eléctrico, motor V8, llanta, frenos, suspensión, transmisión y turbo.",
    "Easter egg 2: la contraportada también es un marcador": "La página 18 no lleva sello, pero esconde la Copa AutoMundo.",
    "Barra de progreso en la portada de la revista": "10 de 10 páginas: logro Coleccionista.",
    "Galería 3D: solo los modelos ya escaneados": "Visor 3D con los mismos botones.",
    "Tabla de logros a mitad del recorrido": "Cada logro dice cuánto falta; los secretos solo muestran su pista.",
    "Examen de 15 preguntas · primer intento": "Verde o rojo con explicación. 11 de 15: «Te faltó poco».",
    "Segundo intento: 15 de 15": "Aprobado: insignia Piloto, +50 pts y el secreto de la pintura de oro.",
    "Easter egg 3: la pintura de oro ya está abierta": "El sexto color, antes con candado, pinta de oro cualquier modelo.",
    "Tabla de logros completa: 8 de 8": "Puntos, páginas, examen y logros guardados en el teléfono.",
    "Créditos": "Equipo, responsabilidades, modelos 3D, música, efectos y recursos.",
    "Salir": "El progreso queda guardado en el teléfono.",
}
CON_NOTA = {"Realidad aumentada: escanear la revista", "Interacciones con botones: rotar, zoom, color, sonido, ficha y acción",
            "Easter egg 1: cinco toques al claxon del clásico", "Diez páginas, diez modelos con su acción",
            "Easter egg 2: la contraportada también es un marcador", "Easter egg 3: la pintura de oro ya está abierta"}


def envolver(draw, texto, fuente, ancho):
    lineas, actual = [], ""
    for palabra in texto.split():
        prueba = (actual + " " + palabra).strip()
        if draw.textlength(prueba, font=fuente) <= ancho:
            actual = prueba
        else:
            lineas.append(actual)
            actual = palabra
    if actual:
        lineas.append(actual)
    return lineas


def franjas(draw, x, y, alto):
    for i in range(3):
        x0 = x + i * 46
        draw.polygon([(x0 + alto * 0.36, y), (x0 + alto * 0.36 + 26, y), (x0 + 26, y + alto), (x0, y + alto)], fill=AMBAR)


def fondo_seccion(numero, titulo, subtitulo, nota):
    im = Image.new("RGB", (ANCHO, ALTO), MARINO)
    d = ImageDraw.Draw(im)
    d.rectangle([0, 0, 900, ALTO], fill=NOCTURNO)
    franjas(d, 1660, 0, 150)
    x, ancho = 980, 820
    d.text((x, 150), "AUTOMUNDO AR · DEMOSTRACIÓN", font=texto_f(26, "SemiBold"), fill=AMBAR)
    if numero:
        d.text((x, 196), f"{numero:02d}", font=titulo_f(60), fill=(59, 109, 184))
    y = 290
    for linea in envolver(d, titulo.upper(), titulo_f(78), ancho):
        d.text((x, y), linea, font=titulo_f(78), fill="white")
        y += 84
    y += 24
    for linea in envolver(d, subtitulo, texto_f(34), ancho):
        d.text((x, y), linea, font=texto_f(34), fill=HIELO)
        y += 46
    if nota:
        y = max(y + 40, 860)
        d.rounded_rectangle([x, y, x + ancho, y + 92], radius=16, fill=(31, 78, 156))
        for i, linea in enumerate(envolver(d, nota, texto_f(26, "Medium"), ancho - 40)):
            d.text((x + 20, y + 14 + i * 34), linea, font=texto_f(26, "Medium"), fill="white")
    # marco del celular
    d.rounded_rectangle([TEL_X - 14, TEL_Y - 14, TEL_X + TEL_ANCHO + 14, TEL_Y + TEL_ALTO + 14], radius=58, fill=(3, 12, 32))
    return np.array(im)


def tarjeta(lineas, con_auto=True):
    im = Image.new("RGB", (ANCHO, ALTO), MARINO)
    d = ImageDraw.Draw(im)
    franjas(d, 1580, 0, 260)
    y = 250
    for texto, fuente, color in lineas:
        d.text((160, y), texto, font=fuente, fill=color)
        y += fuente.size + 28
    if con_auto:
        auto = Image.open(RAIZ / "Arte/png/autos/auto_deportivo.png").convert("RGBA")
        auto.thumbnail((720, 400))
        im.paste(auto, (ANCHO - auto.width - 120, ALTO - auto.height - 80), auto)
    return np.array(im)


MASCARA = Image.new("L", (TEL_ANCHO, TEL_ALTO), 0)
ImageDraw.Draw(MASCARA).rounded_rectangle([0, 0, TEL_ANCHO - 1, TEL_ALTO - 1], radius=46, fill=255)
MASCARA_NP = (np.array(MASCARA, dtype=np.float32) / 255.0)[..., None]


def con_telefono(base, pantalla):
    pantalla = pantalla.convert("RGB").resize((TEL_ANCHO, TEL_ALTO), Image.LANCZOS)
    cuadro = base.copy()
    zona = cuadro[TEL_Y:TEL_Y + TEL_ALTO, TEL_X:TEL_X + TEL_ANCHO].astype(np.float32)
    zona = zona * (1 - MASCARA_NP) + np.array(pantalla, dtype=np.float32) * MASCARA_NP
    cuadro[TEL_Y:TEL_Y + TEL_ALTO, TEL_X:TEL_X + TEL_ANCHO] = zona.astype(np.uint8)
    return cuadro


def leer_wav(nombre):
    with wave.open(str(AUDIO / nombre)) as w:
        datos = np.frombuffer(w.readframes(w.getnframes()), dtype=np.int16).astype(np.float32) / 32768
        return datos if w.getnchannels() == 1 else datos.reshape(-1, w.getnchannels()).mean(axis=1)


def clip_iphone():
    for ext in ("mov", "mp4", "MOV", "MP4"):
        ruta = VIDEO / f"iphone_ar.{ext}"
        if ruta.exists():
            return ruta
    return None


def cuadros_de_clip(ruta):
    proceso = subprocess.Popen(["ffmpeg", "-v", "error", "-i", str(ruta), "-vf", f"fps={FPS},scale={TEL_ANCHO}:{TEL_ALTO}:force_original_aspect_ratio=increase,crop={TEL_ANCHO}:{TEL_ALTO}",
                                "-f", "rawvideo", "-pix_fmt", "rgb24", "-"], stdout=subprocess.PIPE)
    tam = TEL_ANCHO * TEL_ALTO * 3
    while True:
        bloque = proceso.stdout.read(tam)
        if len(bloque) < tam:
            break
        yield Image.frombuffer("RGB", (TEL_ANCHO, TEL_ALTO), bloque)


def main():
    cuadros = sorted((VIDEO / "cuadros").glob("f_*.jpg"))
    eventos = [l.split("\t") for l in (VIDEO / "eventos.tsv").read_text(encoding="utf-8").splitlines() if l.strip()]
    titulos = [(int(c), v) for c, tipo, v in eventos if tipo == "titulo"]
    sonidos = [(int(c), v) for c, tipo, v in eventos if tipo == "sonido"]
    inicio_de = {c: (i + 1, t) for i, (c, t) in enumerate(titulos)}
    fondos = {}

    ffmpeg = subprocess.Popen(["ffmpeg", "-y", "-v", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{ANCHO}x{ALTO}", "-r", str(FPS),
                               "-i", "-", "-c:v", "libx264", "-preset", "medium", "-crf", "19", "-pix_fmt", "yuv420p",
                               str(VIDEO / "_sin_audio.mp4")], stdin=subprocess.PIPE)
    salida = 0
    origen_a_salida = {}

    def escribir(arreglo, veces=1):
        nonlocal salida
        for _ in range(veces):
            ffmpeg.stdin.write(arreglo.tobytes())
            salida += 1

    f_titulo, f_texto = titulo_f(150), texto_f(40)
    escribir(tarjeta([("AUTOMUNDO AR", f_titulo, (255, 255, 255)),
                      ("VIDEO DEMOSTRATIVO", titulo_f(64), AMBAR),
                      ("Revista didáctica de autos con realidad aumentada", f_texto, HIELO),
                      ("Fidel Reynoso · Juan Pablo Luna · Carlos Reynoso", texto_f(34, "Medium"), (255, 255, 255)),
                      ("Universidad La Salle Bajío · Diciembre 2026", texto_f(28), (166, 181, 198)),
                      ("Diseño de Apps de RA · Inmersión y Gamificación", texto_f(28), (166, 181, 198))]), 4 * FPS)

    seccion = fondo_seccion(1, titulos[0][1], SUBTITULOS.get(titulos[0][1], ""), None)
    escribir(con_telefono(seccion, Image.open(RAIZ / "Docs/Capturas/Menu_PantallaInicio.png")), int(2.2 * FPS))

    clip = clip_iphone()
    for i, ruta in enumerate(cuadros):
        pantalla = Image.open(ruta)
        if i in inicio_de:
            numero, titulo = inicio_de[i]
            if titulo not in fondos:
                fondos[titulo] = fondo_seccion(numero, titulo, SUBTITULOS.get(titulo, ""), NOTA_AR if titulo in CON_NOTA else None)
            seccion = fondos[titulo]
            escribir(con_telefono(seccion, pantalla), PAUSA)
            if clip and titulo.startswith("Realidad aumentada"):
                fondo_clip = fondo_seccion(numero, "En el iPhone, con la revista en la computadora", "La cámara reconoce la página y pone el modelo 3D sobre el teclado.", None)
                for pantalla_clip in cuadros_de_clip(clip):
                    escribir(con_telefono(fondo_clip, pantalla_clip))
        origen_a_salida[i] = salida
        escribir(con_telefono(seccion, pantalla))
    escribir(tarjeta([("GRACIAS", f_titulo, (255, 255, 255)),
                      ("AUTOMUNDO AR · LA REVISTA QUE SALE DE LA PÁGINA", titulo_f(56), AMBAR),
                      ("Proyecto de Unity: github.com/elfidelon/AutoMundoAR", f_texto, HIELO),
                      ("Unity 6 · Vuforia Engine 11 · iPhone", texto_f(32, "Medium"), (255, 255, 255))]), 4 * FPS)
    ffmpeg.stdin.close()
    ffmpeg.wait()

    # Audio: música de fondo en bucle y los efectos en su cuadro.
    total = int(salida / FPS * 44100) + 44100
    mezcla = np.zeros(total, dtype=np.float32)
    musica = leer_wav("musica.wav")
    repeticiones = np.tile(musica, total // len(musica) + 1)[:total] * 0.32
    rampa = np.linspace(0, 1, 44100 * 2)
    repeticiones[:len(rampa)] *= rampa
    repeticiones[-len(rampa) * 2:] *= np.linspace(1, 0, len(rampa) * 2)
    mezcla += repeticiones
    efectos = {n: leer_wav(n + ".wav") for n in ("clic", "encontrado", "logro", "error", "claxon")}
    volumen = {"clic": 0.45, "encontrado": 0.6, "logro": 0.55, "error": 0.55, "claxon": 0.75}
    for c, nombre in sonidos:
        if nombre not in efectos or c not in origen_a_salida:
            continue
        inicio = int(origen_a_salida[c] / FPS * 44100)
        datos = efectos[nombre] * volumen[nombre]
        fin = min(total, inicio + len(datos))
        mezcla[inicio:fin] += datos[:fin - inicio]
    mezcla = np.clip(mezcla, -1, 1)
    with wave.open(str(VIDEO / "_audio.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(44100)
        w.writeframes((mezcla * 32767).astype(np.int16).tobytes())
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", str(VIDEO / "_sin_audio.mp4"), "-i", str(VIDEO / "_audio.wav"),
                    "-c:v", "copy", "-c:a", "aac", "-b:a", "160k", "-shortest", "-movflags", "+faststart", str(SALIDA)], check=True)
    (VIDEO / "_sin_audio.mp4").unlink()
    (VIDEO / "_audio.wav").unlink()
    print(f"Listo: {SALIDA} · {salida / FPS:.1f} s" + (" · con clip del iPhone" if clip else ""))


if __name__ == "__main__":
    main()
