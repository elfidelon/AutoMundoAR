using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Navegador : MonoBehaviour
{
    [Serializable]
    public class Pantalla
    {
        public CanvasGroup grupo;
        public UnityEvent alEntrar;
        public UnityEvent alSalir;
    }

    private const float duracionEntrada = 0.26f;
    private const float duracionSalida = 0.14f;
    private const float desplazamiento = 56f;

    public static Navegador Instancia { get; private set; }

    [SerializeField] private Pantalla[] pantallas;
    [SerializeField] private RectTransform[] areasSeguras;

    private readonly Stack<Pantalla> historial = new Stack<Pantalla>();
    private Pantalla actual;
    private bool cambiando;
    private Rect ultimaArea;

    private void Awake()
    {
        Instancia = this;
        Application.targetFrameRate = 60;
        foreach (Pantalla pantalla in pantallas)
        {
            pantalla.grupo.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        AjustarAreas();
        actual = pantallas[0];
        Colocar(actual, 1f, 0f);
        actual.grupo.gameObject.SetActive(true);
        actual.alEntrar.Invoke();
    }

    private void Update()
    {
        if (Screen.safeArea != ultimaArea)
        {
            AjustarAreas();
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Regresar();
        }
    }

    private void OnApplicationPause(bool pausa)
    {
        if (pausa)
        {
            PlayerPrefs.Save();
        }
    }

    public void Ir(string nombre)
    {
        Pantalla destino = Buscar(nombre);
        if (cambiando || destino == actual)
        {
            return;
        }
        historial.Push(actual);
        StartCoroutine(Cambiar(destino, 1f));
    }

    public void Reemplazar(string nombre)
    {
        if (!cambiando)
        {
            StartCoroutine(Cambiar(Buscar(nombre), 1f));
        }
    }

    public void Volver(string nombre)
    {
        if (cambiando)
        {
            return;
        }
        Pantalla destino = Buscar(nombre);
        while (historial.Count > 0)
        {
            if (historial.Pop() == destino)
            {
                break;
            }
        }
        StartCoroutine(Cambiar(destino, -1f));
    }

    public void Regresar()
    {
        if (Ventanas.Instancia.CerrarAbierta() || cambiando)
        {
            return;
        }
        if (historial.Count > 0)
        {
            StartCoroutine(Cambiar(historial.Pop(), -1f));
        }
        else if (actual.grupo.name == "Menu")
        {
            Salir();
        }
    }

    public void Salir()
    {
        Ventanas.Instancia.Preguntar("¿SALIR DE AUTOMUNDO AR?",
            "Tu progreso queda guardado en este teléfono.", "Salir", "Quedarme", Cerrar);
    }

    private static void Cerrar()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private Pantalla Buscar(string nombre)
    {
        return Array.Find(pantallas, pantalla => pantalla.grupo.name == nombre);
    }

    private IEnumerator Cambiar(Pantalla destino, float sentido)
    {
        cambiando = true;
        Pantalla origen = actual;
        origen.grupo.interactable = false;
        origen.alSalir.Invoke();

        for (float t = 0f; t < duracionSalida; t += Time.unscaledDeltaTime)
        {
            Colocar(origen, 1f - t / duracionSalida, 0f);
            yield return null;
        }
        origen.grupo.gameObject.SetActive(false);

        actual = destino;
        Colocar(destino, 0f, desplazamiento * sentido);
        destino.grupo.gameObject.SetActive(true);
        if (sentido > 0f)
        {
            foreach (ScrollRect lista in destino.grupo.GetComponentsInChildren<ScrollRect>())
            {
                lista.verticalNormalizedPosition = 1f;
            }
        }
        destino.alEntrar.Invoke();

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
        pantalla.grupo.alpha = alfa;
        pantalla.grupo.interactable = alfa >= 1f;
        pantalla.grupo.blocksRaycasts = true;
        ((RectTransform)pantalla.grupo.transform).anchoredPosition = new Vector2(0f, -altura);
    }

    private void AjustarAreas()
    {
        ultimaArea = Screen.safeArea;
        var minimo = new Vector2(ultimaArea.xMin / Screen.width, ultimaArea.yMin / Screen.height);
        var maximo = new Vector2(ultimaArea.xMax / Screen.width, ultimaArea.yMax / Screen.height);
        foreach (RectTransform area in areasSeguras)
        {
            area.anchorMin = minimo;
            area.anchorMax = maximo;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;
        }
    }
}
