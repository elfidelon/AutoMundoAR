using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Vuforia;

// Las tres escenas de la app y el objeto Global que las acompaña:
//   Menu    → inicio, bienvenida (nombre), menú principal, logros y créditos.
//   Revista → la revista en la app, cámara AR con los 10 Image Targets, galería, visor y cómo usar.
//   Examen  → 15 preguntas y resultado.
//   Resources/Global.prefab → música, efectos, avisos, Configuración, diálogos y fundido (en todas).
public static partial class ConstructorAutoMundo
{
    private const string carpetaEscenas = raiz + "Escenas/";
    public const string RutaMenu = carpetaEscenas + Escenas.Menu + ".unity";
    private const string rutaRevista = carpetaEscenas + Escenas.Revista + ".unity";
    private const string rutaExamen = carpetaEscenas + Escenas.Examen + ".unity";
    private const string rutaGlobal = raiz + "Resources/Global.prefab";
    private const string rutaEscenaVieja = carpetaEscenas + "AutoMundoAR.unity";

    [MenuItem("Tools/AutoMundo AR/2. Construir escenas")]
    public static void Construir()
    {
        CargarRecursos();
        if (!AssetDatabase.IsValidFolder(raiz + "Materiales"))
        {
            AssetDatabase.CreateFolder(raiz.TrimEnd('/'), "Materiales");
        }
        ConstruirGlobal();
        ConstruirEscenaRevista();
        ConstruirEscenaExamen();
        ConstruirEscenaMenu();

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(rutaEscenaVieja) != null)
        {
            AssetDatabase.DeleteAsset(rutaEscenaVieja);
        }
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(RutaMenu, true),
            new EditorBuildSettingsScene(rutaRevista, true),
            new EditorBuildSettingsScene(rutaExamen, true),
        };
        AssetDatabase.SaveAssets();
    }

    // ---------- Escena Menu ----------

    private static void ConstruirEscenaMenu()
    {
        EscenaNueva();
        CamaraDeFondo();
        navegador = CrearNavegador("", "");
        Transform contenedor = CrearLienzo();

        var inicio = NuevaPantalla<PantallaInicio>("PantallaInicio", contenedor);
        var bienvenida = NuevaPantalla<PantallaBienvenida>("PantallaBienvenida", contenedor);
        var menu = NuevaPantalla<PantallaMenu>(Escenas.PantallaMenu, contenedor);
        var logros = NuevaPantalla<PantallaLogros>(Escenas.PantallaLogros, contenedor);
        var creditos = NuevaPantalla<PantallaLista>("PantallaCreditos", contenedor);

        Asignar(navegador, "inicial", inicio);
        Asignar(navegador, "menu", menu);
        AsignarLista(navegador, "pantallas", new Object[] { inicio, bienvenida, menu, logros, creditos });

        ConstruirInicio(inicio, bienvenida, menu);
        ConstruirBienvenida(bienvenida, menu);
        ConstruirMenuPrincipal(menu, bienvenida, logros, creditos);
        ConstruirLogros(logros);
        ConstruirCreditos(creditos);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), RutaMenu);
    }

    // ---------- Escena Revista ----------

    private static void ConstruirEscenaRevista()
    {
        EscenaNueva();
        var luz = new GameObject("Luz Direccional").AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.intensity = 1.3f;
        luz.shadows = LightShadows.Soft;
        luz.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        Selection.activeObject = null;
        EditorApplication.ExecuteMenuItem("GameObject/Vuforia Engine/AR Camera");
        // Diez páginas con sello AR y, al final, el marcador secreto de la contraportada (easter egg de la copa).
        var targets = new ImageTargetBehaviour[Revista.TotalTargets + 1];
        var manejadores = new DefaultObserverEventHandler[targets.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            string imagen = i < Revista.TotalTargets ? Revista.Modelos[i].id : Revista.TargetSecreto;
            targets[i] = CrearTarget(imagen, i);
            manejadores[i] = targets[i].GetComponent<DefaultObserverEventHandler>();
        }

        Camera camaraAR = Object.FindAnyObjectByType<VuforiaBehaviour>().GetComponent<Camera>();
        camaraAR.backgroundColor = nocturno;
        camaraAR.clearFlags = CameraClearFlags.SolidColor;

        // Un solo modelo AR: la pantalla de cámara lo pasa a la página que se detecte.
        // La revista se ve en la pantalla de la compu: el modelo sale abajo de la página y hacia
        // afuera, parado sobre el teclado (la pantalla está inclinada unos 15° hacia atrás).
        ControladorModelo modeloTarget = CrearModelo("Modelo", targets[0].transform);
        modeloTarget.transform.localPosition = new Vector3(0f, 0.08f, -0.12f);
        modeloTarget.transform.localRotation = Quaternion.Euler(75f, 0f, 0f);
        ControladorModelo modeloSimulado = CrearModelo("ModeloSimulado", camaraAR.transform);
        modeloSimulado.transform.localPosition = new Vector3(0f, 0.01f, 0.6f);
        modeloSimulado.transform.localRotation = Quaternion.Euler(-16f, 0f, 0f);
        modeloSimulado.gameObject.SetActive(false);

        GameObject escenario = CrearEscenario(out ControladorModelo modeloVisor);
        QuitarOyentes();

        navegador = CrearNavegador(Escenas.Menu, Escenas.PantallaMenu);
        Transform contenedor = CrearLienzo();
        var portada = NuevaPantalla<PantallaRevista>("PantallaRevista", contenedor);
        var camara = NuevaPantalla<PantallaCamara>("PantallaCamara", contenedor);
        var galeria = NuevaPantalla<PantallaGaleria>("PantallaGaleria", contenedor);
        var visor = NuevaPantalla<PantallaVisor>("PantallaVisor", contenedor);
        var instrucciones = NuevaPantalla<PantallaLista>("PantallaComoUsar", contenedor);

        Asignar(navegador, "inicial", portada);
        Asignar(navegador, "menu", portada);
        AsignarLista(navegador, "pantallas", new Object[] { portada, camara, galeria, visor, instrucciones });

        ConstruirPortadaRevista(portada, camara, galeria, instrucciones);
        ConstruirInstrucciones(instrucciones, camara);
        ConstruirCamara(camara, modeloTarget, modeloSimulado, manejadores);
        ConstruirGaleria(galeria, visor);
        ConstruirVisor(visor, modeloVisor, escenario);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), rutaRevista);
    }

    // ---------- Escena Examen ----------

    private static void ConstruirEscenaExamen()
    {
        EscenaNueva();
        CamaraDeFondo();
        navegador = CrearNavegador(Escenas.Revista, "");
        Transform contenedor = CrearLienzo();
        var examen = NuevaPantalla<PantallaExamen>("PantallaExamen", contenedor);
        var resultado = NuevaPantalla<PantallaResultado>("PantallaResultado", contenedor);

        Asignar(navegador, "inicial", examen);
        Asignar(navegador, "menu", examen);
        AsignarLista(navegador, "pantallas", new Object[] { examen, resultado });

        ConstruirExamen(examen, resultado);
        ConstruirResultado(resultado, examen);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), rutaExamen);
    }

    // ---------- Global (DontDestroyOnLoad) ----------

    private static void ConstruirGlobal()
    {
        EscenaNueva();
        var raizGlobal = new GameObject("Global");
        var global = raizGlobal.AddComponent<Global>();
        raizGlobal.AddComponent<AudioListener>();

        var efectos = new GameObject("Efectos");
        efectos.transform.SetParent(raizGlobal.transform, false);
        var fuenteEfectos = efectos.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false;
        fuenteEfectos.spatialBlend = 0f;
        var sonidos = efectos.AddComponent<Sonidos>();
        Asignar(sonidos, "clic", Cargar<AudioClip>("Audio/clic.wav"));
        Asignar(sonidos, "deslizar", Cargar<AudioClip>("Audio/deslizar.wav"));
        Asignar(sonidos, "encontrado", Cargar<AudioClip>("Audio/encontrado.wav"));
        Asignar(sonidos, "logro", Cargar<AudioClip>("Audio/logro.wav"));
        Asignar(sonidos, "error", Cargar<AudioClip>("Audio/error.wav"));
        Asignar(sonidos, "claxon", Cargar<AudioClip>("Audio/claxon.wav"));

        var musica = new GameObject("Musica");
        musica.transform.SetParent(raizGlobal.transform, false);
        var fuenteMusica = musica.AddComponent<AudioSource>();
        fuenteMusica.clip = Cargar<AudioClip>("Audio/musica.wav");
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.spatialBlend = 0f;
        fuenteMusica.priority = 0;
        musica.AddComponent<Musica>();

        var eventos = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventos.transform.SetParent(raizGlobal.transform, false);

        var lienzo = new GameObject("Lienzo", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        lienzo.transform.SetParent(raizGlobal.transform, false);
        var canvas = lienzo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        Escalador(lienzo.GetComponent<CanvasScaler>());

        PanelAjustes ajustes = ConstruirAjustes(lienzo.transform);
        Dialogo dialogo = ConstruirDialogo(lienzo.transform);
        ConstruirAviso(lienzo.transform);
        CanvasGroup fundido = ConstruirFundido(lienzo.transform);

        Asignar(global, "ajustes", ajustes);
        Asignar(global, "dialogo", dialogo);
        Asignar(global, "fundido", fundido);

        PrefabUtility.SaveAsPrefabAsset(raizGlobal, rutaGlobal);
        Object.DestroyImmediate(raizGlobal);
    }

    // ---------- Piezas de escena ----------

    private static void EscenaNueva()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.72f);
        RenderSettings.skybox = null;
    }

    // Menú y examen no tienen 3D: una cámara que solo limpia la pantalla detrás de la interfaz.
    private static void CamaraDeFondo()
    {
        var camara = new GameObject("Camara").AddComponent<Camera>();
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = nocturno;
        camara.cullingMask = 0;
        camara.orthographic = true;
    }

    // El oído vive en Global; las cámaras de Vuforia y del visor traen el suyo.
    private static void QuitarOyentes()
    {
        foreach (AudioListener oyente in Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).ToArray())
        {
            Object.DestroyImmediate(oyente);
        }
    }

    private static Navegador CrearNavegador(string escenaAnterior, string pantallaAnterior)
    {
        var componente = new GameObject("Navegador").AddComponent<Navegador>();
        var serializado = new SerializedObject(componente);
        serializado.FindProperty("escenaAnterior").stringValue = escenaAnterior;
        serializado.FindProperty("pantallaAnterior").stringValue = pantallaAnterior;
        serializado.ApplyModifiedPropertiesWithoutUndo();
        return componente;
    }

    private static Transform CrearLienzo()
    {
        var objetoCanvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        objetoCanvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        Escalador(objetoCanvas.GetComponent<CanvasScaler>());
        RectTransform contenedor = Nuevo("Pantallas", objetoCanvas.transform);
        Estirar(contenedor);
        return contenedor;
    }

    private static void Escalador(CanvasScaler escalador)
    {
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1080f, 1920f);
        escalador.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    // Botón de otra escena (y pantalla).
    private static void IrA(Button boton, string escena, string pantalla = "")
    {
        var componente = boton.gameObject.AddComponent<IrAEscena>();
        var serializado = new SerializedObject(componente);
        serializado.FindProperty("escena").stringValue = escena;
        serializado.FindProperty("pantalla").stringValue = pantalla;
        serializado.ApplyModifiedPropertiesWithoutUndo();
        UnityEventTools.AddPersistentListener(boton.onClick, componente.Ir);
    }
}
