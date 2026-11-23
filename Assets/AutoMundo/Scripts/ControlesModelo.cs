using UnityEngine;
using UnityEngine.UI;

// Fila de botones R Z C S. La comparten la Cámara AR y el Visor.
public class ControlesModelo : MonoBehaviour
{
    private static readonly Color colorApagado = new Color32(0x0B, 0x2A, 0x5E, 0xE6);
    private static readonly Color colorEncendido = new Color32(0xF5, 0xC2, 0x11, 0xFF);
    private static readonly Color iconoApagado = Color.white;
    private static readonly Color iconoEncendido = new Color32(0x0B, 0x2A, 0x5E, 0xFF);

    [SerializeField] private Image fondoRotar;
    [SerializeField] private Image fondoZoom;
    [SerializeField] private Image fondoColor;
    [SerializeField] private Image fondoSonido;
    [SerializeField] private Image iconoRotar;
    [SerializeField] private Image iconoZoom;
    [SerializeField] private Image iconoColor;
    [SerializeField] private Image iconoSonido;
    [SerializeField] private Sprite spriteSonido;
    [SerializeField] private Sprite spriteSinSonido;
    [SerializeField] private GameObject panelZoom;
    [SerializeField] private GameObject panelColor;
    [SerializeField] private Slider deslizadorZoom;
    [SerializeField] private Color[] pintura;

    private int indiceModelo;

    public ControladorModelo Modelo { get; private set; }

    public void Conectar(ControladorModelo modelo, int indice)
    {
        Modelo = modelo;
        indiceModelo = indice;
        Modelo.SeleccionarModelo(indice);
        Modelo.Restablecer();
        deslizadorZoom.minValue = ControladorModelo.ZoomMinimo;
        deslizadorZoom.maxValue = ControladorModelo.ZoomMaximo;
        deslizadorZoom.SetValueWithoutNotify(Modelo.Zoom);
        CerrarPaneles();
        ActualizarBotones();
    }

    public void Soltar()
    {
        if (Modelo != null)
        {
            Modelo.Restablecer();
        }
        Modelo = null;
        CerrarPaneles();
    }

    public void Rotar()
    {
        Modelo.AlternarRotacion();
        Registrar("rotar");
        ActualizarBotones();
    }

    public void AbrirZoom()
    {
        bool abrir = !panelZoom.activeSelf;
        CerrarPaneles();
        panelZoom.SetActive(abrir);
        ActualizarBotones();
    }

    public void AbrirColor()
    {
        bool abrir = !panelColor.activeSelf;
        CerrarPaneles();
        panelColor.SetActive(abrir);
        ActualizarBotones();
    }

    public void Sonido()
    {
        Modelo.AlternarSonido();
        Registrar("sonido");
        ActualizarBotones();
    }

    public void AjustarZoom(float valor)
    {
        Modelo.CambiarZoom(valor);
        deslizadorZoom.SetValueWithoutNotify(Modelo.Zoom);
        Registrar("zoom");
    }

    public void ElegirColor(int indice)
    {
        Modelo.Pintar(pintura[indice]);
        Registrar("color");
    }

    // Suma puntos la primera vez que se usa cada interacción en este modelo.
    public void Registrar(string accion)
    {
        if (Progreso.Interactuar(indiceModelo, accion))
        {
            AvisoPuntos.Instancia.Mostrar("+" + Revista.PuntosInteraccion + " pts  ·  Nueva interacción");
        }
    }

    public void CerrarPaneles()
    {
        panelZoom.SetActive(false);
        panelColor.SetActive(false);
    }

    private void ActualizarBotones()
    {
        Marcar(fondoRotar, iconoRotar, Modelo != null && Modelo.Rotando);
        Marcar(fondoZoom, iconoZoom, panelZoom.activeSelf);
        Marcar(fondoColor, iconoColor, panelColor.activeSelf);
        bool sonando = Modelo != null && Modelo.SonidoEncendido;
        Marcar(fondoSonido, iconoSonido, sonando);
        iconoSonido.sprite = sonando ? spriteSonido : spriteSinSonido;
    }

    private static void Marcar(Image fondo, Image icono, bool encendido)
    {
        fondo.color = encendido ? colorEncendido : colorApagado;
        icono.color = encendido ? iconoEncendido : iconoApagado;
    }
}
