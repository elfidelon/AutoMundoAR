# Arma la documentación de Inmersión y Gamificación en PDF (Carta, vertical).
# Uso: .tools/venv/bin/python Docs/Documentacion/generar.py
#
# - Lee documento.html y rellena:
#     <!--CODIGO Archivo.cs|firma del método-->  fragmento real del script (de la firma a su llave de cierre)
#     <!--PRUEBAS-->                             resultados de Docs/Video/pruebas*.tsv (grabación de Unity)
#     <!--PRUEBAS_IPHONE-->                      Docs/Documentacion/pruebas_iphone.json (las llena el equipo)
#     <!--INDICE-->                              índice con el número de página real de cada título
# - Copia y reduce las capturas de Docs/Video/fotos a cap/ y las imágenes de la revista a img/.
# - Imprime con Google Chrome dos veces: la primera para saber en qué página cae cada título.
import html, json, os, re, shutil, subprocess, sys
from pathlib import Path

import math

import pymupdf as fitz
from PIL import Image

AQUI = Path(__file__).resolve().parent
RAIZ = AQUI.parent.parent
SCRIPTS = RAIZ / "Assets/AutoMundo/Scripts"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
SALIDA = AQUI / "AutoMundoAR_Documentacion_Gamificacion.pdf"

PALABRAS = r"\b(public|private|protected|static|const|readonly|void|bool|int|float|string|return|if|else|for|foreach|in|new|true|false|null|class|override|var|while|break|switch|case|default|using|get|set|out|typeof|yield)\b"


def resaltar(codigo):
    tokens = re.split(r'("(?:[^"\\]|\\.)*"|//[^\n]*)', codigo)
    partes = []
    for t in tokens:
        if t.startswith('"'):
            partes.append('<span class="cad">' + html.escape(t) + "</span>")
        elif t.startswith("//"):
            partes.append('<span class="com">' + html.escape(t) + "</span>")
        else:
            e = html.escape(t)
            e = re.sub(PALABRAS, r'<span class="pal">\1</span>', e)
            e = re.sub(r"\b(\d+(?:\.\d+)?f?)\b", r'<span class="num">\1</span>', e)
            partes.append(e)
    return "".join(partes)


def fragmento(archivo, firma):
    lineas = (SCRIPTS / archivo).read_text(encoding="utf-8").split("\n")
    inicio = next(i for i, l in enumerate(lineas) if firma in l)
    # Incluye los comentarios que están justo arriba.
    while inicio > 0 and lineas[inicio - 1].strip().startswith("//"):
        inicio -= 1
    nivel, abierto, fin = 0, False, inicio
    for i in range(inicio, len(lineas)):
        nivel += lineas[i].count("{") - lineas[i].count("}")
        if "{" in lineas[i]:
            abierto = True
        if abierto and nivel == 0:
            fin = i
            break
        if not abierto and lineas[i].rstrip().endswith(";"):
            fin = i
            break
    bloque = lineas[inicio:fin + 1]
    sangria = min(len(l) - len(l.lstrip()) for l in bloque if l.strip())
    texto = "\n".join(l[sangria:] for l in bloque)
    clase = archivo.replace(".cs", "")
    return (f'<figure class="codigo"><figcaption><span>{clase}.cs</span>'
            f'<span class="linea">líneas {inicio + 1}–{fin + 1}</span></figcaption>'
            f"<pre>{resaltar(texto)}</pre></figure>")


# Octalysis: valoración del equipo (0 a 10). Orden del octágono de Yu-kai Chou, en sentido horario desde arriba.
OCTALYSIS = [
    ("1. Significado épico", 3), ("3. Creatividad y retroalimentación", 6), ("5. Influencia social", 1),
    ("7. Imprevisibilidad y curiosidad", 8), ("8. Pérdida y evitación", 2), ("6. Escasez e impaciencia", 4),
    ("4. Propiedad y posesión", 6), ("2. Desarrollo y logro", 9),
]


