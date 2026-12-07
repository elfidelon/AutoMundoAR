# AutoMundo AR · arte para Unity

Regenerar todo: `.tools/venv/bin/python Arte/generar.py`
Sólo assets: agregar `--solo-assets`. Omitir PDF: `--sin-pdf`.
Sólo los tres íconos nuevos: `.tools/venv/bin/python Arte/generar.py --solo-assets --solo-iconos configuracion creditos usuario`.
Sólo el arte del encargo 7: `.tools/venv/bin/python Arte/generar.py --solo-encargo7`. Genera cuatro ilustraciones mecánicas, sus siluetas y cuatro íconos nuevos, sin reescribir los sprites anteriores. Vista de revisión: `revision-encargo7.png`.
Sólo los seis íconos del encargo 9: `.tools/venv/bin/python Arte/generar.py --solo-encargo9`. Exporta nueva, continuar, salir, musica, efectos y huevo, sin reescribir otros sprites.
Sólo las insignias del encargo 10: `.tools/venv/bin/python Arte/generar.py --solo-assets --solo-insignias copa oro`. Escudos de 512 × 512, transparentes, en color y gris. Vista de revisión: `revision-insignias-encargo10.png`.
Dependencias: Python 3.10+, resvg_py, Pillow, PyMuPDF. Fuentes Barlow incluidas bajo OFL.

- `png/`: 91 sprites con nombres estables; `svg/`: originales editables.
- Autos 1200 × 700, a la derecha; no recortar automáticamente el padding si se alternan con siluetas. Contorno 10 px. Pivote recomendado (0.5, 0.5).
- Importar como Sprite (2D and UI), sRGB, alpha is transparency, mip maps off para UI; Filter Mode Bilinear, Wrap Clamp. Usar compresión None al revisar y luego verificar compresión Android.
- Iconos y UI son blancos para teñir. Las siluetas conservan el mismo registro y alpha que su ilustración. Los fondos oscuros están sólo en previews, nunca en sprites transparentes.
- `png/ui/bordes.json`: Sprite Editor Border en orden left, bottom, right, top. Usar Image Type Sliced en rectángulos y hoja. Círculo, anillo, visor, cortes y degradado: Simple, preservar proporción salvo el degradado.
- `ui_sombra`: borde 56 incluye el margen de blur; usar como Image separada, tint blanco para conservar negro original. `ui_degradado`: blanco, alpha 0→1, teñir nocturno para oscurecer cámara.
- `ui_hoja`: bottom=0; sólo esquinas superiores. Píldora: radio de extremo 64; al estirar conservar su alto mínimo de 128.
- Logo horizontal 1400 × 300. App icon opaco 1024; adaptive foreground 1024 con marca dentro del 66% central, fondo separado marino.
- PPU de UI sugerido 100, consistente entre sprites. Canvas Scaler referencia 1080 × 2400, Match 0.5; safe area aplicada al contenedor de controles. No escalar la fuente por debajo de 32 px de referencia.
- Pantallas y cámara son bocetos estáticos, no targets Vuforia ni sustitutos de modelos 3D. El capítulo Bajo el cofre de la escena es ilustrativo.
