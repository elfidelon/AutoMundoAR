# Bocetos digitales

Fuente de verdad: `../BRIEF_DISENO.md`. Documento consultado: `../proyecto.pdf`.
Generador único: `../../Arte/generar.py`. Arte manual en SVG, trazado por código.

13 pantallas en `pantallas/` y exportaciones idénticas en `png/`. Lienzo 1080 × 2400. Texto vivo Barlow / Barlow Condensed, grupos en español. Instalar fuentes de `Arte/fuentes` antes de abrir en Illustrator; Figma dispone de la familia.

`flujo-navegacion.svg`, `sistema-visual.svg`, `adaptacion.svg` son vectores autocontenidos. `lamina.html` imprime Carta horizontal con una sección por página. El generador exporta también `AutoMundoAR_Bocetos.pdf` directamente con PyMuPDF: 17 páginas Carta horizontal, una pantalla ampliada por página, fuentes Barlow incrustadas en portada y notas, pantallas a 320 ppp. El resultado se registra en `chrome-exportacion.log` (nombre conservado).

Cámara: barra superior nocturno al 94%; panel inferior 03 de 560 px y 04/04b de 590 px, nocturno al 94%. Pastilla del modelo 24 px arriba del panel; muestras 16 px arriba de la pastilla. «Simular página» es solo de demostración para el avance y permite recorrer el flujo sin imprimir.

Las bandas rojas sólo aparecen en adaptación para señalar safe area. Alturas base 1920/2400/2520: barra anclada arriba, controles al fondo, escena centrada sin deformar. En el dispositivo se usan los insets reales de Screen.safeArea.

La cámara, los modelos y las recompensas se representan estáticamente para revisar diseño. La AR real, giros, sonidos y lógica del examen son responsabilidad de la implementación Unity.

El menú `pantallas/02-menu.svg` y `png/02-menu.png` corresponde a la entrega final: saludo por nombre, progreso 3/10, Iniciar nueva experiencia, Continuar y mosaico de Logros, Configuración, Créditos y Salir.
