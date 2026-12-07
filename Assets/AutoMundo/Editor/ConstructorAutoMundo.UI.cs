using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using Image = UnityEngine.UI.Image;

// Las pantallas de la app, con las medidas de los bocetos (Docs/Bocetos).
// El lienzo mide 1080 de ancho y entre 1920 y 2520 de alto: lo fijo se ancla arriba o abajo
// y la zona central de cada pantalla es la que crece.
public static partial class ConstructorAutoMundo
{
    private const float bloqueMenu = 884f;
    private const float panelModelo = 590f;
    private const float panelBusqueda = 560f;
    private const float fueraDePantalla = 600f;

    // ---------- 01 Inicio ----------

    private static void ConstruirInicio(PantallaInicio pantalla, Pantalla bienvenida, Pantalla menu)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, marino).raycastTarget = true;

        RectTransform banda = Nuevo("Banda", raizPantalla);
        Centro(banda, 0f, -60f, 2800f, 640f);
        banda.localRotation = Quaternion.Euler(0f, 0f, 20f);
        Plano(banda, nocturno);

        RectTransform area = Area(raizPantalla);
        RectTransform cortes = Nuevo("Cortes", area);
        ArribaDerecha(cortes, 0f, 170f, 400f, 214f);
        Imagen(cortes, "ui_cortes", ambar);

        RectTransform logo = Nuevo("Logo", area);
        Centro(logo, 0f, 300f, 940f, AltoDe("logo_blanco", 940f));
        Imagen(logo, "logo_blanco", Color.white);

        RectTransform lema = Nuevo("Lema", area);
        Centro(lema, 0f, 80f, 920f, 160f);
        Texto(lema, "La revista que sale\nde la página.", media, 56f, Color.white);

        RectTransform auto = Nuevo("Auto", area);
        FranjaAbajo(auto, -50f, -50f, 300f, 688f);
        Imagen(auto, "auto_deportivo", Color.white);

        RectTransform carga = Nuevo("Carga", area);
        FranjaAbajo(carga, 80f, 80f, 230f, 12f);
        Barra barra = CrearBarra(carga, ambar, azulClaro);

        RectTransform aviso = Nuevo("Aviso", area);
        FranjaAbajo(aviso, 80f, 80f, 160f, 50f);
        Texto(aviso, "Preparando tu próxima vuelta…", regular, 34f, hielo);

        RectTransform pie = Nuevo("Universidad", area);
        FranjaAbajo(pie, 80f, 80f, 64f, 50f);
        Texto(pie, "Universidad La Salle Bajío", media, 34f, Color.white, TextAlignmentOptions.Center);

        Asignar(pantalla, "carga", barra);
        Asignar(pantalla, "bienvenida", bienvenida);
        Asignar(pantalla, "menu", menu);
    }

    // ---------- 02 Menú principal (escena Menu) ----------

    private static void ConstruirMenuPrincipal(PantallaMenu pantalla, Pantalla bienvenida, Pantalla logros, Pantalla creditos)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform area = EncabezadoMenu(raizPantalla, false, "¡HOLA, {NOMBRE}!", "Te damos la bienvenida a AutoMundo AR.",
            out TMP_Text textoContador, out Barra barra, out TMP_Text textoResumen);

        RectTransform pregunta = Nuevo("Encabezado", area);
        FranjaAbajo(pregunta, margen, margen, 792f, 64f);
        Texto(pregunta, "MENÚ PRINCIPAL", titular, 56f, marino);

        Button nueva = BotonGrande(area, "BotonNuevaExperiencia", "Iniciar nueva experiencia", Clave("ic_nueva", "ic_reiniciar"), Estilo.Principal);
        FranjaAbajo((RectTransform)nueva.transform, margen, margen, 592f, 176f);
        UnityEventTools.AddPersistentListener(nueva.onClick, pantalla.NuevaExperiencia);

        Button continuar = BotonGrande(area, "BotonContinuar", "Continuar", Clave("ic_continuar", "ic_flecha"), Estilo.Contorno);
        FranjaAbajo((RectTransform)continuar.transform, margen, margen, 408f, 160f);
        var grupoContinuar = continuar.gameObject.AddComponent<CanvasGroup>();
        UnityEventTools.AddPersistentListener(continuar.onClick, pantalla.Continuar);

        Button botonLogros = BotonMosaico(area, "BotonLogros", "Logros", "ic_logros");
        Mitad((RectTransform)botonLogros.transform, false, 224f, 152f);
        Ir(botonLogros, logros);
        Button botonAjustes = BotonMosaico(area, "BotonConfiguracion", "Configuración", Clave("ic_configuracion", "ic_reiniciar"));
        Mitad((RectTransform)botonAjustes.transform, true, 224f, 152f);
        UnityEventTools.AddPersistentListener(botonAjustes.onClick, pantalla.Configuracion);
        Button botonCreditos = BotonMosaico(area, "BotonCreditos", "Créditos", Clave("ic_creditos", "ic_estrella"));
        Mitad((RectTransform)botonCreditos.transform, false, 40f, 152f);
        Ir(botonCreditos, creditos);
        Button botonSalir = BotonMosaico(area, "BotonSalir", "Salir", Clave("ic_salir", "ic_cerrar"));
        Mitad((RectTransform)botonSalir.transform, true, 40f, 152f);
        UnityEventTools.AddPersistentListener(botonSalir.onClick, pantalla.Salir);

        Asignar(pantalla, "contador", textoContador);
        Asignar(pantalla, "barra", barra);
        Asignar(pantalla, "resumen", textoResumen);
        Asignar(pantalla, "botonContinuar", grupoContinuar);
        Asignar(pantalla, "etiquetaContinuar", continuar.transform.Find("Etiqueta").GetComponent<TMP_Text>());
        Asignar(pantalla, "bienvenida", bienvenida);
    }

    // ---------- Portada de la revista en la app (escena Revista) ----------

    private static void ConstruirPortadaRevista(PantallaRevista pantalla, Pantalla camara, Pantalla galeria, Pantalla instrucciones)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform area = EncabezadoMenu(raizPantalla, true, "¡A LA PISTA, {NOMBRE}!", "Tu revista en realidad aumentada.",
            out TMP_Text textoContador, out Barra barra, out TMP_Text textoExamen);

        RectTransform pregunta = Nuevo("Encabezado", area);
        FranjaAbajo(pregunta, margen, margen, 792f, 64f);
        Texto(pregunta, "¿QUÉ VAMOS A DESCUBRIR?", titular, 56f, marino);

        Button escanear = BotonGrande(area, "BotonEscanear", "Escanear revista", "ic_escanear", Estilo.Principal);
        FranjaAbajo((RectTransform)escanear.transform, margen, margen, 592f, 176f);
        Ir(escanear, camara);

        Button botonGaleria = BotonMosaico(area, "BotonGaleria", "Galería 3D", "ic_galeria");
        Mitad((RectTransform)botonGaleria.transform, false, 408f, 152f);
        Ir(botonGaleria, galeria);
        Button botonExamen = BotonMosaico(area, "BotonExamen", "Examen", "ic_examen");
        Mitad((RectTransform)botonExamen.transform, true, 408f, 152f);
        IrA(botonExamen, Escenas.Examen);
        Button botonComoUsar = BotonMosaico(area, "BotonComoUsar", "Cómo usar", "ic_info");
        Mitad((RectTransform)botonComoUsar.transform, false, 224f, 152f);
        Ir(botonComoUsar, instrucciones);
        Button botonLogros = BotonMosaico(area, "BotonLogros", "Logros", "ic_logros");
        Mitad((RectTransform)botonLogros.transform, true, 224f, 152f);
        IrA(botonLogros, Escenas.Menu, Escenas.PantallaLogros);

        Button alMenu = BotonGrande(area, "BotonMenuPrincipal", "Menú principal", "ic_regresar", Estilo.Claro);
        FranjaAbajo((RectTransform)alMenu.transform, margen, margen, 40f, 152f);
        IrA(alMenu, Escenas.Menu, Escenas.PantallaMenu);

        Asignar(pantalla, "contador", textoContador);
        Asignar(pantalla, "barra", barra);
        Asignar(pantalla, "examen", textoExamen);
    }

    // Parte de arriba del menú y de la portada: fondo marino, saludo con el nombre, auto y progreso.
    private static RectTransform EncabezadoMenu(Transform raizPantalla, bool conRegreso, string saludo, string lema,
        out TMP_Text contador, out Barra barra, out TMP_Text resumen)
    {
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        RectTransform heroe = Nuevo("Heroe", area);
        Estirar(heroe, 0f, 0f, bloqueMenu, -fueraDePantalla);
        Plano(heroe, marino);

        if (conRegreso)
        {
            BarraSuperior(area, "", true);
        }
        else
        {
            RectTransform logo = Nuevo("Logo", area);
            Arriba(logo, margen, 30f, 470f, AltoDe("logo_blanco", 470f));
            Imagen(logo, "logo_blanco", Color.white);
            BotonAjustes(area, true);
            PastillaPuntos(area, margen + 124f);
        }

        RectTransform titulo = Nuevo("Titulo", area);
        FranjaArriba(titulo, margen, margen, 160f, 140f);
        Ajustar(ConNombre(Texto(titulo, "", titular, 116f, Color.white), saludo), 60f);

        RectTransform subtitulo = Nuevo("Lema", area);
        FranjaArriba(subtitulo, margen, 260f, 300f, 60f);
        Texto(subtitulo, lema, regular, 42f, hielo);

        RectTransform cortes = Nuevo("Cortes", area);
        ArribaDerecha(cortes, 70f, 304f, 160f, 86f);
        Imagen(cortes, "ui_cortes", ambar);

        RectTransform auto = Nuevo("Auto", area);
        Estirar(auto, 0f, 0f, bloqueMenu + 156f, 380f);
        Imagen(auto, "auto_deportivo", Color.white);

        RectTransform etiqueta = Nuevo("PaginasDescubiertas", area);
        FranjaAbajo(etiqueta, margen, 220f, bloqueMenu + 96f, 56f);
        Texto(etiqueta, "Páginas descubiertas", media, 40f, Color.white);

        RectTransform rectContador = Nuevo("Contador", area);
        AbajoDerecha(rectContador, margen, bloqueMenu + 96f, 160f, 56f);
        contador = Texto(rectContador, "0/" + Revista.TotalTargets, fuerte, 48f, Color.white, TextAlignmentOptions.Right);

        RectTransform progreso = Nuevo("Progreso", area);
        FranjaAbajo(progreso, margen, margen, bloqueMenu + 76f, 12f);
        barra = CrearBarra(progreso, ambar, azulClaro);

        RectTransform rectResumen = Nuevo("Resumen", area);
        FranjaAbajo(rectResumen, margen, margen, bloqueMenu + 20f, 46f);
        resumen = Ajustar(Texto(rectResumen, "Examen: aún no lo presentas", regular, 32f, hielo), 24f);
        return area;
    }

    // ---------- 03 y 04 Cámara AR ----------

    private static void ConstruirCamara(PantallaCamara pantalla, ControladorModelo modeloTarget, ControladorModelo modeloSimulado,
        DefaultObserverEventHandler[] manejadores)
    {
        Transform raizPantalla = pantalla.transform;

        RectTransform area = Area(raizPantalla);
        RectTransform franja = Nuevo("FranjaSuperior", area);
        FranjaArriba(franja, 0f, 0f, -fueraDePantalla, fueraDePantalla + 134f);
        Plano(franja, Alfa(nocturno, 0.94f));
        BarraSuperior(area, "Escanear AR", true);

        // Buscando.
        RectTransform busqueda = Nuevo("CapaBusqueda", area);
        Estirar(busqueda);
        RectTransform visor = Nuevo("Visor", busqueda);
        Centro(visor, 0f, 170f, 720f, 720f);
        Imagen(visor, "ui_visor", Color.white);

        RectTransform panel = Nuevo("Panel", busqueda);
        FranjaAbajo(panel, 0f, 0f, -fueraDePantalla, fueraDePantalla + panelBusqueda);
        Imagen(panel, "ui_hoja", Alfa(nocturno, 0.94f));

        RectTransform icono = Nuevo("Icono", busqueda);
        Colocar(icono, new Vector2(0.5f, 0f), new Vector2(0f, 440f), Vector2.one * 88f);
        Imagen(icono, "ic_escanear", Color.white);

        RectTransform mensaje = Nuevo("Mensaje", busqueda);
        FranjaAbajo(mensaje, margen, margen, 280f, 140f);
        var textoMensaje = Texto(mensaje, "Apunta a una página\nde la revista", fuerte, 52f, Color.white, TextAlignmentOptions.Center);

        RectTransform consejo = Nuevo("Consejo", busqueda);
        FranjaAbajo(consejo, margen, margen, 214f, 50f);
        Texto(consejo, "Busca buena luz y mantén el celular quieto.", regular, 34f, hielo, TextAlignmentOptions.Center);

        var puntos = new Object[Revista.TotalTargets];
        for (int i = 0; i < puntos.Length; i++)
        {
            RectTransform punto = Nuevo("Pagina" + (i + 1), busqueda);
            Colocar(punto, new Vector2(0.5f, 0f), new Vector2((i - (puntos.Length - 1) / 2f) * 64f, 142f), Vector2.one * 30f);
            punto.pivot = new Vector2(0.5f, 0f);
            puntos[i] = Imagen(punto, "ui_circulo", Color.white);
        }

        RectTransform paginas = Nuevo("Paginas", busqueda);
        FranjaAbajo(paginas, margen, margen, 64f, 50f);
        var textoPaginas = Texto(paginas, "0 de " + Revista.TotalTargets + " páginas descubiertas", regular, 34f, Color.white, TextAlignmentOptions.Center);

        // Modelo detectado.
        RectTransform capaModelo = Nuevo("CapaModelo", area);
        Estirar(capaModelo);
        RectTransform panelControles = Nuevo("Panel", capaModelo);
        FranjaAbajo(panelControles, 0f, 0f, -fueraDePantalla, fueraDePantalla + panelModelo);
        Imagen(panelControles, "ui_hoja", Alfa(nocturno, 0.94f));

        RectTransform pastilla = Nuevo("PastillaModelo", capaModelo);
        FranjaAbajo(pastilla, margen, margen, panelModelo + 24f, 136f);
        Imagen(pastilla, "ui_r40", Color.white);
        RectTransform nombre = Nuevo("Nombre", pastilla);
        Estirar(nombre, 40f, 130f);
        var textoNombre = Texto(nombre, "Auto deportivo  ·  450 hp", fuerte, 46f, marino);
        Button botonInfo = BotonInfo(pastilla, marino);

        Button accion = BotonGrande(capaModelo, "Accion", "Abrir puertas", "ic_puertas", Estilo.Principal);
        FranjaAbajo((RectTransform)accion.transform, margen, margen, 336f, 176f);

        ControlesModelo controles = CrearControles(capaModelo, panelModelo + 176f);

        RectTransform simular = Nuevo("Simular", area);
        ArribaDerecha(simular, margen, 150f, 300f, 112f);
        Button botonSimular = Boton(simular, Imagen(simular, "ui_pildora", Alfa(nocturno, 0.85f)));
        RectTransform etiquetaSimular = Nuevo("Etiqueta", simular);
        Estirar(etiquetaSimular);
        Texto(etiquetaSimular, "Simular página", fuerte, 34f, Color.white, TextAlignmentOptions.Center);

        RectTransform provisional = Nuevo("AvisoProvisional", capaModelo);
        Arriba(provisional, margen, 150f, 340f, 112f);
        Imagen(provisional, "ui_pildora", Alfa(ambar, 0.95f));
        RectTransform textoProvisional = Nuevo("Etiqueta", provisional);
        Estirar(textoProvisional);
        Texto(textoProvisional, "Modelo provisional", fuerte, 34f, nocturno, TextAlignmentOptions.Center);

        Ficha ficha = CrearFicha(raizPantalla);

        UnityEventTools.AddPersistentListener(botonInfo.onClick, pantalla.AbrirFicha);
        UnityEventTools.AddPersistentListener(accion.onClick, pantalla.AccionDelModelo);
        UnityEventTools.AddPersistentListener(botonSimular.onClick, pantalla.Simular);
        // Cada página avisa con su índice de modelo (0 deportivo … 9 turbo; 10 la copa secreta de la contraportada).
        var paginasRevista = new Object[manejadores.Length];
        for (int i = 0; i < manejadores.Length; i++)
        {
            UnityEventTools.AddIntPersistentListener(manejadores[i].OnTargetFound, pantalla.TargetEncontrado, i);
            UnityEventTools.AddIntPersistentListener(manejadores[i].OnTargetLost, pantalla.TargetPerdido, i);
            paginasRevista[i] = manejadores[i].transform;
        }
        AsignarLista(pantalla, "targets", paginasRevista);

        Asignar(pantalla, "capaBusqueda", busqueda.gameObject);
        Asignar(pantalla, "capaModelo", capaModelo.gameObject);
        Asignar(pantalla, "mensaje", textoMensaje);
        Asignar(pantalla, "paginas", textoPaginas);
        AsignarLista(pantalla, "puntosPagina", puntos);
        Asignar(pantalla, "etiquetaModelo", textoNombre);
        Asignar(pantalla, "avisoProvisional", provisional.gameObject);
        Asignar(pantalla, "etiquetaAccion", accion.transform.Find("Etiqueta").GetComponent<TMP_Text>());
        Asignar(pantalla, "iconoAccion", accion.transform.Find("ic_puertas").GetComponent<Image>());
        AsignarLista(pantalla, "iconosAccion", new Object[]
        {
            sprites["ic_puertas"], sprites["ic_claxon"], sprites["ic_arrancar"], sprites["ic_bateria"], sprites["ic_desarmar"],
            sprites["ic_llanta"], sprites["ic_frenar"], sprites["ic_resorte"], sprites["ic_marcha"], sprites["ic_aire"],
            sprites["ic_logros"],
        });
        Asignar(pantalla, "controles", controles);
        Asignar(pantalla, "ficha", ficha);
        Asignar(pantalla, "modeloTarget", modeloTarget);
        Asignar(pantalla, "modeloSimulado", modeloSimulado);
    }

    private static Button BotonInfo(RectTransform padre, Color color)
    {
        RectTransform rect = Nuevo("Info", padre);
        Colocar(rect, new Vector2(1f, 0.5f), new Vector2(-16f, 0f), Vector2.one * 112f);
        Button boton = Boton(rect, Plano(rect, Color.clear));
        RectTransform icono = Nuevo("Icono", rect);
        Centro(icono, 0f, 0f, 72f, 72f);
        Imagen(icono, "ic_info", color);
        return boton;
    }

    // Fila R Z C S, más las tiras de zoom y color que flotan sobre ella.
    private static ControlesModelo CrearControles(Transform padre, float alturaPaneles)
    {
        RectTransform rect = Nuevo("Controles", padre);
        Estirar(rect);
        var controles = rect.gameObject.AddComponent<ControlesModelo>();

        Image fondoRotar = BotonRedondo(rect, 0.125f, "ic_rotar", "Rotar", "R", controles.Rotar, out Image iconoRotar);
        Image fondoZoom = BotonRedondo(rect, 0.375f, "ic_zoom", "Zoom", "Z", controles.AbrirZoom, out Image iconoZoom);
        Image fondoColor = BotonRedondo(rect, 0.625f, "ic_color", "Color", "C", controles.AbrirColor, out Image iconoColor);
        Image fondoSonido = BotonRedondo(rect, 0.875f, "ic_sonido_off", "Sonido", "S", controles.Sonido, out Image iconoSonido);

        // Tira de zoom.
        RectTransform panelZoom = Nuevo("PanelZoom", rect);
        FranjaAbajo(panelZoom, 110f, 110f, alturaPaneles, 128f);
        Imagen(panelZoom, "ui_pildora", Color.white);
        Icono(panelZoom, "ic_zoom", marino, 40f, 56f);
        RectTransform rectDeslizador = Nuevo("Deslizador", panelZoom);
        Estirar(rectDeslizador, 120f, 56f, 32f, 32f);
        Slider deslizador = CrearDeslizador(rectDeslizador, ControladorModelo.ZoomMinimo, ControladorModelo.ZoomMaximo, 1f);
        UnityEventTools.AddPersistentListener(deslizador.onValueChanged, controles.AjustarZoom);

        // Tira de color. El sexto, oro, es el premio secreto del examen (15 de 15) y lleva candado hasta ganarlo.
        Color[] pintura = { rojo, azul, Color.white, nocturno, verde, oro };
        RectTransform panelColor = Nuevo("PanelColor", rect);
        FranjaAbajo(panelColor, 110f, 110f, alturaPaneles, 128f);
        Imagen(panelColor, "ui_pildora", Color.white);
        GameObject candadoOro = null;
        for (int i = 0; i < pintura.Length; i++)
        {
            RectTransform muestra = Nuevo("Muestra" + (i + 1), panelColor);
            Colocar(muestra, new Vector2((i + 0.5f) / pintura.Length, 0.5f), Vector2.zero, Vector2.one * 112f);
            muestra.pivot = new Vector2(0.5f, 0.5f);
            Button boton = Boton(muestra, Plano(muestra, Color.clear));
            RectTransform circulo = Nuevo("Circulo", muestra);
            Centro(circulo, 0f, 0f, 84f, 84f);
            Imagen(circulo, "ui_circulo", marino);
            RectTransform relleno = Nuevo("Relleno", muestra);
            Centro(relleno, 0f, 0f, 76f, 76f);
            Imagen(relleno, "ui_circulo", pintura[i]);
            UnityEventTools.AddIntPersistentListener(boton.onClick, controles.ElegirColor, i);
            if (i == pintura.Length - 1)
            {
                RectTransform candado = Nuevo("Candado", muestra);
                Centro(candado, 0f, 0f, 76f, 76f);
                Imagen(candado, "ui_circulo", new Color(hielo.r, hielo.g, hielo.b, 0.92f));
                Icono(candado, "ic_candado", gris, 18f, 40f);
                candadoOro = candado.gameObject;
            }
        }
        panelZoom.gameObject.SetActive(false);
        panelColor.gameObject.SetActive(false);

        Asignar(controles, "fondoRotar", fondoRotar);
        Asignar(controles, "fondoZoom", fondoZoom);
        Asignar(controles, "fondoColor", fondoColor);
        Asignar(controles, "fondoSonido", fondoSonido);
        Asignar(controles, "iconoRotar", iconoRotar);
        Asignar(controles, "iconoZoom", iconoZoom);
        Asignar(controles, "iconoColor", iconoColor);
        Asignar(controles, "iconoSonido", iconoSonido);
        Asignar(controles, "spriteSonido", sprites["ic_sonido"]);
        Asignar(controles, "spriteSinSonido", sprites["ic_sonido_off"]);
        Asignar(controles, "panelZoom", panelZoom.gameObject);
        Asignar(controles, "panelColor", panelColor.gameObject);
        Asignar(controles, "deslizadorZoom", deslizador);
        AsignarColores(controles, "pintura", pintura);
        Asignar(controles, "candadoOro", candadoOro);
        return controles;
    }

    private static Image BotonRedondo(Transform padre, float posicion, string icono, string etiqueta, string letra,
        UnityEngine.Events.UnityAction accion, out Image imagenIcono)
    {
        RectTransform grupo = Nuevo("Control" + letra, padre);
        Colocar(grupo, new Vector2(posicion, 0f), new Vector2(0f, 32f), new Vector2(240f, 280f));
        grupo.pivot = new Vector2(0.5f, 0f);

        RectTransform circulo = Nuevo("Boton", grupo);
        Colocar(circulo, new Vector2(0.5f, 1f), Vector2.zero, Vector2.one * 148f);
        Image fondo = Imagen(circulo, "ui_circulo", marino);
        Button boton = Boton(circulo, fondo);
        UnityEventTools.AddPersistentListener(boton.onClick, accion);

        RectTransform anillo = Nuevo("Anillo", circulo);
        Estirar(anillo);
        Imagen(anillo, "ui_anillo", Alfa(Color.white, 0.4f));

        RectTransform simbolo = Nuevo("Icono", circulo);
        Centro(simbolo, 0f, 0f, 68f, 68f);
        imagenIcono = Imagen(simbolo, icono, Color.white);

        RectTransform nombre = Nuevo("Etiqueta", grupo);
        FranjaAbajo(nombre, 0f, 0f, 44f, 48f);
        Texto(nombre, etiqueta, media, 34f, Color.white, TextAlignmentOptions.Center);

        RectTransform marca = Nuevo("Letra", grupo);
        FranjaAbajo(marca, 0f, 0f, 0f, 44f);
        Texto(marca, letra, fuerte, 32f, hielo, TextAlignmentOptions.Center);
        return fondo;
    }

    private static Slider CrearDeslizador(RectTransform rect, float minimo, float maximo, float valor)
    {
        RectTransform pista = Nuevo("Pista", rect);
        pista.anchorMin = new Vector2(0f, 0.5f);
        pista.anchorMax = new Vector2(1f, 0.5f);
        pista.sizeDelta = new Vector2(0f, 14f);
        Imagen(pista, "ui_pildora", hielo);

        RectTransform areaRelleno = Nuevo("AreaRelleno", rect);
        areaRelleno.anchorMin = new Vector2(0f, 0.5f);
        areaRelleno.anchorMax = new Vector2(1f, 0.5f);
        areaRelleno.sizeDelta = new Vector2(0f, 14f);
        RectTransform relleno = Nuevo("Relleno", areaRelleno);
        relleno.sizeDelta = Vector2.zero;
        Imagen(relleno, "ui_pildora", azul);

        RectTransform areaManija = Nuevo("AreaManija", rect);
        Estirar(areaManija, 32f, 32f);
        RectTransform manija = Nuevo("Manija", areaManija);
        manija.sizeDelta = new Vector2(64f, 0f);
        Image imagenManija = Imagen(manija, "ui_circulo", azul);
        imagenManija.raycastTarget = true;

        var deslizador = rect.gameObject.AddComponent<Slider>();
        deslizador.fillRect = relleno;
        deslizador.handleRect = manija;
        deslizador.targetGraphic = imagenManija;
        deslizador.direction = Slider.Direction.LeftToRight;
        deslizador.minValue = minimo;
        deslizador.maxValue = maximo;
        deslizador.value = valor;
        var navegacion = deslizador.navigation;
        navegacion.mode = Navigation.Mode.None;
        deslizador.navigation = navegacion;
        return deslizador;
    }

    // ---------- 05 Ficha ----------

    private static Ficha CrearFicha(Transform padre)
    {
        const float altoHoja = 1120f;
        RectTransform rect = Nuevo("Ficha", padre);
        Estirar(rect);
        var ficha = rect.gameObject.AddComponent<Ficha>();

        RectTransform velo = Nuevo("Velo", rect);
        Estirar(velo);
        Button tocarFuera = Boton(velo, Plano(velo, Alfa(nocturno, 0.55f)));
        Object.DestroyImmediate(velo.GetComponent<BotonVivo>());
        var grupoVelo = velo.gameObject.AddComponent<CanvasGroup>();

        RectTransform hoja = Nuevo("Hoja", rect);
        FranjaAbajo(hoja, 0f, 0f, 0f, altoHoja);
        Image fondoHoja = Imagen(hoja, "ui_hoja", Color.white);
        fondoHoja.raycastTarget = true;

        RectTransform asa = Nuevo("Asa", hoja);
        Colocar(asa, new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(160f, 10f));
        Imagen(asa, "ui_pildora", gris);

        RectTransform pagina = Nuevo("Pagina", hoja);
        FranjaArriba(pagina, margen, 180f, 76f, 48f);
        var textoPagina = Texto(pagina, "Página: Deportivos", fuerte, 34f, gris);

        RectTransform titulo = Nuevo("Titulo", hoja);
        FranjaArriba(titulo, margen, 180f, 124f, 100f);
        var textoTitulo = Texto(titulo, "AUTO DEPORTIVO", titular, 82f, marino);

        RectTransform cerrar = Nuevo("Cerrar", hoja);
        ArribaDerecha(cerrar, 32f, 44f, 112f, 112f);
        Button botonCerrar = Boton(cerrar, Plano(cerrar, Color.clear));
        RectTransform iconoCerrar = Nuevo("Icono", cerrar);
        Centro(iconoCerrar, 0f, 0f, 64f, 64f);
        Imagen(iconoCerrar, "ic_cerrar", marino);

        var valores = new Object[3];
        var etiquetas = new Object[3];
        for (int i = 0; i < 3; i++)
        {
            float x = margen + i * 322f;
            RectTransform valor = Nuevo("Valor" + (i + 1), hoja);
            Arriba(valor, x, 252f, 300f, 110f);
            valores[i] = Texto(valor, "450", titular, 92f, marino);
            RectTransform etiqueta = Nuevo("Etiqueta" + (i + 1), hoja);
            Arriba(etiqueta, x, 362f, 300f, 48f);
            etiquetas[i] = Texto(etiqueta, "hp", media, 34f, gris);
        }

        RectTransform regla = Nuevo("Regla", hoja);
        FranjaArriba(regla, margen, margen, 440f, 2f);
        Plano(regla, linea);

        RectTransform descripcion = Nuevo("Descripcion", hoja);
        FranjaArriba(descripcion, margen, margen, 472f, 180f);
        var textoDescripcion = Texto(descripcion, "Motor potente y carrocería baja para pegarse al piso.", regular, 44f, tinta, TextAlignmentOptions.TopLeft);

        RectTransform pruebalo = Nuevo("Pruebalo", hoja);
        FranjaArriba(pruebalo, margen, margen, 668f, 48f);
        Texto(pruebalo, "PRUÉBALO EN AR", fuerte, 34f, gris);

        RectTransform consejo = Nuevo("Consejo", hoja);
        FranjaArriba(consejo, margen, margen, 720f, 60f);
        Texto(consejo, "Usa Rotar y Zoom para verlo de cada ángulo.", regular, 38f, tinta);

        Button volver = BotonGrande(hoja, "Volver", "Volver al modelo", "ic_regresar", Estilo.Principal);
        FranjaAbajo((RectTransform)volver.transform, margen, margen, 96f, 152f);

        UnityEventTools.AddPersistentListener(tocarFuera.onClick, ficha.Cerrar);
        UnityEventTools.AddPersistentListener(botonCerrar.onClick, ficha.Cerrar);
        UnityEventTools.AddPersistentListener(volver.onClick, ficha.Cerrar);

        Asignar(ficha, "hoja", hoja);
        Asignar(ficha, "velo", grupoVelo);
        Asignar(ficha, "titulo", textoTitulo);
        Asignar(ficha, "pagina", textoPagina);
        Asignar(ficha, "descripcion", textoDescripcion);
        AsignarLista(ficha, "valores", valores);
        AsignarLista(ficha, "etiquetas", etiquetas);
        rect.gameObject.SetActive(false);
        return ficha;
    }

    // ---------- 06 Galería ----------

    private static void ConstruirGaleria(PantallaGaleria pantalla, PantallaVisor visor)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Galería 3D", false);

        RectTransform titulo = Nuevo("Titulo", area);
        FranjaArriba(titulo, margen, margen, 134f, 110f);
        Texto(titulo, "TU COLECCIÓN", titular, 94f, marino);

        RectTransform subtitulo = Nuevo("Subtitulo", area);
        FranjaArriba(subtitulo, margen, margen, 240f, 56f);
        Texto(subtitulo, "Descubre la revista, pieza por pieza.", regular, 40f, gris);

        RectTransform contador = Nuevo("Contador", area);
        Arriba(contador, margen, 312f, 110f, 50f);
        var textoContador = Texto(contador, "0/" + Revista.TotalTargets, fuerte, 38f, marino);

        RectTransform etiqueta = Nuevo("AutosDescubiertos", area);
        FranjaArriba(etiqueta, margen + 76f, margen, 312f, 50f);
        Texto(etiqueta, "páginas descubiertas", fuerte, 38f, marino);

        RectTransform progreso = Nuevo("Progreso", area);
        FranjaArriba(progreso, margen, margen, 372f, 12f);
        Barra barra = CrearBarra(progreso, azul, hielo);

        RectTransform desplazable = Nuevo("Rejilla", area);
        Estirar(desplazable, 0f, 0f, 0f, 416f);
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
        var columnas = contenido.gameObject.AddComponent<VerticalLayoutGroup>();
        columnas.padding = new RectOffset((int)margen, (int)margen, 0, 56);
        columnas.spacing = 32f;
        columnas.childControlWidth = true;
        columnas.childControlHeight = true;
        columnas.childForceExpandWidth = true;
        columnas.childForceExpandHeight = false;
        contenido.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = desplazable.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = vista;
        scroll.content = contenido;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        string[] dibujos =
        {
            "auto_deportivo", "auto_clasico", "auto_f1", "auto_electrico", "motor_v8",
            "llanta", "freno_disco", "suspension", "transmision", "turbo",
        };
        var tarjetas = new Object[dibujos.Length];
        for (int fila = 0; fila < dibujos.Length / 2; fila++)
        {
            RectTransform rectFila = Fila(contenido, "Fila" + (fila + 1), 560f);
            var filas = rectFila.gameObject.AddComponent<HorizontalLayoutGroup>();
            filas.spacing = 32f;
            filas.childControlWidth = true;
            filas.childControlHeight = true;
            filas.childForceExpandWidth = true;
            filas.childForceExpandHeight = true;
            for (int columna = 0; columna < 2; columna++)
            {
                int indice = fila * 2 + columna;
                tarjetas[indice] = CrearTarjeta(rectFila, indice, dibujos[indice], pantalla);
            }
        }

        Asignar(pantalla, "contador", textoContador);
        Asignar(pantalla, "barra", barra);
        AsignarLista(pantalla, "tarjetas", tarjetas);
        Asignar(pantalla, "visor", visor);
    }

    private static TarjetaModelo CrearTarjeta(Transform padre, int indice, string dibujo, PantallaGaleria galeria)
    {
        RectTransform rect = Nuevo("Tarjeta_" + dibujo, padre);
        Button boton = Boton(rect, Imagen(rect, "ui_r40", hielo));
        var tarjeta = rect.gameObject.AddComponent<TarjetaModelo>();

        RectTransform numero = Nuevo("Numero", rect);
        Arriba(numero, 28f, 20f, 100f, 48f);
        Texto(numero, (indice + 1).ToString("00"), fuerte, 34f, gris);

        RectTransform estado = Nuevo("Estado", rect);
        ArribaDerecha(estado, 24f, 18f, 54f, 54f);
        Image imagenEstado = Imagen(estado, "ic_candado", marino);

        RectTransform imagen = Nuevo("Dibujo", rect);
        Estirar(imagen, 8f, 8f, 118f, 56f);
        Image imagenDibujo = Imagen(imagen, dibujo, Color.white);

        RectTransform nombre = Nuevo("Nombre", rect);
        FranjaAbajo(nombre, 28f, 16f, 60f, 60f);
        var textoNombre = Texto(nombre, "Auto", titular, 48f, marino);

        RectTransform pista = Nuevo("Pista", rect);
        FranjaAbajo(pista, 28f, 16f, 18f, 44f);
        var textoPista = Texto(pista, "Deportivos", media, 32f, gris);

        UnityEventTools.AddPersistentListener(boton.onClick, tarjeta.Tocar);
        AsignarEntero(tarjeta, "indice", indice);
        Asignar(tarjeta, "galeria", galeria);
        Asignar(tarjeta, "dibujo", imagenDibujo);
        Asignar(tarjeta, "spriteColor", sprites[dibujo]);
        Asignar(tarjeta, "spriteSilueta", sprites[dibujo + "_silueta"]);
        Asignar(tarjeta, "nombre", textoNombre);
        Asignar(tarjeta, "pista", textoPista);
        Asignar(tarjeta, "estado", imagenEstado);
        Asignar(tarjeta, "spriteAbierto", sprites["ic_check"]);
        Asignar(tarjeta, "spriteCerrado", sprites["ic_candado"]);
        return tarjeta;
    }

    // ---------- 07 Visor ----------

    private static void ConstruirVisor(PantallaVisor pantalla, ControladorModelo modelo, GameObject escenario)
    {
        Transform raizPantalla = pantalla.transform;

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Visor 3D", true);

        RectTransform pagina = Nuevo("Pagina", area);
        FranjaArriba(pagina, margen, margen, 146f, 44f);
        var textoPagina = Texto(pagina, "DEPORTIVOS / 01", media, 34f, hielo);

        RectTransform nombre = Nuevo("Nombre", area);
        FranjaArriba(nombre, margen, margen, 190f, 112f);
        var textoNombre = Texto(nombre, "AUTO DEPORTIVO", titular, 100f, Color.white);

        RectTransform provisional = Nuevo("AvisoProvisional", area);
        FranjaArriba(provisional, margen, margen, 306f, 48f);
        Texto(provisional, "Modelo 3D provisional", media, 34f, ambar);

        RectTransform consejo = Nuevo("Consejo", area);
        FranjaAbajo(consejo, margen, margen, 478f, 112f);
        Texto(consejo, "Rotar, Zoom, Color y Sonido:\ntodo con los botones.", regular, 40f, hielo, TextAlignmentOptions.Center);

        RectTransform dato = Nuevo("Dato", area);
        FranjaAbajo(dato, margen, 200f, 362f, 96f);
        var textoDato = Texto(dato, "450 hp", fuerte, 52f, Color.white);

        RectTransform filaInfo = Nuevo("FilaInfo", area);
        FranjaAbajo(filaInfo, margen, 40f, 354f, 112f);
        Button botonInfo = BotonInfo(filaInfo, Color.white);

        RectTransform regla = Nuevo("Regla", area);
        FranjaAbajo(regla, margen, margen, 342f, 2f);
        Plano(regla, azulClaro);

        ControlesModelo controles = CrearControles(area, 600f);
        Ficha ficha = CrearFicha(raizPantalla);

        UnityEventTools.AddPersistentListener(botonInfo.onClick, pantalla.AbrirFicha);
        Asignar(pantalla, "escenario", escenario);
        Asignar(pantalla, "modelo", modelo);
        Asignar(pantalla, "controles", controles);
        Asignar(pantalla, "ficha", ficha);
        Asignar(pantalla, "pagina", textoPagina);
        Asignar(pantalla, "nombre", textoNombre);
        Asignar(pantalla, "dato", textoDato);
        Asignar(pantalla, "avisoProvisional", provisional.gameObject);
    }

    // ---------- 08 Examen ----------

    private static void ConstruirExamen(PantallaExamen pantalla, PantallaResultado resultado)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Examen AR", false);

        RectTransform contador = Nuevo("Contador", area);
        FranjaArriba(contador, margen, 200f, 130f, 84f);
        var textoContador = Texto(contador, "PREGUNTA 1 DE " + Revista.Preguntas.Length, titular, 72f, marino);

        RectTransform fraccion = Nuevo("Fraccion", area);
        ArribaDerecha(fraccion, margen, 130f, 140f, 84f);
        var textoFraccion = Texto(fraccion, "1/" + Revista.Preguntas.Length, fuerte, 40f, gris, TextAlignmentOptions.Right);

        RectTransform progreso = Nuevo("Progreso", area);
        FranjaArriba(progreso, margen, margen, 224f, 12f);
        Barra barra = CrearBarra(progreso, azul, hielo);

        RectTransform marco = Nuevo("VentanaAR", area);
        Estirar(marco, margen, margen, 926f, 264f);
        Imagen(marco, "ui_r40", ventana);

        RectTransform dibujo = Nuevo("Dibujo", marco);
        Estirar(dibujo, 32f, 32f, 120f, 104f);
        Image imagenDibujo = Imagen(dibujo, "motor_v8", Color.white);

        RectTransform chip = Nuevo("Chip", marco);
        Arriba(chip, 32f, 32f, 270f, 66f);
        Imagen(chip, "ui_pildora", nocturno);
        RectTransform luz = Nuevo("Luz", chip);
        Colocar(luz, new Vector2(0f, 0.5f), new Vector2(26f, 0f), Vector2.one * 20f);
        luz.pivot = new Vector2(0f, 0.5f);
        Imagen(luz, "ui_circulo", verde);
        RectTransform textoChip = Nuevo("Etiqueta", chip);
        Estirar(textoChip, 60f, 16f);
        Texto(textoChip, "MODELO AR", fuerte, 32f, Color.white);

        RectTransform pagina = Nuevo("Pagina", marco);
        FranjaAbajo(pagina, 32f, 32f, 32f, 80f);
        Imagen(pagina, "ui_pildora", nocturno);
        RectTransform textoPagina = Nuevo("Etiqueta", pagina);
        Estirar(textoPagina);
        var etiquetaPagina = Texto(textoPagina, "Página: Bajo el cofre", media, 34f, Color.white, TextAlignmentOptions.Center);

        RectTransform tipo = Nuevo("Tipo", area);
        FranjaAbajo(tipo, margen, margen, 858f, 44f);
        var textoTipo = Texto(tipo, "TOCA LA PIEZA", fuerte, 34f, gris);

        RectTransform pregunta = Nuevo("Pregunta", area);
        FranjaAbajo(pregunta, margen, margen, 696f, 156f);
        var textoPregunta = Texto(pregunta, "Toca el pistón del motor", fuerte, 58f, marino, TextAlignmentOptions.TopLeft);
        textoPregunta.lineSpacing = -8f;

        var botones = new Object[3];
        var fondos = new Object[3];
        var textos = new Object[3];
        var circulos = new Object[3];
        var letras = new Object[3];
        var marcas = new Object[3];
        for (int i = 0; i < 3; i++)
        {
            RectTransform opcion = Nuevo("Opcion" + (char)('A' + i), area);
            FranjaAbajo(opcion, margen, margen, 520f - i * 176f, 152f);
            Image fondoOpcion = Imagen(opcion, "ui_r40", hielo);
            Button boton = Boton(opcion, fondoOpcion);
            UnityEventTools.AddIntPersistentListener(boton.onClick, pantalla.Responder, i);

            RectTransform circulo = Nuevo("Circulo", opcion);
            Colocar(circulo, new Vector2(0f, 0.5f), new Vector2(36f, 0f), Vector2.one * 80f);
            circulo.pivot = new Vector2(0f, 0.5f);
            Image imagenCirculo = Imagen(circulo, "ui_circulo", marino);
            RectTransform letra = Nuevo("Letra", circulo);
            Estirar(letra);
            var textoLetra = Texto(letra, ((char)('A' + i)).ToString(), fuerte, 40f, Color.white, TextAlignmentOptions.Center);

            RectTransform etiqueta = Nuevo("Texto", opcion);
            Estirar(etiqueta, 156f, 110f);
            var textoOpcion = Texto(etiqueta, "Opción", fuerte, 46f, marino);

            RectTransform marca = Nuevo("Marca", opcion);
            Colocar(marca, new Vector2(1f, 0.5f), new Vector2(-40f, 0f), Vector2.one * 64f);
            Image imagenMarca = Imagen(marca, "ic_check", Color.white);

            botones[i] = boton;
            fondos[i] = fondoOpcion;
            textos[i] = textoOpcion;
            circulos[i] = imagenCirculo;
            letras[i] = textoLetra;
            marcas[i] = imagenMarca;
        }

        RectTransform retro = Nuevo("Retroalimentacion", area);
        FranjaAbajo(retro, margen, 376f, 32f, 112f);
        var textoRetro = Texto(retro, "Observa el modelo y elige una respuesta.", media, 36f, gris);

        RectTransform siguiente = Nuevo("Siguiente", area);
        AbajoDerecha(siguiente, margen, 32f, 300f, 112f);
        Button botonSiguiente = Boton(siguiente, Imagen(siguiente, "ui_pildora", azul));
        RectTransform textoSiguiente = Nuevo("Etiqueta", siguiente);
        Estirar(textoSiguiente, 44f, 88f);
        Texto(textoSiguiente, "Siguiente", fuerte, 40f, Color.white);
        RectTransform flecha = Nuevo("Flecha", siguiente);
        Colocar(flecha, new Vector2(1f, 0.5f), new Vector2(-32f, 0f), Vector2.one * 48f);
        Imagen(flecha, "ic_flecha", Color.white);
        UnityEventTools.AddPersistentListener(botonSiguiente.onClick, pantalla.Siguiente);

        Asignar(pantalla, "contador", textoContador);
        Asignar(pantalla, "fraccion", textoFraccion);
        Asignar(pantalla, "barra", barra);
        Asignar(pantalla, "tipo", textoTipo);
        Asignar(pantalla, "pregunta", textoPregunta);
        Asignar(pantalla, "pagina", etiquetaPagina);
        Asignar(pantalla, "dibujo", imagenDibujo);
        AsignarLista(pantalla, "dibujos", new Object[]
        {
            sprites["auto_deportivo"], sprites["auto_clasico"], sprites["auto_f1"], sprites["auto_electrico"], sprites["motor_v8"],
            sprites["llanta"], sprites["freno_disco"], sprites["suspension"], sprites["transmision"], sprites["turbo"],
        });
        Asignar(pantalla, "spriteEscaneo", sprites["ui_visor"]);
        AsignarLista(pantalla, "botones", botones);
        AsignarLista(pantalla, "fondos", fondos);
        AsignarLista(pantalla, "textos", textos);
        AsignarLista(pantalla, "circulos", circulos);
        AsignarLista(pantalla, "letras", letras);
        AsignarLista(pantalla, "marcas", marcas);
        Asignar(pantalla, "spriteAcierto", sprites["ic_check"]);
        Asignar(pantalla, "spriteError", sprites["ic_equis"]);
        Asignar(pantalla, "retroalimentacion", textoRetro);
        Asignar(pantalla, "botonSiguiente", siguiente.gameObject);
        Asignar(pantalla, "resultado", resultado);
    }

    // ---------- 09 Resultado ----------

    private static void ConstruirResultado(PantallaResultado pantalla, Pantalla examen)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, marino);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Resultado", true);

        RectTransform encabezado = Nuevo("Titular", area);
        FranjaArriba(encabezado, margen, margen, 140f, 110f);
        var textoTitular = Ajustar(Texto(encabezado, "¡A TODA MÁQUINA!", titular, 92f, Color.white, TextAlignmentOptions.Center), 56f);

        RectTransform porcentaje = Nuevo("Porcentaje", area);
        FranjaArriba(porcentaje, margen, margen, 250f, 250f);
        var textoPorcentaje = Texto(porcentaje, "80 %", titular, 230f, ambar, TextAlignmentOptions.Center);

        TMP_Text textoCorrectas = Marcador(area, "Correctas", "respuestas correctas", verde, false);
        TMP_Text textoIncorrectas = Marcador(area, "Incorrectas", "respuestas incorrectas", rojo, true);

        RectTransform insignia = Nuevo("Insignia", area);
        Estirar(insignia, 300f, 300f, 780f, 730f);
        Image imagenInsignia = Imagen(insignia, "ins_piloto", Color.white);

        RectTransform pastilla = Nuevo("PastillaPuntos", area);
        Colocar(pastilla, new Vector2(0.5f, 0f), new Vector2(0f, 672f), new Vector2(360f, 96f));
        pastilla.pivot = new Vector2(0.5f, 0f);
        Imagen(pastilla, "ui_pildora", ambar);
        RectTransform puntos = Nuevo("Etiqueta", pastilla);
        Estirar(puntos);
        var textoPuntos = Texto(puntos, "+50 pts", fuerte, 54f, nocturno, TextAlignmentOptions.Center);

        RectTransform subtitulo = Nuevo("Subtitulo", area);
        FranjaAbajo(subtitulo, margen, margen, 584f, 76f);
        var textoSubtitulo = Ajustar(Texto(subtitulo, "APROBADO  ·  INSIGNIA PILOTO", titular, 64f, Color.white, TextAlignmentOptions.Center), 40f);

        RectTransform detalle = Nuevo("Detalle", area);
        FranjaAbajo(detalle, margen, margen, 432f, 140f);
        var textoDetalle = Texto(detalle, "Ya sabes lo que mueve a un auto.", regular, 40f, hielo, TextAlignmentOptions.Top);

        Button revista = BotonGrande(area, "VolverRevista", "Volver a la revista", "ic_regresar", Estilo.Principal);
        FranjaAbajo((RectTransform)revista.transform, margen, margen, 224f, 176f);
        IrA(revista, Escenas.Revista);
        Button repetir = BotonMosaico(area, "Repetir", "Repetir examen", "ic_reiniciar");
        Mitad((RectTransform)repetir.transform, false, 40f, 152f);
        UnityEventTools.AddPersistentListener(repetir.onClick, pantalla.Repetir);
        Button verLogros = BotonMosaico(area, "VerLogros", "Ver logros", "ic_logros");
        Mitad((RectTransform)verLogros.transform, true, 40f, 152f);
        IrA(verLogros, Escenas.Menu, Escenas.PantallaLogros);

        Asignar(pantalla, "porcentaje", textoPorcentaje);
        Asignar(pantalla, "correctas", textoCorrectas);
        Asignar(pantalla, "incorrectas", textoIncorrectas);
        Asignar(pantalla, "titular", textoTitular);
        Asignar(pantalla, "subtitulo", textoSubtitulo);
        Asignar(pantalla, "detalle", textoDetalle);
        Asignar(pantalla, "insignia", imagenInsignia);
        Asignar(pantalla, "spriteGanada", sprites["ins_piloto"]);
        Asignar(pantalla, "spritePendiente", sprites["ins_piloto_gris"]);
        Asignar(pantalla, "pastillaPuntos", pastilla.gameObject);
        Asignar(pantalla, "etiquetaPuntos", textoPuntos);
        Asignar(pantalla, "examen", examen);
    }

    // Número grande con su etiqueta, en la mitad izquierda o derecha.
    private static TMP_Text Marcador(RectTransform area, string nombre, string etiqueta, Color color, bool derecha)
    {
        RectTransform rect = Nuevo(nombre, area);
        rect.anchorMin = new Vector2(derecha ? 0.5f : 0f, 1f);
        rect.anchorMax = new Vector2(derecha ? 1f : 0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(derecha ? 16f : margen, -720f);
        rect.offsetMax = new Vector2(derecha ? -margen : -16f, -520f);
        Imagen(rect, "ui_r40", Alfa(nocturno, 0.7f));
        RectTransform punto = Nuevo("Punto", rect);
        Arriba(punto, 36f, 44f, 28f, 28f);
        Imagen(punto, "ui_circulo", color);
        RectTransform valor = Nuevo("Valor", rect);
        FranjaArriba(valor, 84f, 24f, 14f, 104f);
        var texto = Texto(valor, "0", titular, 96f, Color.white);
        RectTransform nombreEtiqueta = Nuevo("Etiqueta", rect);
        FranjaArriba(nombreEtiqueta, 36f, 24f, 128f, 48f);
        Ajustar(Texto(nombreEtiqueta, etiqueta, media, 34f, hielo), 26f);
        return texto;
    }

    // ---------- 10 Logros ----------

    private static void ConstruirLogros(PantallaLogros pantalla)
    {
        Transform raizPantalla = pantalla.transform;
        RectTransform fondo = Nuevo("Fondo", raizPantalla);
        Estirar(fondo);
        Plano(fondo, Color.white);

        RectTransform area = Area(raizPantalla);
        BarraSuperior(area, "Logros", false);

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

        RectTransform titulo = Fila(contenido, "Titulo", 112f);
        Ajustar(ConNombre(Texto(titulo, "", titular, 78f, marino), "LOGROS DE {NOMBRE}"), 52f);

        RectTransform tarjeta = Fila(contenido, "TarjetaPuntos", 390f);
        Imagen(tarjeta, "ui_r40", marino);
        RectTransform etiquetaPuntos = Nuevo("Etiqueta", tarjeta);
        Arriba(etiquetaPuntos, 40f, 40f, 400f, 48f);
        Texto(etiquetaPuntos, "TUS PUNTOS", fuerte, 34f, Color.white);
        RectTransform puntos = Nuevo("Puntos", tarjeta);
        Arriba(puntos, 40f, 86f, 640f, 150f);
        var textoPuntos = Texto(puntos, "0", titular, 144f, Color.white);
        RectTransform cortes = Nuevo("Cortes", tarjeta);
        ArribaDerecha(cortes, 40f, 56f, 174f, 93f);
        Imagen(cortes, "ui_cortes", ambar);
        RectTransform descubiertos = Nuevo("AutosDescubiertos", tarjeta);
        FranjaAbajo(descubiertos, 40f, 160f, 64f, 52f);
        Texto(descubiertos, "Páginas descubiertas", media, 36f, Color.white);
        RectTransform contador = Nuevo("Contador", tarjeta);
        AbajoDerecha(contador, 40f, 64f, 120f, 52f);
        var textoContador = Texto(contador, "0/" + Revista.TotalTargets, fuerte, 40f, Color.white, TextAlignmentOptions.Right);
        RectTransform progreso = Nuevo("Progreso", tarjeta);
        FranjaAbajo(progreso, 40f, 40f, 38f, 12f);
        Barra barra = CrearBarra(progreso, ambar, azulClaro);

        // Segunda barra: cuántos logros lleva el jugador.
        Fila(contenido, "Separacion", 32f);
        RectTransform filaLogros = Fila(contenido, "ProgresoLogros", 96f);
        RectTransform etiquetaLogros = Nuevo("Etiqueta", filaLogros);
        FranjaArriba(etiquetaLogros, 0f, 160f, 0f, 56f);
        Texto(etiquetaLogros, "Logros desbloqueados", fuerte, 40f, marino);
        RectTransform contadorLogros = Nuevo("Contador", filaLogros);
        ArribaDerecha(contadorLogros, 0f, 0f, 150f, 56f);
        var textoLogros = Texto(contadorLogros, "0/" + Logros.Todos.Length, fuerte, 40f, marino, TextAlignmentOptions.Right);
        RectTransform progresoLogros = Nuevo("Progreso", filaLogros);
        FranjaAbajo(progresoLogros, 0f, 0f, 12f, 12f);
        Barra barraLogros = CrearBarra(progresoLogros, ambar, hielo);
        Fila(contenido, "Separacion", 16f);
        RectTransform filaExamen = Fila(contenido, "Examen", 120f);
        Imagen(filaExamen, "ui_r40", hielo);
        Icono(filaExamen, "ic_examen", marino, 32f, 56f);
        RectTransform rectExamen = Nuevo("Etiqueta", filaExamen);
        Estirar(rectExamen, 112f, 24f);
        var textoExamen = Ajustar(Texto(rectExamen, "Examen: aún no lo presentas", fuerte, 36f, marino), 26f);
        Fila(contenido, "Separacion", 16f);

        int total = Logros.Todos.Length;
        var insignias = new Object[total];
        var ganadas = new Object[total];
        var pendientes = new Object[total];
        var nombres = new Object[total];
        var condiciones = new Object[total];
        var estados = new Object[total];
        var marcas = new Object[total];
        for (int i = 0; i < total; i++)
        {
            Logros.Logro logro = Logros.Todos[i];
            string clave = Clave(logro.insignia, "ins_coleccionista");
            RectTransform fila = Fila(contenido, "Logro_" + logro.id, 290f);
            RectTransform imagen = Nuevo("Imagen", fila);
            Colocar(imagen, new Vector2(0f, 0.5f), Vector2.zero, Vector2.one * 234f);
            imagen.pivot = new Vector2(0f, 0.5f);
            insignias[i] = Imagen(imagen, clave + "_gris", Color.white);
            ganadas[i] = sprites[clave];
            pendientes[i] = sprites[clave + "_gris"];

            RectTransform nombre = Nuevo("Nombre", fila);
            FranjaArriba(nombre, 274f, 90f, 36f, 72f);
            nombres[i] = Texto(nombre, logro.secreto ? Logros.NombreSecreto : logro.nombre, titular, 58f, marino);
            RectTransform requisito = Nuevo("Requisito", fila);
            FranjaArriba(requisito, 274f, 0f, 112f, 96f);
            condiciones[i] = Texto(requisito, logro.secreto ? logro.pista : logro.condicion, regular, 36f, tinta, TextAlignmentOptions.TopLeft);
            RectTransform estado = Nuevo("Estado", fila);
            FranjaArriba(estado, 274f, 0f, 214f, 48f);
            estados[i] = Texto(estado, "Pendiente", media, 34f, gris);
            RectTransform marca = Nuevo("Marca", fila);
            ArribaDerecha(marca, 8f, 50f, 56f, 56f);
            marcas[i] = Imagen(marca, "ic_candado", gris);
            RectTransform regla = Nuevo("Regla", fila);
            FranjaAbajo(regla, 0f, 0f, 0f, 2f);
            Plano(regla, linea);
        }

        Fila(contenido, "Separacion", 32f);
        RectTransform encabezado = Fila(contenido, "ComoGanar", 84f);
        Texto(encabezado, "CÓMO GANAR PUNTOS", titular, 56f, marino);
        FilaPuntos(contenido, "+" + Revista.PuntosTarget, "Target nuevo");
        FilaPuntos(contenido, "+" + Revista.PuntosInteraccion, "Interacción nueva");
        FilaPuntos(contenido, "+" + Revista.PuntosAprobar, "Aprobar el examen");


        Asignar(pantalla, "puntos", textoPuntos);
        Asignar(pantalla, "contador", textoContador);
        Asignar(pantalla, "barra", barra);
        Asignar(pantalla, "contadorLogros", textoLogros);
        Asignar(pantalla, "barraLogros", barraLogros);
        AsignarLista(pantalla, "nombres", nombres);
        AsignarLista(pantalla, "condiciones", condiciones);
        AsignarLista(pantalla, "insignias", insignias);
        AsignarLista(pantalla, "spritesGanadas", ganadas);
        AsignarLista(pantalla, "spritesPendientes", pendientes);
        AsignarLista(pantalla, "estados", estados);
        AsignarLista(pantalla, "marcas", marcas);
        Asignar(pantalla, "spriteGanada", sprites["ic_check"]);
        Asignar(pantalla, "spritePendiente", sprites["ic_candado"]);
        Asignar(pantalla, "examen", textoExamen);
    }

    private static RectTransform Fila(Transform padre, string nombre, float alto)
    {
        RectTransform rect = Nuevo(nombre, padre);
        var elemento = rect.gameObject.AddComponent<LayoutElement>();
        elemento.minHeight = alto;
        elemento.preferredHeight = alto;
        return rect;
    }

    private static void FilaPuntos(Transform padre, string puntos, string etiqueta)
    {
        RectTransform fila = Fila(padre, "Fila" + puntos, 76f);
        RectTransform valor = Nuevo("Puntos", fila);
        Arriba(valor, 0f, 0f, 150f, 76f);
        Texto(valor, puntos, fuerte, 42f, azul);
        RectTransform texto = Nuevo("Etiqueta", fila);
        Estirar(texto, 162f);
        Texto(texto, etiqueta, regular, 40f, tinta);
    }

    // ---------- Aviso de puntos ----------

    private static void ConstruirAviso(Transform canvas)
    {
        RectTransform capa = Area(canvas);
        capa.name = "CapaAvisos";
        RectTransform aviso = Nuevo("Aviso", capa);
        FranjaArriba(aviso, margen, margen, 150f, 128f);
        Imagen(aviso, "ui_r40", ambar);
        var grupo = aviso.gameObject.AddComponent<CanvasGroup>();
        grupo.blocksRaycasts = false;
        grupo.interactable = false;
        Icono(aviso, "ic_check", nocturno, 32f, 56f);
        RectTransform etiqueta = Nuevo("Etiqueta", aviso);
        Estirar(etiqueta, 112f, 32f);
        var texto = Texto(etiqueta, "+20 pts", fuerte, 38f, nocturno);
        var componente = aviso.gameObject.AddComponent<AvisoPuntos>();
        Asignar(componente, "etiqueta", texto);
    }

    private static void Ir(Button boton, Pantalla destino)
    {
        UnityEventTools.AddObjectPersistentListener<Pantalla>(boton.onClick, navegador.Ir, destino);
    }

    private static float AltoDe(string sprite, float ancho)
    {
        Rect rect = sprites[sprite].rect;
        return ancho * rect.height / rect.width;
    }

    private static Color Alfa(Color color, float alfa)
    {
        color.a = alfa;
        return color;
    }
}
