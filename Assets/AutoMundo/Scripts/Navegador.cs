using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Cambia de pantalla con un fundido y recuerda el camino para el botón regresar y el atrás de Android.
public class Navegador : MonoBehaviour
{
    private const float duracionEntrada = 0.26f;
    private const float duracionSalida = 0.14f;
    private const float desplazamiento = 56f;

    public static Navegador Instancia { get; private set; }

    [SerializeField] private Pantalla inicial;
    [SerializeField] private Pantalla menu;
    [SerializeField] private Pantalla[] pantallas;

    private readonly Stack<Pantalla> historial = new Stack<Pantalla>();
    private Pantalla actual;
    private bool cambiando;

    private void Awake()
    {
        Instancia = this;
        Application.targetFrameRate = 60;
        Usuario.AplicarSonido();
        foreach (Pantalla pantalla in pantallas)
        {
            pantalla.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        actual = inicial;
        Colocar(actual, 1f, 0f);
        actual.gameObject.SetActive(true);
        actual.AlEntrar();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Regresar();
        }
    }

    public void Ir(Pantalla destino)
    {
        if (cambiando || destino == actual)
        {
            return;
        }
        historial.Push(actual);
        StartCoroutine(Cambiar(destino, 1f));
    }

    // Va a otra pantalla sin dejar la actual en el historial (inicio, resultado).
    public void Reemplazar(Pantalla destino)
    {
        if (!cambiando)
        {
            StartCoroutine(Cambiar(destino, 1f));
        }
    }

    public void Regresar()
    {
        if (cambiando || actual == null || actual.AlRegresar())
        {
            return;
        }
        if (historial.Count > 0)
        {
            StartCoroutine(Cambiar(historial.Pop(), -1f));
        }
    }

    public void IrAlMenu()
    {
        if (!cambiando && actual != menu)
        {
            historial.Clear();
            StartCoroutine(Cambiar(menu, -1f));
        }
    }

    private IEnumerator Cambiar(Pantalla destino, float sentido)
    {
        cambiando = true;
        Pantalla origen = actual;
        origen.GetComponent<CanvasGroup>().interactable = false;
        origen.AlSalir();

        for (float t = 0f; t < duracionSalida; t += Time.unscaledDeltaTime)
        {
            Colocar(origen, 1f - t / duracionSalida, 0f);
            yield return null;
        }
        origen.gameObject.SetActive(false);

        actual = destino;
        Colocar(destino, 0f, desplazamiento * sentido);
        destino.gameObject.SetActive(true);
        destino.AlEntrar();

        for (float t = 0f; t < duracionEntrada; t += Time.unscaledDeltaTime)
        {
            float avance = 1f - Mathf.Pow(1f - t / duracionEntrada, 3f);
            Colocar(destino, avance, desplazamiento * sentido * (1f - avance));
            yield return null;
        }
        Colocar(destino, 1f, 0f);
        cambiando = false;
    }

    private static void Colocar(Pantalla pantalla, float alfa, float altura)
    {
        var grupo = pantalla.GetComponent<CanvasGroup>();
        grupo.alpha = alfa;
        grupo.interactable = alfa >= 1f;
        grupo.blocksRaycasts = true;
        ((RectTransform)pantalla.transform).anchoredPosition = new Vector2(0f, -altura);
    }
}
