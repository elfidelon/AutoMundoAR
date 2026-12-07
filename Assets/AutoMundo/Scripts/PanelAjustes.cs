using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

// Configuración, disponible en todas las pantallas con el engrane de arriba a la derecha:
// perfil (nombre), volumen de la música, volumen de los efectos y música encendida o apagada.
// Todo se guarda con PlayerPrefs (Usuario).
public class PanelAjustes : Ventana
{
    private const string textoAyuda = "Así te saludamos en la app.";
    private const string textoVacio = "El nombre no puede quedar vacío.";
    private const float recorridoPerilla = 44f;
    private const float pausaPrueba = 0.12f;

    private static readonly Color colorEncendido = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color colorApagado = new Color32(0xA6, 0xB5, 0xC6, 0xFF);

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

    private float ultimaPrueba;

    public void Abrir()
    {
        campoNombre.text = Usuario.NombreGuardado;
        ayudaNombre.text = textoAyuda;
        deslizadorMusica.SetValueWithoutNotify(Usuario.VolumenMusica);
        deslizadorEfectos.SetValueWithoutNotify(Usuario.VolumenEfectos);
        version.text = "AutoMundo AR  ·  versión " + Application.version;
        MostrarAudio();
        Mostrar();
        Sonidos.Instancia.Deslizar();
    }

    public void Cerrar()
    {
        if (campoNombre.isFocused)
        {
            GuardarNombre(campoNombre.text);
        }
        PlayerPrefs.Save();
        Ocultar();
    }

    public void CambiarVolumenMusica(float valor)
    {
        Usuario.CambiarVolumenMusica(valor);
        MostrarAudio();
    }

    public void CambiarVolumenEfectos(float valor)
    {
        Usuario.CambiarVolumenEfectos(valor);
        MostrarAudio();
        // Un clic de prueba para escuchar el volumen nuevo, sin saturar mientras se arrastra.
        if (Time.unscaledTime - ultimaPrueba > pausaPrueba)
        {
            ultimaPrueba = Time.unscaledTime;
            Sonidos.Instancia.Clic();
        }
    }

    public void AlternarMusica()
    {
        Usuario.CambiarMusica(!Usuario.MusicaActiva);
        MostrarAudio();
    }

    // Al terminar de escribir en el campo.
    public void GuardarNombre(string texto)
    {
        string nombre = Usuario.Limpiar(texto);
        if (nombre.Length == 0)
        {
            campoNombre.text = Usuario.NombreGuardado;
            ayudaNombre.text = textoVacio;
            return;
        }
        Usuario.GuardarNombre(nombre);
        campoNombre.text = nombre;
        ayudaNombre.text = "¡Listo, " + Usuario.NombreCorto + "!";
    }

    private void MostrarAudio()
    {
        bool activa = Usuario.MusicaActiva;
        fondoInterruptor.color = activa ? colorEncendido : colorApagado;
        perilla.anchoredPosition = new Vector2(activa ? recorridoPerilla : -recorridoPerilla, 0f);
        estadoMusica.text = activa ? "Encendida" : "Apagada";
        filaVolumenMusica.alpha = activa ? 1f : 0.45f;
        valorMusica.text = Mathf.RoundToInt(Usuario.VolumenMusica * 100f) + " %";
        valorEfectos.text = Mathf.RoundToInt(Usuario.VolumenEfectos * 100f) + " %";
    }
}
