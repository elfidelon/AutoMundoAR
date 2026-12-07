using System.IO;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

// Paneles: bienvenida con nombre, cómo usar y créditos (desde Docs/creditos.json).
public static partial class ConstructorAutoMundo
{
    // ---------- Bienvenida ----------

    private static void ConstruirBienvenida(PantallaBienvenida pantalla, Pantalla menu)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, marino).raycastTarget = true;

        RectTransform banda = Nuevo("Banda", raizPantalla);
        Centro(banda, 0f, -260f, 2800f, 640f);
        banda.localRotation = Quaternion.Euler(0f, 0f, 20f);
        Plano(banda, nocturno);

        RectTransform area = Area(raizPantalla);
        RectTransform logo = Nuevo("Logo", area);
        Arriba(logo, margen, 40f, 520f, AltoDe("logo_blanco", 520f));
        Imagen(logo, "logo_blanco", Color.white);

        BotonAjustes(area, true);

        RectTransform titulo = Nuevo("Titulo", area);
        FranjaArriba(titulo, margen, margen, 230f, 240f);
        Texto(titulo, "TE DAMOS LA\nBIENVENIDA", titular, 120f, Color.white).lineSpacing = -14f;

        RectTransform lema = Nuevo("Lema", area);
        FranjaArriba(lema, margen, margen, 486f, 120f);
        Texto(lema, "La revista de autos que sale de la página.", regular, 44f, hielo, TextAlignmentOptions.TopLeft);

        RectTransform pregunta = Nuevo("Pregunta", area);
        FranjaArriba(pregunta, margen, margen, 640f, 50f);
        Texto(pregunta, "¿CÓMO TE LLAMAS?", fuerte, 36f, ambar);

        TMP_InputField campo = CampoTexto(area, "CampoNombre", "Escribe tu nombre", Color.white);
        FranjaArriba((RectTransform)campo.transform, margen, margen, 700f, 152f);

        RectTransform ayuda = Nuevo("Ayuda", area);
        FranjaArriba(ayuda, margen, margen, 872f, 50f);
        var textoAyuda = Texto(ayuda, "Lo usaremos para saludarte en toda la app.", regular, 34f, hielo);

        RectTransform auto = Nuevo("Auto", area);
        Estirar(auto, -40f, -40f, 250f, 950f);
        Imagen(auto, "auto_deportivo", Color.white);

        Button arrancar = BotonGrande(area, "Arrancar", "Arrancar", "ic_arrancar", Estilo.Claro);
        FranjaAbajo((RectTransform)arrancar.transform, margen, margen, 40f, 176f);

        UnityEventTools.AddPersistentListener(arrancar.onClick, pantalla.Continuar);
        UnityEventTools.AddPersistentListener(campo.onSubmit, pantalla.AlEnviar);
        Asignar(pantalla, "campoNombre", campo);
        Asignar(pantalla, "ayuda", textoAyuda);
        Asignar(pantalla, "menu", menu);
    }

    // ---------- Cómo usar ----------

    private static void ConstruirInstrucciones(PantallaLista pantalla, Pantalla camara)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Cómo usar", false);
        RectTransform contenido = Desplazable(area, pantalla);

        RectTransform titulo = Fila(contenido, "Titulo", 112f);
        Ajustar(Texto(titulo, "CÓMO USAR LA APP", titular, 86f, marino), 56f);
        RectTransform entrada = Fila(contenido, "Entrada", 120f);
        ConNombre(Texto(entrada, "", regular, 40f, gris, TextAlignmentOptions.TopLeft),
            "{nombre}, en cinco pasos estás jugando con tu revista. Todo se hace con botones.");

        string[] titulos = { "Escanea la revista", "Explora con botones", "Gana puntos y logros", "Haz el examen", "Ajusta el sonido" };
        string[] textos =
        {
            "Toca Escanear revista y apunta a una página con el sello AR: plana, con buena luz y a 20 o 40 cm.",
            "Rotar, Zoom, Color y Sonido. El botón grande hace la acción de cada modelo y la (i) abre su ficha.",
            "+" + Revista.PuntosTarget + " por página nueva y +" + Revista.PuntosInteraccion + " por interacción nueva. Desbloquea los " + Logros.Todos.Length + " logros.",
            Revista.Preguntas.Length + " preguntas sobre la revista. Con " + Revista.MinimoAprobar + "/" + Revista.Preguntas.Length + " apruebas y ganas el logro Piloto.",
            "El engrane de arriba abre la Configuración: volumen de la música y de los efectos.",
        };
        for (int i = 0; i < titulos.Length; i++)
        {
            RectTransform paso = Fila(contenido, "Paso" + (i + 1), 250f);
            RectTransform circulo = Nuevo("Numero", paso);
            Arriba(circulo, 0f, 20f, 104f, 104f);
            Imagen(circulo, "ui_circulo", ambar);
            RectTransform numero = Nuevo("Etiqueta", circulo);
            Estirar(numero);
            Texto(numero, (i + 1).ToString(), titular, 64f, nocturno, TextAlignmentOptions.Center);

            RectTransform nombre = Nuevo("Titulo", paso);
            FranjaArriba(nombre, 140f, 0f, 20f, 60f);
            Texto(nombre, titulos[i], fuerte, 46f, marino);
            RectTransform texto = Nuevo("Texto", paso);
            FranjaArriba(texto, 140f, 0f, 88f, 150f);
            Texto(texto, textos[i], regular, 36f, tinta, TextAlignmentOptions.TopLeft);
            RectTransform regla = Nuevo("Regla", paso);
            FranjaAbajo(regla, 140f, 0f, 0f, 2f);
            Plano(regla, linea);
        }

        Fila(contenido, "Separacion", 32f);
        RectTransform nota = Fila(contenido, "SinRevista", 210f);
        Imagen(nota, "ui_r40", hielo);
        RectTransform tituloNota = Nuevo("Titulo", nota);
        FranjaArriba(tituloNota, 40f, 40f, 32f, 56f);
        Texto(tituloNota, "¿Sin revista a la mano?", fuerte, 42f, marino);
        RectTransform textoNota = Nuevo("Texto", nota);
        FranjaArriba(textoNota, 40f, 40f, 96f, 96f);
        Texto(textoNota, "En la cámara toca Simular página para ver los modelos.", regular, 36f, tinta, TextAlignmentOptions.TopLeft);

        // Los easter eggs: solo se dice que existen; las pistas están en la revista y en Logros.
        Fila(contenido, "Separacion", 32f);
        RectTransform secretos = Fila(contenido, "Secretos", 210f);
        Imagen(secretos, "ui_r40", nocturno);
        RectTransform tituloSecretos = Nuevo("Titulo", secretos);
        FranjaArriba(tituloSecretos, 40f, 40f, 32f, 56f);
        Texto(tituloSecretos, Logros.TotalSecretos + " secretos escondidos", fuerte, 42f, ambar);
        RectTransform textoSecretos = Nuevo("Texto", secretos);
        FranjaArriba(textoSecretos, 40f, 40f, 96f, 96f);
        Texto(textoSecretos, "La revista esconde " + Logros.TotalSecretos + " easter eggs. Busca las pistas en sus páginas y en Logros.",
            regular, 36f, Color.white, TextAlignmentOptions.TopLeft);

        Fila(contenido, "Separacion", 32f);
        RectTransform filaBoton = Fila(contenido, "Escanear", 176f);
        Button escanear = BotonGrande(filaBoton, "Boton", "Escanear revista", "ic_escanear", Estilo.Principal);
        Estirar((RectTransform)escanear.transform);
        Ir(escanear, camara);
    }

    // ---------- Créditos ----------

    private static void ConstruirCreditos(PantallaLista pantalla)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Créditos", false);
        RectTransform contenido = Desplazable(area, pantalla);

        RectTransform titulo = Fila(contenido, "Titulo", 112f);
        Ajustar(Texto(titulo, "HECHO EN LA SALLE BAJÍO", titular, 78f, marino), 52f);

        RectTransform tarjeta = Fila(contenido, "Tarjeta", 340f);
        Imagen(tarjeta, "ui_r40", marino);
        RectTransform logo = Nuevo("Logo", tarjeta);
        Arriba(logo, 40f, 44f, 480f, AltoDe("logo_blanco", 480f));
        Imagen(logo, "logo_blanco", Color.white);
        RectTransform cortes = Nuevo("Cortes", tarjeta);
        ArribaDerecha(cortes, 40f, 52f, 150f, 80f);
        Imagen(cortes, "ui_cortes", ambar);
        RectTransform proyecto = Nuevo("Proyecto", tarjeta);
        FranjaArriba(proyecto, 40f, 40f, 180f, 56f);
        Texto(proyecto, "Proyecto final de Realidad Aumentada", fuerte, 40f, Color.white);
        RectTransform escuela = Nuevo("Escuela", tarjeta);
        FranjaArriba(escuela, 40f, 40f, 240f, 52f);
        Texto(escuela, "Universidad La Salle Bajío  ·  2026", regular, 36f, hielo);

        JObject datos = LeerCreditos();
        Fila(contenido, "Separacion", 24f);
        Encabezado(contenido, "EQUIPO Y RESPONSABILIDADES");
        int n = 0;
        foreach (JToken integrante in datos["equipo"])
        {
            n++;
            RectTransform fila = Fila(contenido, "Integrante" + n, 220f);
            RectTransform circulo = Nuevo("Iniciales", fila);
            Colocar(circulo, new Vector2(0f, 1f), new Vector2(0f, -28f), Vector2.one * 112f);
            Imagen(circulo, "ui_circulo", ambar);
            RectTransform letras = Nuevo("Etiqueta", circulo);
            Estirar(letras);
            Texto(letras, (string)integrante["iniciales"], titular, 52f, nocturno, TextAlignmentOptions.Center);

            RectTransform nombre = Nuevo("Nombre", fila);
            FranjaArriba(nombre, 148f, 0f, 24f, 66f);
            Texto(nombre, (string)integrante["nombre"], titular, 58f, marino);
            RectTransform rol = Nuevo("Rol", fila);
            FranjaArriba(rol, 148f, 0f, 94f, 110f);
            Texto(rol, (string)integrante["responsabilidad"], regular, 34f, gris, TextAlignmentOptions.TopLeft);
            RectTransform regla = Nuevo("Regla", fila);
            FranjaAbajo(regla, 148f, 0f, 0f, 2f);
            Plano(regla, linea);
        }

        Fila(contenido, "Separacion", 24f);
        Encabezado(contenido, "MODELOS 3D");
        foreach (JToken modelo in datos["modelos"])
        {
            Parrafo(contenido, (string)modelo["pagina"] + "  ·  " + (string)modelo["modelo"] +
                "\n<size=32><color=#5B6B88>" + (string)modelo["autor"] + "  ·  " + (string)modelo["fuente"] + "  ·  " + (string)modelo["licencia"] + "</color></size>",
                fuerte, 38f, marino);
        }

        string[] secciones = { "musica", "efectos", "imagenes", "tipografias", "recursos" };
        string[] encabezados = { "MÚSICA", "EFECTOS DE SONIDO", "IMÁGENES", "TIPOGRAFÍAS", "RECURSOS EXTERNOS" };
        for (int i = 0; i < secciones.Length; i++)
        {
            Fila(contenido, "Separacion", 24f);
            Encabezado(contenido, encabezados[i]);
            foreach (JToken renglon in datos[secciones[i]])
            {
                Parrafo(contenido, (string)renglon, regular, 36f, tinta);
            }
        }

        Fila(contenido, "Separacion", 40f);
        RectTransform gracias = Fila(contenido, "Gracias", 100f);
        Ajustar(ConNombre(Texto(gracias, "", titular, 60f, azul, TextAlignmentOptions.Center), "¡GRACIAS POR LEER, {NOMBRE}!"), 40f);
    }

    // Docs/creditos.json: la misma fuente que usa la revista impresa.
    private static JObject LeerCreditos()
    {
        string ruta = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Docs", "creditos.json");
        return JObject.Parse(File.ReadAllText(ruta));
    }

    // Texto de alto variable dentro de una lista: el alto lo da el propio texto.
    private static void Parrafo(Transform contenido, string texto, TMP_FontAsset fuente, float tamano, Color color)
    {
        RectTransform rect = Nuevo("Parrafo", contenido);
        var elemento = Texto(rect, texto, fuente, tamano, color, TextAlignmentOptions.TopLeft);
        elemento.richText = true;
        elemento.margin = new Vector4(0f, 6f, 0f, 18f);
    }

    // ---------- Piezas ----------

    private static void Encabezado(Transform contenido, string texto)
    {
        RectTransform fila = Fila(contenido, "Encabezado", 72f);
        Texto(fila, texto, fuerte, 34f, gris);
    }

    // Lista con desplazamiento vertical bajo la barra superior.
    private static RectTransform Desplazable(RectTransform area, PantallaLista pantalla)
    {
        RectTransform desplazable = Nuevo("Desplazable", area);
        Estirar(desplazable, 0f, 0f, 0f, 128f);
        RectTransform vista = Nuevo("Viewport", desplazable);
        Estirar(vista);
        Plano(vista, Color.clear).raycastTarget = true;
        vista.gameObject.AddComponent<RectMask2D>();
        RectTransform contenido = Nuevo("Contenido", vista);
        contenido.anchorMin = new Vector2(0f, 1f);
        contenido.anchorMax = new Vector2(1f, 1f);
        contenido.pivot = new Vector2(0.5f, 1f);
        contenido.offsetMin = Vector2.zero;
        contenido.offsetMax = Vector2.zero;
        var columna = contenido.gameObject.AddComponent<VerticalLayoutGroup>();
        columna.padding = new RectOffset((int)margen, (int)margen, 8, 56);
        columna.childControlWidth = true;
        columna.childControlHeight = true;
        columna.childForceExpandWidth = true;
        columna.childForceExpandHeight = false;
        var ajuste = contenido.gameObject.AddComponent<ContentSizeFitter>();
        ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var scroll = desplazable.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = vista;
        scroll.content = contenido;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        Asignar(pantalla, "desplazable", scroll);
        return contenido;
    }

    // Botón de media anchura del menú: ícono a la izquierda y nombre de la sección.
    private static Button BotonMosaico(Transform padre, string nombre, string etiqueta, string icono)
    {
        RectTransform rect = Nuevo(nombre, padre);
        Button boton = Boton(rect, Imagen(rect, "ui_r40", hielo));
        RectTransform contorno = Nuevo("Contorno", rect);
        Estirar(contorno);
        Imagen(contorno, "ui_r40_contorno", azul);
        Icono(rect, icono, marino, 32f, 60f);
        RectTransform texto = Nuevo("Etiqueta", rect);
        Estirar(texto, 112f, 20f);
        Ajustar(Texto(texto, etiqueta, fuerte, 42f, marino), 32f);
        return boton;
    }

    // Media pantalla de ancho, medida desde abajo: izquierda o derecha.
    private static void Mitad(RectTransform rect, bool derecha, float y, float alto)
    {
        rect.anchorMin = new Vector2(derecha ? 0.5f : 0f, 0f);
        rect.anchorMax = new Vector2(derecha ? 1f : 0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(derecha ? 16f : margen, y);
        rect.offsetMax = new Vector2(derecha ? -margen : -16f, y + alto);
    }

    // Campo de texto para el nombre, con el ícono de usuario a la izquierda.
    private static TMP_InputField CampoTexto(Transform padre, string nombre, string indicacion, Color fondo)
    {
        GameObject objeto = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        objeto.name = nombre;
        objeto.transform.SetParent(padre, false);
        var imagen = objeto.GetComponent<Image>();
        imagen.sprite = sprites["ui_r40"];
        imagen.type = Image.Type.Sliced;
        imagen.color = fondo;

        var campo = objeto.GetComponent<TMP_InputField>();
        campo.transition = Selectable.Transition.None;
        var navegacion = campo.navigation;
        navegacion.mode = Navigation.Mode.None;
        campo.navigation = navegacion;
        campo.characterLimit = Usuario.LargoMaximo;
        campo.contentType = TMP_InputField.ContentType.Name;
        campo.lineType = TMP_InputField.LineType.SingleLine;
        campo.richText = false;
        campo.fontAsset = fuerte;
        campo.pointSize = 50f;
        campo.customCaretColor = true;
        campo.caretColor = azul;
        campo.caretWidth = 4;
        campo.selectionColor = Alfa(azulClaro, 0.35f);
        // En iPhone el teclado escribe directo en el campo, sin la barra de texto extra encima.
        campo.shouldHideMobileInput = true;
        Estirar((RectTransform)campo.textViewport, 128f, 40f);

        var texto = (TextMeshProUGUI)campo.textComponent;
        texto.color = marino;
        texto.alignment = TextAlignmentOptions.Left;
        var marca = (TextMeshProUGUI)campo.placeholder;
        marca.text = indicacion;
        marca.font = regular;
        marca.fontStyle = FontStyles.Normal;
        marca.color = gris;
        marca.alignment = TextAlignmentOptions.Left;

        Icono(objeto.transform, Clave("ic_usuario", "ic_estrella"), marino, 40f, 64f);
        return campo;
    }

    // Texto que se encoge para caber en una línea (nombres largos).
    private static TextMeshProUGUI Ajustar(TextMeshProUGUI texto, float minimo)
    {
        texto.enableAutoSizing = true;
        texto.fontSizeMax = texto.fontSize;
        texto.fontSizeMin = minimo;
        texto.textWrappingMode = TextWrappingModes.NoWrap;
        return texto;
    }

    // En la plantilla, {nombre} y {NOMBRE} se cambian por el nombre del lector al mostrarse.
    private static TextMeshProUGUI ConNombre(TextMeshProUGUI texto, string plantilla)
    {
        var componente = texto.gameObject.AddComponent<TextoConNombre>();
        var serializado = new SerializedObject(componente);
        serializado.FindProperty("plantilla").stringValue = plantilla;
        serializado.ApplyModifiedPropertiesWithoutUndo();
        texto.text = plantilla.Replace("{nombre}", "Piloto").Replace("{NOMBRE}", "PILOTO");
        return texto;
    }

    // Usa el sprite preferido si ya existe; si no, el alterno.
    private static string Clave(string preferida, string alterna)
    {
        return sprites.ContainsKey(preferida) ? preferida : alterna;
    }
}