def octalysis_svg():
    cx, cy, r = 330, 215, 150
    def punto(i, radio):
        a = math.radians(-90 + i * 45 - 22.5 + 22.5)
        return cx + radio * math.cos(a), cy + radio * math.sin(a)
    partes = [f'<svg viewBox="0 0 660 430" width="70%" style="display:block;margin:0 auto">']
    for nivel in (2, 4, 6, 8, 10):
        pts = " ".join(f"{x:.1f},{y:.1f}" for x, y in (punto(i, r * nivel / 10) for i in range(8)))
        partes.append(f'<polygon points="{pts}" fill="{"#E8EEF8" if nivel == 10 else "none"}" stroke="#C9D3E3" stroke-width="1"/>')
    for i in range(8):
        x, y = punto(i, r)
        partes.append(f'<line x1="{cx}" y1="{cy}" x2="{x:.1f}" y2="{y:.1f}" stroke="#C9D3E3"/>')
    pts = " ".join(f"{x:.1f},{y:.1f}" for x, y in (punto(i, r * v / 10) for i, (_, v) in enumerate(OCTALYSIS)))
    partes.append(f'<polygon points="{pts}" fill="rgba(245,194,17,0.45)" stroke="#0B2A5E" stroke-width="2.5"/>')
    for i, (nombre, valor) in enumerate(OCTALYSIS):
        x, y = punto(i, r * valor / 10)
        partes.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="4.5" fill="#0B2A5E"/>')
        lx, ly = punto(i, r + 24)
        ancla = "middle" if abs(lx - cx) < 10 else ("start" if lx > cx else "end")
        partes.append(f'<text x="{lx:.1f}" y="{ly + 4:.1f}" text-anchor="{ancla}" font-size="12" font-weight="600" fill="#0B2A5E">{html.escape(nombre)}'
                      f' <tspan fill="#D8352A">{valor}</tspan></text>')
    partes.append(f'<text x="18" y="420" font-size="11" fill="#5B6B88">← extrínsecos (cerebro izquierdo)</text>')
    partes.append(f'<text x="642" y="420" font-size="11" fill="#5B6B88" text-anchor="end">intrínsecos (cerebro derecho) →</text>')
    partes.append("</svg>")
    return "".join(partes)


def anexo_preguntas():
    fuente = (SCRIPTS / "Revista.cs").read_text(encoding="utf-8")
    modelos = re.findall(r'id = "([a-z0-9]+)", nombre = "([^"]+)", pagina = "([^"]+)"', fuente)
    filas = []
    for m in re.finditer(r'new Pregunta \{ tipo = (\w+), modelo = (-?\w+), correcta = (\d), texto = "([^"]+)", explicacion = "([^"]+)",\s*opciones = new\[\] \{ ([^}]+) \} \}', fuente):
        tipo = {"opcionMultiple": "Opción múltiple", "tocaPieza": "Toca la pieza", "escaneaPagina": "Escanea la página"}[m.group(1)]
        opciones = re.findall(r'"([^"]+)"', m.group(6))
        correcta = int(m.group(3))
        modelo = m.group(2)
        seccion = modelos[int(modelo)][2] if modelo.lstrip("-").isdigit() and int(modelo) >= 0 else "(se busca en la revista)"
        ops = " · ".join(("<b>" + html.escape(o) + "</b>") if i == correcta else html.escape(o) for i, o in enumerate(opciones))
        filas.append(f"<tr><td>{len(filas) + 1}</td><td>{html.escape(m.group(4))}</td><td>{tipo}</td><td>{html.escape(seccion)}</td><td>{ops}</td></tr>")
    return ('<table><caption>Las 15 preguntas (en negritas, la respuesta correcta)</caption><thead><tr><th>#</th><th>Pregunta</th><th>Tipo</th>'
            '<th>Sección</th><th>Opciones</th></tr></thead><tbody>' + "".join(filas) + "</tbody></table>")


