using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

// Configuración: cambiar el nombre, prender o apagar el sonido y reiniciar el progreso.
public class PantallaConfiguracion : Pantalla
{
    private const string textoAyuda = "Así te saludamos en la app.";
    private const string textoVacio = "El nombre no puede quedar vacío.";
    private const string textoReiniciar = "Reiniciar progreso";
    private const string textoConfirmar = "Toca otra vez para borrar";
    private const string textoBorrado = "Progreso borrado";
    private const float recorridoPerilla = 44f;

    private static readonly Color colorEncendido = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color colorApagado = new Color32(0xA6, 0xB5, 0xC6, 0xFF);

    [SerializeField] private TMP_InputField campoNombre;
    [SerializeField] private TMP_Text ayudaNombre;
    [SerializeField] private Image fondoInterruptor;
    [SerializeField] private RectTransform perilla;
    [SerializeField] private TMP_Text estadoSonido;
    [SerializeField] private TMP_Text etiquetaReiniciar;
    [SerializeField] private TMP_Text version;

    private bool confirmando;

    public override void AlEntrar()
    {
        confirmando = false;
        campoNombre.text = Usuario.NombreGuardado;
        ayudaNombre.text = textoAyuda;
        etiquetaReiniciar.text = textoReiniciar;
        version.text = "AutoMundo AR  ·  versión " + Application.version;
        MostrarSonido();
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

    public void AlternarSonido()
    {
        Usuario.CambiarSonido(!Usuario.Sonido);
        MostrarSonido();
    }

    public void Reiniciar()
    {
        if (!confirmando)
        {
            confirmando = true;
            etiquetaReiniciar.text = textoConfirmar;
            return;
        }
        confirmando = false;
        Progreso.Reiniciar();
        etiquetaReiniciar.text = textoBorrado;
    }

    private void MostrarSonido()
    {
        bool activo = Usuario.Sonido;
        fondoInterruptor.color = activo ? colorEncendido : colorApagado;
        perilla.anchoredPosition = new Vector2(activo ? recorridoPerilla : -recorridoPerilla, 0f);
        estadoSonido.text = activo ? "Activado" : "Silenciado";
    }
}
