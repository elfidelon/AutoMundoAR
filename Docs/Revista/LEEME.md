# AutoMundo AR · Diez temas y tres secretos

Revista completa: 18 páginas Carta horizontal, diez temas con contenido editorial,
evaluación, logros y progreso, glosario, créditos y contraportada. Los diez temas tienen AR activa, cada uno con
su modelo 3D y su acción. La app es para iPhone. Cifras didácticas del proyecto.
Regenerar: `.tools/venv/bin/python Arte/revista.py`.
Actualizar páginas sin tocar targets: `.tools/venv/bin/python Arte/revista.py --solo-revista`.
La generación conserva sin reescribir los JPG y SVG de los diez marcadores originales.
Regenera únicamente el nuevo target secreto; su JPG mide 1200 × 800 px, RGB,
JPEG calidad 92 sin submuestreo. Los JPG antiguos mantienen sus 1800 × 1200 px.
Los créditos se leen de `Docs/creditos.json` en cada ejecución.

Orden: 1 Portada · 2 Guía de uso · 3 Introducción + índice · 4–13 Secciones AR ·
14 Evaluación · 15 Logros y progreso · 16 Glosario · 17 Créditos · 18 Contraportada.

Imprimir al 100 %, tamaño real, sin ajustar: Carta horizontal 27.94 × 21.59 cm.
Las imágenes de marcador miden 18 × 12 cm. Ancho en Vuforia: 0.18 m.
PDF y PNG a 300 ppp; SVG editables. Márgenes de al menos 1.2 cm.
La contraportada lleva el target secreto completo a 18 × 12 cm, sin sello AR.
`targets/hoja_targets.pdf` reúne once hojas; la última es «Target secreto · contraportada».

| Imagen | Página | Ancho | Estado |
|---|---:|---:|---|
| deportivo.jpg | 4 | 0.18 m | Tema AR |
| clasico.jpg | 5 | 0.18 m | Tema AR |
| f1.jpg | 6 | 0.18 m | Tema AR |
| electrico.jpg | 7 | 0.18 m | Tema AR |
| v8.jpg | 8 | 0.18 m | Tema AR |
| llantas.jpg | 9 | 0.18 m | Tema AR |
| frenos.jpg | 10 | 0.18 m | Tema AR |
| suspension.jpg | 11 | 0.18 m | Tema AR |
| transmision.jpg | 12 | 0.18 m | Tema AR |
| turbo.jpg | 13 | 0.18 m | Tema AR |
| secreto.jpg | 18 | 0.18 m | Secreto · modelo copa |

Los diez marcadores corresponden a las páginas 4 a 13. Llantas es el marcador de
la página 9. Coleccionista: «Escanea las 10 páginas». Curioso: «Lee la ficha de los
10 modelos».

Hay ocho logros: Primera vuelta, Coleccionista, Curioso, Mecánico, Piloto y tres
secretos. Los secretos no aumentan el requisito de diez páginas o diez fichas.
La bitácora muestra sus insignias grises y las pistas exactas de la app:

| Secreto | Pista | Activación |
|---|---|---|
| Claxon secreto | Hay un secreto escondido en los clásicos. | 5 toques seguidos a «Tocar claxon», pág. 5; el auto despega. |
| Copa escondida | La última página también se mira de cerca. | Escanear la contraportada, pág. 18; aparece Copa AutoMundo y «Levantar la copa». |
| Pintura de oro | Una vuelta sin errores brilla en dorado. | 15 de 15 en el examen; desbloquea el sexto color dorado en todos los modelos. |

La guía anuncia tres easter eggs; Evaluación esconde la pista dorada junto a
«¡Vuelta perfecta!» y el glosario explica el término. Los once créditos de modelos
proceden de `Docs/creditos.json`, incluida la Copa AutoMundo.

Acciones de las páginas 9 a 13: Girar llanta, Ver el frenado, Comprimir resorte,
Cambiar marcha y Seguir el aire, respectivamente.

Comprobar identidad de los once JPG contra Unity desde la raíz:
`for id in deportivo clasico f1 electrico v8 llantas frenos suspension transmision turbo secreto; do cmp "Docs/Revista/targets/$id.jpg" "Assets/AutoMundo/ImageTargets/$id.jpg" || exit 1; done`.

Revisar el marcador: `.tools/venv/bin/python Arte/revisar_targets.py`.
Resultados: `targets/revision/REPORTE.md` y `conteos.json`, con láminas en gris y ORB.


La guía usa bocetos de UI: no son capturas de una build móvil. El reconocimiento
físico debe probarse con cámara y hojas impresas; ORB no equivale al rating de
Vuforia. La configuración actual usa Image Targets desde texturas en tiempo de
ejecución, sin base .dat/.xml. No hace falta inventar un rating de Target Manager.
