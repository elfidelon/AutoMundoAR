using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Aviso flotante al ganar puntos o insignias. Los avisos salen uno por uno.
[RequireComponent(typeof(CanvasGroup))]
public class AvisoPuntos : MonoBehaviour
{
    private const float duracionFundido = 0.2f;
    private const float duracionVisible = 1.6f;
    private const float desplazamiento = 40f;

    public static AvisoPuntos Instancia { get; private set; }

    [SerializeField] private TMP_Text etiqueta;

    private readonly Queue<string> pendientes = new Queue<string>();
    private CanvasGroup grupo;
    private RectTransform rect;
    private Vector2 posicionFinal;
    private bool mostrando;

    private void Awake()
    {
        Instancia = this;
        grupo = GetComponent<CanvasGroup>();
        rect = (RectTransform)transform;
        posicionFinal = rect.anchoredPosition;
        grupo.alpha = 0f;
    }

    public void Mostrar(string mensaje)
    {
        pendientes.Enqueue(mensaje);
        if (!mostrando)
        {
            StartCoroutine(Reproducir());
        }
    }

    private IEnumerator Reproducir()
    {
        mostrando = true;
        while (pendientes.Count > 0)
        {
            etiqueta.text = pendientes.Dequeue();
            Sonidos.Instancia.Logro();
            yield return Fundir(0f, 1f);
            yield return new WaitForSecondsRealtime(duracionVisible);
            yield return Fundir(1f, 0f);
        }
        mostrando = false;
    }

    private IEnumerator Fundir(float desde, float hasta)
    {
        for (float t = 0f; t < duracionFundido; t += Time.unscaledDeltaTime)
        {
            Colocar(Mathf.Lerp(desde, hasta, t / duracionFundido));
            yield return null;
        }
        Colocar(hasta);
    }

    private void Colocar(float alfa)
    {
        grupo.alpha = alfa;
        rect.anchoredPosition = posicionFinal + Vector2.up * desplazamiento * (1f - alfa);
    }
}
