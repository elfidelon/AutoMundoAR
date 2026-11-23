using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using Vuforia;

// Genera la escena de AutoMundo AR: Tools > AutoMundo AR.
public static partial class ConstructorAutoMundo
{
    private const string raiz = "Assets/AutoMundo/";
    private const string rutaEscena = raiz + "Escenas/AutoMundoAR.unity";
    private const string identificador = "com.lasallebajio.automundoar";
    private const string glifos = " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:;!¡?¿()/+-·…%'\"ÁÉÍÓÚÜÑáéíóúüñ";
    private const float largoModelo = 0.16f;
    private const float giroModelo = -125f;

    [MenuItem("Tools/AutoMundo AR/1. Preparar assets")]
    public static void Preparar()
    {
        if (!AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
        {
            TMP_PackageResourceImporter.ImportResources(true, false, false);
        }
        ConfigurarImportacion();
        ConfigurarProyecto();
        foreach (string fuente in new[] { "BarlowCondensed-BoldItalic", "Barlow-Regular", "Barlow-Medium", "Barlow-SemiBold" })
        {
            CrearFuente(fuente);
        }
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/AutoMundo AR/2. Construir escena")]
    public static void Construir()
    {
        CargarRecursos();
        if (!AssetDatabase.IsValidFolder(raiz + "Materiales"))
        {
            AssetDatabase.CreateFolder(raiz.TrimEnd('/'), "Materiales");
        }
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.72f);
        RenderSettings.skybox = null;

        var luz = new GameObject("Luz Direccional").AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.intensity = 1.3f;
        luz.shadows = LightShadows.Soft;
        luz.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        Selection.activeObject = null;
        EditorApplication.ExecuteMenuItem("GameObject/Vuforia Engine/AR Camera");
        var targets = new ImageTargetBehaviour[Revista.TotalTargets];
        var manejadores = new DefaultObserverEventHandler[Revista.TotalTargets];
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i] = CrearTarget(Revista.Modelos[i].id, i);
            manejadores[i] = targets[i].GetComponent<DefaultObserverEventHandler>();
        }

        Camera camaraAR = Object.FindAnyObjectByType<VuforiaBehaviour>().GetComponent<Camera>();
        camaraAR.backgroundColor = nocturno;
        camaraAR.clearFlags = CameraClearFlags.SolidColor;

        // Un solo modelo AR: la pantalla de cámara lo pasa a la página que se detecte.
        ControladorModelo modeloTarget = CrearModelo("Modelo", targets[0].transform);
        ControladorModelo modeloSimulado = CrearModelo("ModeloSimulado", camaraAR.transform);
        modeloSimulado.transform.localPosition = new Vector3(0f, 0.01f, 0.6f);
        modeloSimulado.transform.localRotation = Quaternion.Euler(-16f, 0f, 0f);
        modeloSimulado.gameObject.SetActive(false);

        GameObject escenario = CrearEscenario(out ControladorModelo modeloVisor);

