# Exporta cada pantalla del boceto (SVG) a PSD por capas, a PNG y a un PDF con una pantalla por página.
import copy, os, re, subprocess, sys, unicodedata
import xml.etree.ElementTree as ET
import resvg_py
from io import BytesIO
from PIL import Image

RAIZ = os.path.expanduser('~/AutoMundoAR')
SVGS = os.path.join(RAIZ, 'Docs/Bocetos/pantallas')
FUENTES = os.path.join(RAIZ, 'Arte/fuentes')
TRABAJO = os.path.join(RAIZ, '.tools/psd_trabajo')
SALIDA_PSD = os.path.join(RAIZ, 'Docs/Bocetos/PSD')
SALIDA_PNG = os.path.join(RAIZ, 'Docs/Bocetos/png')
SALIDA_PDF = os.path.join(RAIZ, 'Docs/Bocetos/AutoMundoAR_Pantallas.pdf')
NS = 'http://www.w3.org/2000/svg'
ET.register_namespace('', NS)
ET.register_namespace('xlink', 'http://www.w3.org/1999/xlink')

def render(raiz):
    datos = resvg_py.svg_to_bytes(svg_string=ET.tostring(raiz, encoding='unicode'), font_dirs=[FUENTES], skip_system_fonts=True)
    return Image.open(BytesIO(bytes(datos))).convert('RGBA')

def etiqueta(t):
    return t.split('}')[1]

def sin_acentos(texto):
    return unicodedata.normalize('NFKD', texto).encode('ascii', 'ignore').decode()

def nombre_capa(nodo, indice, formas):
    t = etiqueta(nodo.tag)
    if t == 'g' and nodo.get('id'):
        n = re.sub(r'-\d+$', '', nodo.get('id')).replace('-', ' ').replace('_', ' ')
        return n[:1].upper() + n[1:]
    if t == 'text':
        return 'Texto - ' + ''.join(nodo.itertext()).strip()[:40]
    if indice == 0:
        return 'Fondo'
    formas[0] += 1
    return 'Forma ' + str(formas[0])

paginas = []
for archivo in sorted(f for f in os.listdir(SVGS) if f.endswith('.svg')):
    base = archivo[:-4]
    arbol = ET.parse(os.path.join(SVGS, archivo))
    raiz = arbol.getroot()
    for titulo in raiz.findall('{%s}title' % NS):
        raiz.remove(titulo)
    grupo = next(n for n in raiz if etiqueta(n.tag) == 'g')
    hijos = list(grupo)

    compuesto = render(raiz)
    compuesto.convert('RGB').save(os.path.join(SALIDA_PNG, base + '.png'))
    paginas.append(compuesto.convert('RGB'))
    ruta_compuesto = os.path.join(TRABAJO, base + '_compuesto.png')
    compuesto.save(ruta_compuesto)

    capas = []
    formas = [0]
    for i, hijo in enumerate(hijos):
        if etiqueta(hijo.tag) == 'defs':
            continue
        solo = copy.deepcopy(raiz)
        grupo_solo = next(n for n in solo if etiqueta(n.tag) == 'g')
        for j, otro in enumerate(list(grupo_solo)):
            if j != i and etiqueta(otro.tag) != 'defs':
                grupo_solo.remove(otro)
        imagen = render(solo)
        caja = imagen.getbbox()
        if caja is None:
            continue
        ruta = os.path.join(TRABAJO, '%s_%02d.png' % (base, i))
        imagen.crop(caja).save(ruta)
        capas.append((sin_acentos(nombre_capa(hijo, i, formas)), ruta, caja[0], caja[1]))

    comando = ['magick', '-background', 'none', ruta_compuesto]
    for nombre, ruta, x, y in capas:
        comando += ['(', 'PNG32:' + ruta, '-set', 'label', nombre, '-repage', '%dx%d+%d+%d' % (compuesto.width, compuesto.height, x, y), ')']
    comando += [os.path.join(SALIDA_PSD, base + '.psd')]
    subprocess.run(comando, check=True)
    print(base, len(capas), 'capas')

paginas[0].save(SALIDA_PDF, save_all=True, append_images=paginas[1:], resolution=300)
print('pdf', len(paginas), 'paginas')
