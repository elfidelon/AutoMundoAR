using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Pantalla de arranque del iPhone: Unity deja una imagen gris de 1 × 1 que el storyboard estira.
// Después de cada build de iOS se cambia por el fondo marino del ícono con el logo blanco al centro,
// para que la app abra con los mismos colores que su primera pantalla.
public class PantallaArranqueIos : IPostprocessBuildWithReport
{
    private static readonly Color fondo = new Color32(0x07, 0x1B, 0x3F, 0xFF);
    private const string logo = "Assets/AutoMundo/Sprites/Logo/logo_blanco.png";

    public int callbackOrder => 100;

    public void OnPostprocessBuild(BuildReport reporte)
    {
        if (reporte.summary.platform != BuildTarget.iOS)
        {
            return;
        }
        string carpeta = reporte.summary.outputPath;
        Guardar(Path.Combine(carpeta, "LaunchScreen-iPhonePortrait.png"), 1242, 2208);
        Guardar(Path.Combine(carpeta, "LaunchScreen-iPhoneLandscape.png"), 2208, 1242);
        Guardar(Path.Combine(carpeta, "LaunchScreen-iPad.png"), 2048, 2048);
        Debug.Log("Pantalla de arranque de iOS: marino con logo.");
    }

    private static void Guardar(string ruta, int ancho, int alto)
    {
        var lienzo = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        var pixeles = new Color[ancho * alto];
        for (int i = 0; i < pixeles.Length; i++)
        {
            pixeles[i] = fondo;
        }

        // El logo ocupa el 60 % del lado corto, centrado. El storyboard recorta los lados en pantallas altas.
        var imagen = new Texture2D(2, 2);
        imagen.LoadImage(File.ReadAllBytes(logo));
        int anchoLogo = Mathf.RoundToInt(Mathf.Min(ancho, alto) * 0.6f);
        int altoLogo = Mathf.RoundToInt(anchoLogo * (float)imagen.height / imagen.width);
        int x0 = (ancho - anchoLogo) / 2;
        int y0 = (alto - altoLogo) / 2;
        for (int y = 0; y < altoLogo; y++)
        {
            for (int x = 0; x < anchoLogo; x++)
            {
                Color color = imagen.GetPixelBilinear((x + 0.5f) / anchoLogo, (y + 0.5f) / altoLogo);
                int indice = (y0 + y) * ancho + x0 + x;
                pixeles[indice] = Color.Lerp(pixeles[indice], new Color(color.r, color.g, color.b, 1f), color.a);
            }
        }
        lienzo.SetPixels(pixeles);
        lienzo.Apply();
        File.WriteAllBytes(ruta, lienzo.EncodeToPNG());
        Object.DestroyImmediate(lienzo);
        Object.DestroyImmediate(imagen);
    }
}
