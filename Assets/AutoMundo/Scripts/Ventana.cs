using System.Collections;
using UnityEngine;

// Ventana flotante sobre cualquier pantalla (Configuración y diálogos): aparece con un fundido.
[RequireComponent(typeof(CanvasGroup))]
public class Ventana : MonoBehaviour
{
    private const float duracion = 0.18f;

    [SerializeField] private RectTransform tarjeta;

    public bool Abierto => gameObject.activeSelf;

    protected void Mostrar()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(Animar(0f, 1f, false));
    }

    protected void Ocultar()
    {
        if (!Abierto)
        {
            return;
        }
        StopAllCoroutines();
        StartCoroutine(Animar(1f, 0f, true));
    }

    private IEnumerator Animar(float desde, float hasta, bool apagarAlFinal)
    {
        var grupo = GetComponent<CanvasGroup>();
        grupo.blocksRaycasts = !apagarAlFinal;
        for (float t = 0f; t < duracion; t += Time.unscaledDeltaTime)
        {
            Colocar(grupo, Mathf.Lerp(desde, hasta, t / duracion));
            yield return null;
        }
        Colocar(grupo, hasta);
        if (apagarAlFinal)
        {
            gameObject.SetActive(false);
        }
    }

    private void Colocar(CanvasGroup grupo, float avance)
    {
        grupo.alpha = avance;
        float escala = Mathf.Lerp(0.94f, 1f, avance);
        tarjeta.localScale = new Vector3(escala, escala, 1f);
    }
}
