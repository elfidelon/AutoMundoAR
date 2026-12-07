using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Fotos de cada pantalla de las tres escenas (y de la Configuración y el diálogo) en Docs/Capturas,
// para revisar el diseño o usarlas en la presentación. No cambia las escenas.
// Sin abrir Unity: Unity -batchmode -projectPath . -executeMethod CapturasUI.CapturarYSalir
public static class CapturasUI
{
    private const int ancho = 1080;
    private const int alto = 2340;

    [MenuItem("Tools/AutoMundo AR/4. Capturas de las pantallas")]
    public static void Capturar()
    {
        string salida = Path.GetFullPath("Docs/Capturas");
        Directory.CreateDirectory(salida);
        foreach (string escena in new[] { Escenas.Menu, Escenas.Revista, Escenas.Examen })
        {
            EditorSceneManager.OpenScene("Assets/AutoMundo/Escenas/" + escena + ".unity");
            Camera camara = NuevaCamara();
            Canvas lienzo = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include).First(c => c.name == "Canvas");
            Preparar(lienzo, camara, 0);
            Pantalla[] pantallas = lienzo.GetComponentsInChildren<Pantalla>(true);
            foreach (Pantalla pantalla in pantallas)
            {
                foreach (Pantalla otra in pantallas)
                {
                    otra.gameObject.SetActive(otra == pantalla);
                }
                pantalla.GetComponent<CanvasGroup>().alpha = 1f;
                Foto(camara, lienzo, Path.Combine(salida, escena + "_" + pantalla.name + ".png"));
            }

            // Ventanas de Global encima del menú principal.
            if (escena == Escenas.Menu)
            {
                foreach (Pantalla otra in pantallas)
                {
                    otra.gameObject.SetActive(otra.name == Escenas.PantallaMenu);
                }
                var global = (GameObject)PrefabUtility.InstantiatePrefab(Resources.Load<GameObject>("Global"));
                Canvas lienzoGlobal = global.GetComponentInChildren<Canvas>(true);
                Preparar(lienzoGlobal, camara, 10);
                foreach (string ventana in new[] { "Configuracion", "Dialogo" })
                {
                    foreach (Transform hijo in lienzoGlobal.transform)
                    {
                        if (hijo.name == "Configuracion" || hijo.name == "Dialogo")
                        {
                            hijo.gameObject.SetActive(hijo.name == ventana);
                            hijo.GetComponent<CanvasGroup>().alpha = 1f;
                        }
                    }
                    Foto(camara, lienzo, Path.Combine(salida, "Global_" + ventana + ".png"), lienzoGlobal);
                }
            }
        }
        EditorSceneManager.OpenScene(ConstructorAutoMundo.RutaMenu);
    }

    // Unity -batchmode ... -executeMethod CapturasUI.CapturarYSalir
    public static void CapturarYSalir()
    {
        int codigo = 0;
        try
        {
            ImportarPiezas.Vistas(Path.GetFullPath("Logs/VistasPiezas"));
            Capturar();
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

    private static Camera NuevaCamara()
    {
        var camara = new GameObject("CamaraCaptura").AddComponent<Camera>();
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = new Color32(0x07, 0x1B, 0x3F, 0xFF);
        camara.orthographic = true;
        camara.nearClipPlane = 0.01f;
        camara.farClipPlane = 100f;
        camara.targetTexture = new RenderTexture(ancho, alto, 24, RenderTextureFormat.ARGB32);
        return camara;
    }

    private static void Preparar(Canvas lienzo, Camera camara, int orden)
    {
        lienzo.renderMode = RenderMode.ScreenSpaceCamera;
        lienzo.worldCamera = camara;
        lienzo.planeDistance = 10f - orden * 0.5f;
        lienzo.sortingOrder = orden;
    }

    private static void Foto(Camera camara, Canvas lienzo, string archivo, Canvas extra = null)
    {
        foreach (Canvas c in new[] { lienzo, extra }.Where(c => c != null))
        {
            var escalador = c.GetComponent<CanvasScaler>();
            typeof(CanvasScaler).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(escalador, null);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform);
            foreach (RectTransform contenido in c.GetComponentsInChildren<ScrollRect>(true).Select(s => s.content))
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contenido);
            }
            Canvas.ForceUpdateCanvases();
        }
        camara.Render();
        RenderTexture.active = camara.targetTexture;
        var imagen = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
        imagen.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
        imagen.Apply();
        File.WriteAllBytes(archivo, imagen.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(imagen);
    }
}