def tabla_pruebas():
    filas = []
    for nombre, momento in (("pruebas.tsv", "Recorrido completo"), ("pruebas_reapertura.tsv", "Al volver a abrir la app")):
        ruta = RAIZ / "Docs/Video" / nombre
        if not ruta.exists():
            continue
        for linea in ruta.read_text(encoding="utf-8").splitlines():
            if not linea.strip():
                continue
            sistema, prueba, estado, obtenido = (linea.split("\t") + ["", "", "", ""])[:4]
            clase = "ok" if estado == "OK" else "falla"
            filas.append(f"<tr><td>{len(filas) + 1}</td><td>{html.escape(sistema)}</td><td>{html.escape(prueba)}</td>"
                         f"<td class='obtenido'>{html.escape(obtenido)}</td><td class='{clase}'>{'Correcto' if estado == 'OK' else 'Falla'}</td></tr>")
    total = len(filas)
    correctas = sum(1 for f in filas if "class='ok'" in f)
    cuerpo = "\n".join(filas)
    return (f'<p class="resumen-pruebas"><b>{correctas} de {total}</b> comprobaciones correctas.</p>'
            f'<table class="pruebas"><thead><tr><th>#</th><th>Sistema</th><th>Qué se comprobó</th><th>Valor obtenido</th><th>Resultado</th></tr></thead>'
            f"<tbody>{cuerpo}</tbody></table>")


def tabla_iphone():
    ruta = AQUI / "pruebas_iphone.json"
    datos = json.loads(ruta.read_text(encoding="utf-8")) if ruta.exists() else {"dispositivo": "", "fecha": "", "pruebas": []}
    filas = []
    for p in datos["pruebas"]:
        resultado = p.get("resultado", "").strip()
        clase = "pendiente" if not resultado else ("ok" if resultado.lower().startswith("correct") else "falla")
        filas.append(f"<tr><td>{html.escape(p['prueba'])}</td><td class='{clase}'>{html.escape(resultado or 'Por registrar')}</td>"
                     f"<td>{html.escape(p.get('observacion', ''))}</td></tr>")
    encabezado = ""
    if datos.get("dispositivo"):
        encabezado = f"<p>Dispositivo: <b>{html.escape(datos['dispositivo'])}</b> · Fecha: {html.escape(datos.get('fecha', ''))}</p>"
    return (encabezado + '<table class="pruebas"><thead><tr><th>Prueba en el iPhone con la revista impresa</th><th>Resultado</th><th>Observación</th></tr></thead>'
            f"<tbody>{''.join(filas)}</tbody></table>")


def preparar_imagenes(texto):
    (AQUI / "cap").mkdir(exist_ok=True)
    (AQUI / "img").mkdir(exist_ok=True)
    especiales = {"00_splash": RAIZ / "Docs/Capturas/Menu_PantallaInicio.png"}
    for nombre in sorted(set(re.findall(r'src="cap/([^"]+)\.jpg"', texto))):
        origen = especiales.get(nombre, RAIZ / "Docs/Video/fotos" / (nombre + ".png"))
        destino = AQUI / "cap" / (nombre + ".jpg")
        if origen.exists():
            im = Image.open(origen).convert("RGB")
            im.thumbnail((620, 1400))
            im.save(destino, quality=88)
        elif not destino.exists():
            print("Falta la captura", nombre)
    copias = {
        "img/revista-": RAIZ / "Docs/Revista/png",
        "img/boceto-": RAIZ / "Docs/Bocetos/png",
    }
    for prefijo, carpeta in copias.items():
        for nombre in sorted(set(re.findall(r'src="' + re.escape(prefijo) + r'([^"]+)\.jpg"', texto))):
            origen = carpeta / (nombre + ".png")
            destino = AQUI / (prefijo + nombre + ".jpg")
            if origen.exists():
                im = Image.open(origen).convert("RGB")
                im.thumbnail((1400, 1400))
                im.save(destino, quality=86)
            else:
                print("Falta", origen)
    # Boceto del documento preliminar (página 3 de Docs/proyecto.pdf) y el auto de la portada.
    if 'img/preliminar-p3.jpg' in texto:
        pagina = fitz.open(RAIZ / "Docs/proyecto.pdf")[2]
        pagina.get_pixmap(dpi=150).save(AQUI / "img/preliminar-p3.png")
        Image.open(AQUI / "img/preliminar-p3.png").convert("RGB").save(AQUI / "img/preliminar-p3.jpg", quality=86)
        (AQUI / "img/preliminar-p3.png").unlink()
    if 'img/auto_deportivo.png' in texto:
        shutil.copy(RAIZ / "Arte/png/autos/auto_deportivo.png", AQUI / "img/auto_deportivo.png")
    for nombre in sorted(set(re.findall(r'src="img/(ins_[a-z_]+|ic_[a-z_]+)\.png"', texto))):
        carpeta = "insignias" if nombre.startswith("ins_") else "iconos"
        shutil.copy(RAIZ / "Arte/png" / carpeta / (nombre + ".png"), AQUI / "img" / (nombre + ".png"))


