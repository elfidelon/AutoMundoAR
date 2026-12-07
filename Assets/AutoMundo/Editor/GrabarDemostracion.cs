using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Graba la demostración (Demostracion.cs) en Play Mode: cuadros para el video, fotos y pruebas en Docs/Video.
// Hace dos pasadas: la experiencia completa desde cero y, al «volver a abrir» la app, la revisión de lo guardado.
// Mientras graba, la cámara AR no enciende Vuforia (PantallaCamara.SinCamaraEnEditor): nunca se prende la webcam de la Mac.
// Sin abrir Unity: Unity -batchmode -projectPath . -executeMethod GrabarDemostracion.GrabarYSalir
[InitializeOnLoad]
public static class GrabarDemostracion
{
    private const string claveSalir = "AutoMundoDemoSalir";

    static GrabarDemostracion()
    {
        EditorApplication.playModeStateChanged += AlCambiar;
    }

    [MenuItem("Tools/AutoMundo AR/6. Grabar demostración")]
    public static void Grabar()
    {
        string carpeta = Path.GetFullPath("Docs/Video");
        foreach (string sub in new[] { "cuadros", "fotos" })
        {
            string ruta = Path.Combine(carpeta, sub);
            if (Directory.Exists(ruta))
            {
                Directory.Delete(ruta, true);
            }
        }
        Directory.CreateDirectory(carpeta);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SessionState.SetBool(Demostracion.Clave, true);
        SessionState.SetString(Demostracion.ClaveCarpeta, carpeta);
        SessionState.SetInt(Demostracion.ClaveFase, 1);
        EditorSceneManager.OpenScene(ConstructorAutoMundo.RutaMenu);
        EditorApplication.EnterPlaymode();
    }

    public static void GrabarYSalir()
    {
        SessionState.SetBool(claveSalir, true);
        Grabar();
    }

    private static void AlCambiar(PlayModeStateChange estado)
    {
        if (estado != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Demostracion.Clave, false))
        {
            return;
        }
        if (SessionState.GetInt(Demostracion.ClaveFase, 1) == 1)
        {
            // Segunda pasada: la app se «cierra» y se vuelve a abrir sin borrar PlayerPrefs.
            SessionState.SetInt(Demostracion.ClaveFase, 2);
            EditorApplication.delayCall += EditorApplication.EnterPlaymode;
            return;
        }
        SessionState.EraseBool(Demostracion.Clave);
        EditorSceneManager.OpenScene(ConstructorAutoMundo.RutaMenu);
        if (SessionState.GetBool(claveSalir, false))
        {
            SessionState.EraseBool(claveSalir);
            EditorApplication.Exit(0);
        }
    }
}
