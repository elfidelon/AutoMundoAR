# AutoMundo AR · Diez experiencias AR

Revista completa: 16 páginas Carta horizontal, diez temas con contenido editorial,
glosario, créditos y contraportada. Los diez temas tienen AR activa, cada uno con
su modelo 3D y su acción. Cifras didácticas del proyecto.
Regenerar: `.tools/venv/bin/python Arte/revista.py`.
Actualizar páginas sin tocar targets: `.tools/venv/bin/python Arte/revista.py --solo-revista`.
La generación conserva los JPG y SVG de los diez marcadores usados en Unity.

Imprimir al 100 %, tamaño real, sin ajustar: Carta horizontal 27.94 × 21.59 cm.
Las imágenes de marcador miden 18 × 12 cm. Ancho en Vuforia: 0.18 m.
PDF y PNG a 300 ppp; SVG editables. Márgenes de al menos 1.2 cm.

| Imagen | Página | Ancho | Estado |
|---|---:|---:|---|
| deportivo.jpg | 4 | 0.18 m | Conectado en Unity |
| clasico.jpg | 5 | 0.18 m | Conectado en Unity |
| f1.jpg | 6 | 0.18 m | Conectado en Unity |
| electrico.jpg | 7 | 0.18 m | Conectado en Unity |
| v8.jpg | 8 | 0.18 m | Conectado en Unity |
| llantas.jpg | 9 | 0.18 m | Conectado en Unity |
| frenos.jpg | 10 | 0.18 m | Conectado en Unity |
| suspension.jpg | 11 | 0.18 m | Conectado en Unity |
| transmision.jpg | 12 | 0.18 m | Conectado en Unity |
| turbo.jpg | 13 | 0.18 m | Conectado en Unity |

Los diez marcadores corresponden a las páginas 4 a 13. Llantas es el marcador de
la página 9. Coleccionista: «Escanea las 10 páginas». Curioso: «Lee la ficha de los
10 modelos».

Acciones de las páginas 9 a 13: Girar llanta, Ver el frenado, Comprimir resorte,
Cambiar marcha y Seguir el aire, respectivamente.

Comprobar identidad de los diez JPG contra Unity desde la raíz:
`for id in deportivo clasico f1 electrico v8 llantas frenos suspension transmision turbo; do cmp "Docs/Revista/targets/$id.jpg" "Assets/AutoMundo/ImageTargets/$id.jpg" || exit 1; done`.

La guía usa bocetos de UI: no son capturas de una build móvil. El reconocimiento
físico debe probarse con cámara y hojas impresas; ORB no equivale al rating de
Vuforia. La configuración actual usa Image Targets desde texturas en tiempo de
ejecución, sin base .dat/.xml. No hace falta inventar un rating de Target Manager.
