using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Proyecto de Xcode para el iPhone (las tres escenas de Build Settings), en Builds/iOS.
// Sin abrir Unity: Unity -batchmode -projectPath . -executeMethod GenerarIos.GenerarYSalir -logFile Logs/ios.log
// Después: .tools/instalar_iphone.sh (compila, firma, instala y abre la app en el iPhone).
public static class GenerarIos
{
    public const string Ruta = "Builds/iOS";

    [MenuItem("Tools/AutoMundo AR/5. Generar proyecto de iOS")]
    public static void Generar()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
        }
        var opciones = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray(),
            locationPathName = Ruta,
            target = BuildTarget.iOS,
            options = BuildOptions.None,
        };
        BuildReport reporte = BuildPipeline.BuildPlayer(opciones);
        Debug.Log("IOS " + reporte.summary.result + " · " + reporte.summary.totalErrors + " errores · " + Path.GetFullPath(Ruta));
        if (reporte.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception("No se generó el proyecto de iOS: " + reporte.summary.result);
        }
    }

    public static void GenerarYSalir()
    {
        int codigo = 0;
        try
        {
            // Vuelve a preparar los recursos (targets nuevos, ajustes de iOS) y a armar las escenas,
            // para que entren los cambios de Docs/creditos.json.
            ConstructorAutoMundo.Preparar();
            ConstructorAutoMundo.Construir();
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
