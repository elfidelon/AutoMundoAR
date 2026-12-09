using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Interfaz : MonoBehaviour
{
    private const float duracionFundido = 0.2f;
    private const float duracionVisible = 1.6f;
    private const float desplazamiento = 40f;

    private static Interfaz instancia;

    [SerializeField] private CanvasGroup aviso;
    [SerializeField] private TMP_Text textoAviso;
    [SerializeField] private TMP_Text[] puntos;
    [SerializeField] private TMP_Text[] paginas;
    [SerializeField] private RectTransform[] barrasPaginas;
    [SerializeField] private TMP_Text[] examenes;
    [SerializeField] private TMP_Text[] saludos;
    [SerializeField] private string[] plantillas;

    private readonly Queue<string> pendientes = new Queue<string>();
    private Vector2 posicionAviso;
    private bool mostrando;
    private int puntosMostrados = -1;
    private float pulso;

    private void Awake()
    {
        instancia = this;
        posicionAviso = ((RectTransform)aviso.transform).anchoredPosition;
        aviso.alpha = 0f;
    }

    private void OnEnable()
    {
        Datos.AlCambiar += Refrescar;
    }

    private void OnDisable()
    {
        Datos.AlCambiar -= Refrescar;
    }

    private void Start()
    {
        Refrescar();
    }

    private void Update()
    {
        pulso = Mathf.MoveTowards(pulso, 0f, 4.5f * Time.unscaledDeltaTime);
        float escala = 1f + 0.18f * Mathf.Sin(pulso * Mathf.PI);
        foreach (TMP_Text texto in puntos)
        {
            texto.transform.parent.localScale = new Vector3(escala, escala, 1f);
        }
    }

    public static void Avisar(string mensaje)
    {
        if (instancia == null)
        {
            return;
        }
        instancia.pendientes.Enqueue(mensaje);
        if (!instancia.mostrando)
        {
            instancia.StartCoroutine(instancia.MostrarAvisos());
        }
    }

    public static void Llenar(RectTransform relleno, float avance)
    {
        relleno.gameObject.SetActive(avance > 0f);
        relleno.anchorMax = new Vector2(Mathf.Clamp01(avance), 1f);
    }

    private void Refrescar()
    {
        int descubiertos = Datos.Descubiertos;
        foreach (TMP_Text texto in paginas)
        {
            texto.text = descubiertos + "/" + Revista.TotalTargets;
        }
        foreach (RectTransform barra in barrasPaginas)
        {
            Llenar(barra, (float)descubiertos / Revista.TotalTargets);
        }
        foreach (TMP_Text texto in examenes)
        {
            texto.text = Datos.ResumenExamen();
        }
        for (int i = 0; i < saludos.Length; i++)
        {
            saludos[i].text = plantillas[i].Replace("{nombre}", Datos.Nombre).Replace("{NOMBRE}", Datos.Nombre.ToUpperInvariant());
        }
        if (puntosMostrados >= 0 && Datos.Puntos > puntosMostrados)
        {
            pulso = 1f;
        }
        puntosMostrados = Datos.Puntos;
        foreach (TMP_Text texto in puntos)
        {
            texto.text = puntosMostrados + " pts";
        }
    }

    private IEnumerator MostrarAvisos()
    {
        mostrando = true;
        while (pendientes.Count > 0)
        {
            textoAviso.text = pendientes.Dequeue();
            Sonidos.Logro();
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
            ColocarAviso(Mathf.Lerp(desde, hasta, t / duracionFundido));
            yield return null;
        }
        ColocarAviso(hasta);
    }

    private void ColocarAviso(float alfa)
    {
        aviso.alpha = alfa;
        ((RectTransform)aviso.transform).anchoredPosition = posicionAviso + Vector2.up * desplazamiento * (1f - alfa);
    }
}
