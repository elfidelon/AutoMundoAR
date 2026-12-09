using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Ventanas : MonoBehaviour
{
    private const float duracion = 0.18f;
    private const float duracionFicha = 0.28f;
    private const float recorridoPerilla = 44f;
    private const float pausaPrueba = 0.12f;

    private static readonly Color colorEncendido = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color colorApagado = new Color32(0xA6, 0xB5, 0xC6, 0xFF);

    public static Ventanas Instancia { get; private set; }

    [SerializeField] private CanvasGroup dialogo;
    [SerializeField] private RectTransform tarjetaDialogo;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text texto;
    [SerializeField] private TMP_Text etiquetaAceptar;
    [SerializeField] private TMP_Text etiquetaCancelar;

    [SerializeField] private CanvasGroup ajustes;
    [SerializeField] private RectTransform tarjetaAjustes;
    [SerializeField] private TMP_InputField campoNombre;
    [SerializeField] private TMP_Text ayudaNombre;
    [SerializeField] private Slider deslizadorMusica;
    [SerializeField] private Slider deslizadorEfectos;
    [SerializeField] private TMP_Text valorMusica;
    [SerializeField] private TMP_Text valorEfectos;
    [SerializeField] private Image fondoInterruptor;
    [SerializeField] private RectTransform perilla;
    [SerializeField] private TMP_Text estadoMusica;
    [SerializeField] private CanvasGroup filaVolumenMusica;
    [SerializeField] private TMP_Text version;

    [SerializeField] private GameObject ficha;
    [SerializeField] private CanvasGroup velo;
    [SerializeField] private RectTransform hoja;
    [SerializeField] private TMP_Text tituloFicha;
    [SerializeField] private TMP_Text paginaFicha;
    [SerializeField] private TMP_Text descripcion;
    [SerializeField] private TMP_Text[] valores;
    [SerializeField] private TMP_Text[] etiquetas;

    private Action alAceptar;
    private bool dialogoAbierto;
    private bool ajustesAbiertos;
    private bool fichaAbierta;
    private float avanceFicha;
    private float ultimaPrueba;

    private void Awake()
    {
        Instancia = this;
        dialogo.alpha = 0f;
        ajustes.alpha = 0f;
    }

    private void Update()
    {
        Animar(dialogo, tarjetaDialogo, dialogoAbierto);
        Animar(ajustes, tarjetaAjustes, ajustesAbiertos);
        MoverFicha();
    }

    public bool CerrarAbierta()
    {
        if (dialogoAbierto)
        {
            Cancelar();
            return true;
        }
        if (ajustesAbiertos)
        {
            CerrarAjustes();
            return true;
        }
        if (fichaAbierta)
        {
            CerrarFicha();
            return true;
        }
        return false;
    }

    public void Preguntar(string tituloPregunta, string explicacion, string aceptar, string cancelar, Action accion)
    {
        titulo.text = tituloPregunta;
        texto.text = explicacion;
        etiquetaAceptar.text = aceptar;
        etiquetaCancelar.text = cancelar;
        alAceptar = accion;
        dialogoAbierto = true;
        Animar(dialogo, tarjetaDialogo, true);
    }

    public void Aceptar()
    {
        Action accion = alAceptar;
        Cancelar();
        accion?.Invoke();
    }

    public void Cancelar()
    {
        alAceptar = null;
        dialogoAbierto = false;
    }

    public void AbrirAjustes()
    {
        campoNombre.text = Datos.NombreGuardado;
        ayudaNombre.text = "Así te saludamos en la app.";
        deslizadorMusica.SetValueWithoutNotify(Datos.VolumenMusica);
        deslizadorEfectos.SetValueWithoutNotify(Datos.VolumenEfectos);
        version.text = "AutoMundo AR  ·  versión " + Application.version;
        MostrarAudio();
        ajustesAbiertos = true;
        Animar(ajustes, tarjetaAjustes, true);
        Sonidos.Deslizar();
    }

    public void CerrarAjustes()
    {
        if (campoNombre.isFocused)
        {
            GuardarNombre(campoNombre.text);
        }
        PlayerPrefs.Save();
        ajustesAbiertos = false;
    }

    public void CambiarVolumenMusica(float valor)
    {
        Datos.CambiarVolumenMusica(valor);
        MostrarAudio();
    }

    public void CambiarVolumenEfectos(float valor)
    {
        Datos.CambiarVolumenEfectos(valor);
        MostrarAudio();
        if (Time.unscaledTime - ultimaPrueba > pausaPrueba)
        {
            ultimaPrueba = Time.unscaledTime;
            Sonidos.Clic();
        }
    }

    public void AlternarMusica()
    {
        Datos.CambiarMusica(!Datos.MusicaActiva);
        MostrarAudio();
    }

    public void GuardarNombre(string nuevo)
    {
        string nombre = Datos.Limpiar(nuevo);
        if (nombre.Length == 0)
        {
            campoNombre.text = Datos.NombreGuardado;
            ayudaNombre.text = "El nombre no puede quedar vacío.";
            return;
        }
        Datos.GuardarNombre(nombre);
        campoNombre.text = nombre;
        ayudaNombre.text = "¡Listo, " + Datos.Nombre + "!";
    }

    public void AbrirFicha(int modelo)
    {
        Revista.Modelo datos = Revista.Modelos[modelo];
        tituloFicha.text = datos.nombre.ToUpperInvariant();
        paginaFicha.text = "Página: " + datos.pagina;
        descripcion.text = datos.texto;
        for (int i = 0; i < valores.Length; i++)
        {
            valores[i].text = datos.datos[i].valor;
            etiquetas[i].text = datos.datos[i].etiqueta;
        }
        fichaAbierta = true;
        MoverFicha();
        Sonidos.Deslizar();
        Datos.LeerFicha(modelo);
    }

    public void CerrarFicha()
    {
        fichaAbierta = false;
    }

    private void MostrarAudio()
    {
        bool activa = Datos.MusicaActiva;
        fondoInterruptor.color = activa ? colorEncendido : colorApagado;
        perilla.anchoredPosition = new Vector2(activa ? recorridoPerilla : -recorridoPerilla, 0f);
        estadoMusica.text = activa ? "Encendida" : "Apagada";
        filaVolumenMusica.alpha = activa ? 1f : 0.45f;
        valorMusica.text = Mathf.RoundToInt(Datos.VolumenMusica * 100f) + " %";
        valorEfectos.text = Mathf.RoundToInt(Datos.VolumenEfectos * 100f) + " %";
    }

    private void MoverFicha()
    {
        avanceFicha = Mathf.MoveTowards(avanceFicha, fichaAbierta ? 1f : 0f, Time.unscaledDeltaTime / duracionFicha);
        float suave = 1f - Mathf.Pow(1f - avanceFicha, 3f);
        velo.alpha = suave;
        hoja.anchoredPosition = new Vector2(0f, -hoja.rect.height * (1f - suave));
        ficha.SetActive(fichaAbierta || avanceFicha > 0f);
    }

    private static void Animar(CanvasGroup ventana, RectTransform tarjeta, bool abierta)
    {
        ventana.alpha = Mathf.MoveTowards(ventana.alpha, abierta ? 1f : 0f, Time.unscaledDeltaTime / duracion);
        float escala = Mathf.Lerp(0.94f, 1f, ventana.alpha);
        tarjeta.localScale = new Vector3(escala, escala, 1f);
        ventana.blocksRaycasts = abierta;
        ventana.gameObject.SetActive(abierta || ventana.alpha > 0f);
    }
}
