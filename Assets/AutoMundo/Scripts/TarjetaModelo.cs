using System.Collections;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

// Tarjeta de la Galería: a color si ya se descubrió, en silueta y con candado si no.
public class TarjetaModelo : MonoBehaviour
{
    private const float duracionSacudida = 0.32f;

    private static readonly Color tintaSilueta = new Color32(0x87, 0x99, 0xB4, 0xFF);

    [SerializeField] private int indice;
    [SerializeField] private PantallaGaleria galeria;
    [SerializeField] private Image dibujo;
    [SerializeField] private Sprite spriteColor;
    [SerializeField] private Sprite spriteSilueta;
    [SerializeField] private TMP_Text nombre;
    [SerializeField] private TMP_Text pista;
    [SerializeField] private Image estado;
    [SerializeField] private Sprite spriteAbierto;
    [SerializeField] private Sprite spriteCerrado;

    private Vector2 posicionDibujo;

    public void Refrescar()
    {
        Revista.Modelo datos = Revista.Modelos[indice];
        bool abierto = Progreso.Desbloqueado(indice);
        posicionDibujo = dibujo.rectTransform.anchoredPosition;
        dibujo.sprite = abierto ? spriteColor : spriteSilueta;
        dibujo.color = abierto ? Color.white : tintaSilueta;
        estado.sprite = abierto ? spriteAbierto : spriteCerrado;
        nombre.text = datos.nombre;
        pista.text = abierto ? datos.pagina : PistaBloqueada(datos);
    }

    public void Tocar()
    {
        if (Progreso.Desbloqueado(indice))
        {
            galeria.Abrir(indice);
        }
        else
        {
            Sonidos.Instancia.Error();
            StopAllCoroutines();
            StartCoroutine(Sacudir());
        }
    }

    private static string PistaBloqueada(Revista.Modelo datos)
    {
        return "Escanea " + datos.pagina;
    }

    private IEnumerator Sacudir()
    {
        for (float t = 0f; t < duracionSacudida; t += Time.unscaledDeltaTime)
        {
            float fuerza = 1f - t / duracionSacudida;
            dibujo.rectTransform.anchoredPosition = posicionDibujo + Vector2.right * Mathf.Sin(t * 60f) * 14f * fuerza;
            yield return null;
        }
        dibujo.rectTransform.anchoredPosition = posicionDibujo;
    }
}