def imprimir(html_final, pdf):
    temporal = AQUI / "_documento_final.html"
    temporal.write_text(html_final, encoding="utf-8")
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--no-pdf-header-footer", "--allow-file-access-from-files",
                    "--virtual-time-budget=8000", f"--print-to-pdf={pdf}", temporal.as_uri()],
                   check=True, capture_output=True)
    return temporal


def paginas_de_titulos(pdf, titulos):
    documento = fitz.open(pdf)
    paginas = {}
    for clave, texto in titulos:
        buscado = re.sub(r"\s+", " ", texto).strip()
        for numero, pagina in enumerate(documento, start=1):
            contenido = re.sub(r"\s+", " ", pagina.get_text())
            if ("⟨" + clave.replace("-", "_") + "⟩").lower() in contenido.lower():
                paginas[clave] = numero
                break
    return paginas, len(documento)


def main():
    texto = (AQUI / "documento.html").read_text(encoding="utf-8")
    texto = re.sub(r"<!--CODIGO ([^|]+)\|(.+?)-->", lambda m: fragmento(m.group(1).strip(), m.group(2).strip()), texto)
    texto = texto.replace("<!--PRUEBAS-->", tabla_pruebas())
    texto = texto.replace("<!--OCTALYSIS-->", octalysis_svg())
    texto = texto.replace("<!--PREGUNTAS-->", anexo_preguntas())
    texto = texto.replace("<!--PRUEBAS_IPHONE-->", tabla_iphone())
    preparar_imagenes(texto)

    # Títulos para el índice: <h1 id="..">, <h2 id=".."> con data-indice.
    titulos = re.findall(r'<(h[12])[^>]*\bid="([^"]+)"[^>]*>(.*?)</h[12]>', texto, flags=re.S)

    def etiqueta(t):
        chico = re.search(r"<small>(.*?)</small>", t)
        resto = re.sub(r"<small>.*?</small>", "", t)
        resto = re.sub(r"<[^>]+>", "", resto).strip()
        return (chico.group(1).capitalize() + ". " + resto) if chico else resto

    limpio = [(nivel, clave, etiqueta(t)) for nivel, clave, t in titulos]

    def con_marcas(t):
        # Marca invisible (texto blanco de 1 pt) para encontrar en qué página cae cada título.
        return re.sub(r'(<(h[12])[^>]*\bid="([^"]+)"[^>]*>)', lambda m: m.group(1) + f'<span class="marca">⟨{m.group(3).replace("-", "_")}⟩</span>', t)

    def indice(paginas):
        filas = []
        for nivel, clave, t in limpio:
            if clave.startswith("sin-indice"):
                continue
            n = paginas.get(clave, "")
            filas.append(f'<li class="{nivel}"><a href="#{clave}"><span>{html.escape(t)}</span><i></i><b>{n}</b></a></li>')
        return '<ol class="indice">' + "\n".join(filas) + "</ol>"

    primera = con_marcas(texto.replace("<!--INDICE-->", indice({c: 0 for _, c, _ in limpio})))
    imprimir(primera, SALIDA)
    paginas, total = paginas_de_titulos(SALIDA, [(c, t) for _, c, t in limpio])
    final = con_marcas(texto.replace("<!--INDICE-->", indice(paginas)))
    temporal = imprimir(final, SALIDA)
    temporal.unlink()
    faltan = [c for _, c, _ in limpio if c not in paginas and not c.startswith("sin-indice")]
    print(f"Listo: {SALIDA} · {total} páginas" + (f" · sin página: {faltan}" if faltan else ""))


if __name__ == "__main__":
    main()
