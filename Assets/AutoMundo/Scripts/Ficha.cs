using System.Collections;
using TMPro;
using UnityEngine;

// Hoja inferior con los datos del modelo.
public class Ficha : MonoBehaviour
{
    private const float duracion = 0.28f;

    [SerializeField] private RectTransform hoja;
    [SerializeField] private CanvasGroup velo;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text pagina;
    [SerializeField] private TMP_Text descripcion;
    [SerializeField] private TMP_Text[] valores;
    [SerializeField] private TMP_Text[] etiquetas;

    public bool Abierta => gameObject.activeSelf;

    public void Abrir(int modelo)
    {
        Revista.Modelo datos = Revista.Modelos[modelo];
        titulo.text = datos.nombre.ToUpperInvariant();
        pagina.text = "Página: " + datos.pagina;
        descripcion.text = datos.texto;
        for (int i = 0; i < valores.Length; i++)
        {
            valores[i].text = datos.datos[i].valor;
            etiquetas[i].text = datos.datos[i].etiqueta;
        }
        gameObject.SetActive(true);
        Sonidos.Instancia.Deslizar();
        Logros.LeerFicha(modelo);
        StopAllCoroutines();
        StartCoroutine(Mover(0f, 1f, false));
    }

    public void Cerrar()
    {
        if (Abierta)
        {
            StopAllCoroutines();
            StartCoroutine(Mover(1f, 0f, true));
        }
    }

    private IEnumerator Mover(float desde, float hasta, bool apagarAlFinal)
    {
        for (float t = 0f; t < duracion; t += Time.unscaledDeltaTime)
        {
            float avance = 1f - Mathf.Pow(1f - t / duracion, 3f);
            Colocar(Mathf.Lerp(desde, hasta, avance));
            yield return null;
        }
        Colocar(hasta);
        if (apagarAlFinal)
        {
            gameObject.SetActive(false);
        }
    }

    private void Colocar(float abierto)
    {
        velo.alpha = abierto;
        hoja.anchoredPosition = new Vector2(0f, -hoja.rect.height * (1f - abierto));
    }
}