        var objetoApp = new GameObject("ControladorApp");
        navegador = objetoApp.AddComponent<Navegador>();
        var fuenteAudio = objetoApp.AddComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        fuenteAudio.spatialBlend = 0f;
        var sonidos = objetoApp.AddComponent<Sonidos>();
        Asignar(sonidos, "clic", Cargar<AudioClip>("Audio/clic.wav"));
        Asignar(sonidos, "deslizar", Cargar<AudioClip>("Audio/deslizar.wav"));
        Asignar(sonidos, "encontrado", Cargar<AudioClip>("Audio/encontrado.wav"));
        Asignar(sonidos, "logro", Cargar<AudioClip>("Audio/logro.wav"));
        Asignar(sonidos, "error", Cargar<AudioClip>("Audio/error.wav"));
        Asignar(sonidos, "claxon", Cargar<AudioClip>("Audio/claxon.wav"));
        if (Object.FindAnyObjectByType<AudioListener>() == null)
        {
            objetoApp.AddComponent<AudioListener>();
        }

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        ConstruirUI(modeloTarget, modeloSimulado, modeloVisor, escenario, manejadores);

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), rutaEscena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(rutaEscena, true) };
        AssetDatabase.SaveAssets();
    }

    private static void ConfigurarImportacion()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { raiz + "Sprites" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
            string nombre = System.IO.Path.GetFileNameWithoutExtension(ruta);
            bool esIcono = nombre.StartsWith("icono_");
            importador.textureType = esIcono ? TextureImporterType.Default : TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.mipmapEnabled = false;
            importador.alphaIsTransparency = true;
            importador.wrapMode = TextureWrapMode.Clamp;
            importador.maxTextureSize = 2048;
            importador.textureCompression = ruta.Contains("/UI/") || ruta.Contains("/Iconos/")
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.CompressedHQ;
            var ajustes = new TextureImporterSettings();
            importador.ReadTextureSettings(ajustes);
            ajustes.spriteMeshType = SpriteMeshType.FullRect;
            importador.SetTextureSettings(ajustes);
            importador.spriteBorder = nombre switch
            {
                "ui_r24" => Vector4.one * 24f,
                "ui_r40" or "ui_r40_contorno" => Vector4.one * 40f,
                "ui_pildora" => Vector4.one * 64f,
                "ui_sombra" => Vector4.one * 56f,
                "ui_hoja" => new Vector4(56f, 0f, 56f, 56f),
                _ => Vector4.zero,
            };
            importador.SaveAndReimport();
        }

        // Targets: legibles para Vuforia y sin reescalar a potencia de 2, para conservar la proporción 3:2.
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { raiz + "ImageTargets" }))
        {
            var importador = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            importador.textureType = TextureImporterType.Default;
            importador.isReadable = true;
            importador.npotScale = TextureImporterNPOTScale.None;
            importador.mipmapEnabled = false;
            importador.maxTextureSize = 2048;
            importador.textureCompression = TextureImporterCompression.Uncompressed;
            importador.SaveAndReimport();
        }

        var modelo = (ModelImporter)AssetImporter.GetAtPath(raiz + "Modelo/Carro.fbx");
        modelo.animationType = ModelImporterAnimationType.None;
        modelo.importAnimation = false;
        modelo.SaveAndReimport();
    }

    private static void ConfigurarProyecto()
    {
        PlayerSettings.companyName = "La Salle Bajio";
        PlayerSettings.productName = "AutoMundo AR";
        PlayerSettings.bundleVersion = "0.2";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, identificador);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.renderOutsideSafeArea = true;
        PlayerSettings.Android.startInFullscreen = true;
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { Cargar<Texture2D>("Sprites/Logo/icono_app.png") }, IconKind.Any);

        // iOS: mismo identificador, vertical y con el permiso de cámara que pide Vuforia.
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, identificador);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.iOS.buildNumber = "2";
        PlayerSettings.iOS.targetOSVersionString = "15.0";
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
        PlayerSettings.iOS.requiresFullScreen = true;
        PlayerSettings.iOS.cameraUsageDescription = "AutoMundo AR usa la cámara para mostrar los autos sobre las páginas de la revista.";
        PlayerSettings.iOS.appleEnableAutomaticSigning = true;
    }

    // Para regenerar sin abrir el editor:
    // Unity -batchmode -projectPath . -executeMethod ConstructorAutoMundo.ConstruirTodo -logFile -
    public static void ConstruirTodo()
    {
        int codigo = 0;
        try
        {
            Preparar();
            Construir();
        }
        catch (System.Exception error)
        {
            Debug.LogException(error);
            codigo = 1;
        }
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(codigo);
        }
    }

    private static void CrearFuente(string archivo)
    {
        string ruta = raiz + "Fuentes/" + archivo + " SDF.asset";
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ruta) != null)
        {
            return;
        }
        Selection.activeObject = Cargar<Font>("Fuentes/" + archivo + ".ttf");
        EditorApplication.ExecuteMenuItem("Assets/Create/TextMeshPro/Font Asset/SDF");
        Selection.activeObject = null;
        var fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ruta);
        fuente.TryAddCharacters(glifos);
        EditorUtility.SetDirty(fuente);
    }

    // Un Image Target por página temática de la revista. Las imágenes vienen de Docs/Revista/targets
    // y se imprimen a 18 cm de ancho. Quedan en fila solo para verlos separados en el editor.
    private static ImageTargetBehaviour CrearTarget(string id, int indice)
    {
        var antes = new HashSet<ImageTargetBehaviour>(Object.FindObjectsByType<ImageTargetBehaviour>());
        Selection.activeObject = null;
        EditorApplication.ExecuteMenuItem("GameObject/Vuforia Engine/Image Target");
        ImageTargetBehaviour target = Object.FindObjectsByType<ImageTargetBehaviour>().First(t => !antes.Contains(t));
        target.transform.SetParent(null);
        target.transform.position = new Vector3(indice * 0.25f, 0f, 0f);
        ConfigurarTarget(target, id);
        var manejador = target.GetComponent<DefaultObserverEventHandler>();
        if (manejador == null)
        {
            manejador = target.gameObject.AddComponent<DefaultObserverEventHandler>();
        }
        manejador.StatusFilter = DefaultObserverEventHandler.TrackingStatusFilter.Tracked_ExtendedTracked;
        return target;
    }

    private static void ConfigurarTarget(ImageTargetBehaviour target, string id)
    {
        Texture2D imagen = Cargar<Texture2D>("ImageTargets/" + id + ".jpg");
        const float ancho = 0.18f;
        float proporcion = (float)imagen.height / imagen.width;
        target.gameObject.name = "Target_" + id;

        var serializado = new SerializedObject(target);
        serializado.FindProperty("mImageTargetType").intValue = 3;
        serializado.FindProperty("mRuntimeTexture").objectReferenceValue = imagen;
        serializado.FindProperty("mTrackableName").stringValue = id;
        serializado.FindProperty("mDataSetPath").stringValue = "";
        serializado.FindProperty("mAspectRatio").floatValue = proporcion;
        serializado.FindProperty("mWidth").floatValue = ancho;
        serializado.FindProperty("mHeight").floatValue = ancho * proporcion;
        serializado.FindProperty("mInitializedInEditor").boolValue = true;
        serializado.ApplyModifiedPropertiesWithoutUndo();

        Component vistaPrevia = target.GetComponents<Component>()
            .FirstOrDefault(componente => componente.GetType().Name == "ImageTargetPreview");
        if (vistaPrevia != null)
        {
            var previaSerializada = new SerializedObject(vistaPrevia);
            previaSerializada.FindProperty("mTargetName").stringValue = id;
            previaSerializada.FindProperty("mDatasetName").stringValue = "";
            previaSerializada.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    // Jerarquía: Modelo (ControladorModelo) > Giro > Escala > Salto > Auto, y Escala > SombraPiso.
    private static ControladorModelo CrearModelo(string nombre, Transform padre)
    {
        Transform raizModelo = NuevoNodo(nombre, null);
        Transform nodoGiro = NuevoNodo("Giro", raizModelo);
        Transform nodoEscala = NuevoNodo("Escala", nodoGiro);
        Transform nodoSalto = NuevoNodo("Salto", nodoEscala);
        Transform nodoAuto = NuevoNodo("Auto", nodoSalto);
        var auto = (GameObject)PrefabUtility.InstantiatePrefab(Cargar<GameObject>("Modelo/Carro.fbx"));
        auto.transform.SetParent(nodoAuto, false);

        Renderer[] piezas = auto.GetComponentsInChildren<Renderer>();
        Bounds limites = piezas[0].bounds;
        foreach (Renderer pieza in piezas)
        {
            limites.Encapsulate(pieza.bounds);
        }
        auto.transform.localPosition = new Vector3(-limites.center.x, -limites.min.y, -limites.center.z);
        float largo = Mathf.Max(limites.size.x, limites.size.z);
        float ancho = Mathf.Min(limites.size.x, limites.size.z);
        float escala = largoModelo / largo;
        nodoAuto.localScale = Vector3.one * escala;
        nodoAuto.localRotation = Quaternion.Euler(0f, giroModelo, 0f);

        var sombra = GameObject.CreatePrimitive(PrimitiveType.Quad);
        sombra.name = "SombraPiso";
        Object.DestroyImmediate(sombra.GetComponent<Collider>());
        sombra.transform.SetParent(nodoEscala, false);
        sombra.transform.localPosition = new Vector3(0f, 0.001f, 0f);
        bool largoEnX = limites.size.x >= limites.size.z;
        sombra.transform.localRotation = Quaternion.Euler(90f, giroModelo + (largoEnX ? 0f : 90f), 0f);
        sombra.transform.localScale = new Vector3(largo * escala * 1.2f, ancho * escala * 1.5f, 1f);
        var rendererSombra = sombra.GetComponent<MeshRenderer>();
        rendererSombra.sharedMaterial = CrearMaterialSombra();
        rendererSombra.shadowCastingMode = ShadowCastingMode.Off;

        var motor = raizModelo.gameObject.AddComponent<AudioSource>();
        motor.clip = Cargar<AudioClip>("Audio/motor.wav");
        motor.loop = true;
        motor.playOnAwake = false;
        motor.spatialBlend = 0f;

        var controlador = raizModelo.gameObject.AddComponent<ControladorModelo>();
        Material carroceria = piezas.SelectMany(p => p.sharedMaterials).First(m => m != null && m.name == "Carroceria");
        Asignar(controlador, "nodoGiro", nodoGiro);
        Asignar(controlador, "nodoEscala", nodoEscala);
        Asignar(controlador, "nodoSalto", nodoSalto);
        AsignarLista(controlador, "carroceria", piezas.Where(p => p.sharedMaterials.Contains(carroceria)).ToArray<Object>());
        AsignarColor(controlador, "colorOriginal", rojo);
        Asignar(controlador, "motor", motor);

        raizModelo.SetParent(padre, false);
        return controlador;
    }

    private static GameObject CrearEscenario(out ControladorModelo modelo)
    {
        var escenario = new GameObject("EscenarioVisor");
        escenario.transform.position = new Vector3(0f, -20f, 0f);

        var camara = new GameObject("CamaraVisor").AddComponent<Camera>();
        camara.transform.SetParent(escenario.transform, false);
        camara.transform.localPosition = new Vector3(0f, 0.17f, -0.82f);
        camara.transform.localRotation = Quaternion.Euler(9f, 0f, 0f);
        camara.fieldOfView = 30f;
        camara.nearClipPlane = 0.02f;
        camara.farClipPlane = 5f;
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = nocturno;
        camara.depth = 5f;

        var base3D = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        base3D.name = "Plataforma";
        Object.DestroyImmediate(base3D.GetComponent<Collider>());
        base3D.transform.SetParent(escenario.transform, false);
        base3D.transform.localPosition = new Vector3(0f, -0.004f, 0f);
        base3D.transform.localScale = new Vector3(0.3f, 0.004f, 0.3f);
        base3D.GetComponent<MeshRenderer>().sharedMaterial = CrearMaterialPlataforma();

        modelo = CrearModelo("ModeloVisor", escenario.transform);
        escenario.SetActive(false);
        return escenario;
    }

    private static Transform NuevoNodo(string nombre, Transform padre)
    {
        var nodo = new GameObject(nombre).transform;
        nodo.SetParent(padre, false);
        return nodo;
    }

    private static Material CrearMaterialPlataforma()
    {
        string ruta = raiz + "Materiales/Plataforma.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(GraphicsSettings.currentRenderPipeline.defaultMaterial);
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetColor("_BaseColor", marino);
        material.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material CrearMaterialSombra()
    {
        string ruta = raiz + "Materiales/Sombra.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetTexture("_BaseMap", Cargar<Texture2D>("Modelo/sombra_suelo.png"));
        material.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.8f));
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }
}
