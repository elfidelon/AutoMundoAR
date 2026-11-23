# AutoMundo AR · Brief de diseño (fuente de verdad)

Revista de autos en realidad aumentada. Proyecto final de Realidad Aumentada, Universidad La Salle Bajío.
Equipo: Fidel Reynoso, Pablo Luna, Carlos Reynoso. Documento base: `Docs/proyecto.pdf`.
Entrega actual: "Primer avance": (1) boceto digital de las interfaces, (2) UI implementada en Unity y adaptada al celular Android del APK.

## Dispositivo objetivo
Android, vertical (portrait) fija. Lienzo de diseño 1080 x 2400 (20:9). Debe aguantar de 16:9 (1080x1920) a 21:9 (1080x2520) y recortes de cámara (safe area superior ~96 px, inferior ~48 px).
Uso a una mano: acciones principales en el tercio inferior.

## Identidad
Tono: revista de autos con pulso de carreras, no app corporativa. Azul y blanco como pide el documento, con ámbar solo para puntos y recompensas.

Colores
- marino      #0B2A5E  fondos fuertes, títulos
- nocturno    #071B3F  fondo más profundo
- azul        #1F4E9C  acción principal
- azul claro  #3B6DB8  secundarios sobre marino
- hielo       #E8EEF8  fondos de tarjeta y botones secundarios
- blanco      #FFFFFF
- ámbar       #F5C211  puntos, insignias, recompensas (texto marino encima, nunca blanco)
- rojo        #D8352A  auto deportivo, error
- verde       #1FA971  acierto, progreso
- tinta       #10203F  texto
- gris        #5B6B88  texto secundario

Tipografía (en `Arte/fuentes/`, licencia OFL)
- Títulos: Barlow Condensed Bold Italic, en mayúsculas cuando es rótulo
- Texto: Barlow Regular / Medium / SemiBold
- Tamaños sobre lienzo 1080: display 132, título de pantalla 64, título de tarjeta 52, botón 46, cuerpo 40, etiqueta 34. Nada menor a 32.

Motivo de marca: tres cortes diagonales paralelos (inclinación 20 grados, como cursiva) en ámbar. Sale en el logo, el splash y las barras de progreso.

Medidas
- Margen lateral 56. Rejilla de 8.
- Radios: tarjeta 40, botón 40, pastilla total.
- Botón principal alto 176. Secundario alto 152. Botón redondo 148. Mínimo táctil 132.
- Barra superior: alto 136 bajo la safe area. Botón regresar redondo de 104 a la izquierda, título centrado, pastilla de puntos ámbar de 84 de alto a la derecha.

## Pantallas (mapa del PDF, sección 4)
Inicio/Logo → Menú principal → { Escanear AR → Modelo + interacción → Ficha de info | Galería 3D → Visor del modelo | Examen AR → Preguntas con AR → Resultado/Insignia | Logros: insignias y puntos }.
Siempre hay botón regresar (y el botón atrás de Android). Los puntos siempre se ven arriba a la derecha.

01 Inicio / Logo. Fondo marino a sangre. Logo grande centrado con los cortes ámbar. Lema: "La revista que sale de la página". Barra de carga fina. Abajo: "Universidad La Salle Bajío". Avanza sola a los 2 s.

02 Menú principal. Arriba héroe marino con logo chico a la izquierda, pastilla de puntos a la derecha y el auto deportivo grande. Debajo del auto: "Autos descubiertos 3/5" con barra. Abajo, en la zona del pulgar, 4 botones grandes: Escanear revista (principal, azul lleno, con ícono), Galería 3D, Examen AR, Logros (hielo con contorno azul, con ícono y flecha).

03 Cámara AR, buscando. Vista de cámara a pantalla completa. Barra superior sobre degradado oscuro. Visor de 4 esquinas al centro. Pastilla: "Apunta a una página de la revista". Abajo 5 puntos con las páginas ya encontradas.

04 Cámara AR, modelo detectado. Modelo sobre la página. Pastilla con "Auto deportivo · 450 hp" y botón (i). Encima de la fila de botones, un botón ancho contextual según el modelo: "Abrir puertas", "Tocar claxon", "Arrancar", "Ver batería", "Desarmar", "Girar llanta". Fila de 4 botones redondos con etiqueta: Rotar (R), Zoom (Z), Color (C), Sonido (S). Color abre una tira de 5 muestras. Aviso flotante al ganar puntos: "+20 pts · Auto deportivo descubierto".

05 Ficha de info. Hoja inferior sobre la cámara: nombre, 3 datos grandes y un párrafo corto.

06 Galería 3D. Barra superior + contador 3/5. Rejilla de 2 columnas con 6 tarjetas. Descubierto: ilustración a color y nombre. Bloqueado: silueta, candado y "Escanea Clásicos". La llanta es la tarjeta extra: "Consigue Coleccionista".

07 Visor del modelo. Escenario marino, modelo 3D al centro, "Arrastra para girar · pellizca para zoom". Abajo nombre, y botones Rotar, Zoom, Color, Sonido.

08 Examen AR. "Pregunta 3 de 8", barra de progreso, ventana AR arriba, rótulo del tipo de pregunta, pregunta grande y 3 opciones A/B/C en la zona del pulgar. Estados: normal, correcta (verde), incorrecta (rojo).

09 Resultado / Insignia. Calificación enorme "7/8". Con 7 o más: insignia Piloto, "+50 pts", botones "Ver logros" y "Volver al menú". Con menos: "Te faltó poco, necesitas 7/8", botón "Repetir examen".

10 Logros. Tarjeta de puntos totales, barra de autos descubiertos, 3 insignias con estado y cómo se ganan, y lista de cómo ganar puntos.

## Contenido
Modelos
| id | nombre | página | dato corto | datos | acción | texto |
|---|---|---|---|---|---|---|
| deportivo | Auto deportivo | Portada | 450 hp | 450 hp · 3.8 s 0-100 · 310 km/h | Abrir puertas | Motor potente y carrocería baja para pegarse al piso. |
| clasico | Auto clásico | Clásicos | Años 60 | 180 hp · 9.5 s 0-100 · 190 km/h | Tocar claxon | Cromo, faros redondos y líneas largas: así eran las calles en los años 60. |
| f1 | Fórmula 1 | Carreras | 1000 hp | 1000 hp · 2.6 s 0-100 · 350 km/h | Arrancar | Alerones y piso lo empujan contra la pista: a más velocidad, más agarre. |
| electrico | Auto eléctrico | El futuro | 500 km | 300 hp · 5.0 s 0-100 · 500 km | Ver batería | No usa gasolina: una batería en el piso alimenta sus motores. |
| v8 | Motor V8 | Bajo el cofre | 8 cilindros | 8 cilindros · 5.0 L · 450 hp | Desarmar | Ocho cilindros en V empujan el cigüeñal. Desármalo y toca cada pieza. |
| llanta | Llanta con rin | Extra | 18 pulgadas | 18 pulgadas · 225 mm · perfil 45 | Girar llanta | El único punto de contacto del auto con el piso. |

Insignias: Coleccionista (escanea los 5 targets), Mecánico (desarma el motor), Piloto (aprueba el examen con 7/8).
Puntos: +20 por target nuevo, +10 por interacción nueva, +50 por aprobar.
