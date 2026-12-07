using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// APK de entrega para Android (las tres escenas de Build Settings).
// Sin abrir Unity: Unity -batchmode -projectPath . -executeMethod GenerarApk.GenerarYSalir -logFile Logs/apk.log
public static class GenerarApk
{
    public const string Ruta = "Builds/Android/AutoMundoAR.apk";

    [MenuItem("Tools/AutoMundo AR/6. Generar APK de Android")]
    public static void Generar()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        EditorUserBuildSettings.buildAppBundle = false;
        // Vuforia 11 pide Android 10 (API 29) o más.
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        Directory.CreateDirectory(Path.GetDirectoryName(Ruta));
        var opciones = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray(),
            locationPathName = Ruta,
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };
        BuildReport reporte = BuildPipeline.BuildPlayer(opciones);
        Debug.Log("APK " + reporte.summary.result + " · " + reporte.summary.totalSize / (1024 * 1024) + " MB · " +
                  reporte.summary.totalErrors + " errores · " + Path.GetFullPath(Ruta));
        if (reporte.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception("No se generó el APK: " + reporte.summary.result);
        }
    }

    public static void GenerarYSalir()
    {
        int codigo = 0;
        try
        {
            Generar();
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
}
