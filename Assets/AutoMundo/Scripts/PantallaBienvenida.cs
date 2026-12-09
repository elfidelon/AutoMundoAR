using TMPro;
using UnityEngine;

public class PantallaBienvenida : Pantalla
{
    private const string textoAyuda = "Lo usaremos para saludarte en toda la app.";
    private const string textoFalta = "Escribe tu nombre para arrancar.";

    private static readonly Color colorAyuda = new Color32(0xE8, 0xEE, 0xF8, 0xFF);
    private static readonly Color colorFalta = new Color32(0xF5, 0xC2, 0x11, 0xFF);

    public static bool DespuesALaRevista;

    [SerializeField] private TMP_InputField campoNombre;
    [SerializeField] private TMP_Text ayuda;
    [SerializeField] private Pantalla menu;

    public override void AlEntrar()
    {
        campoNombre.text = Usuario.NombreGuardado;
        MostrarAyuda(textoAyuda, colorAyuda);
    }

    public void Continuar()
    {
        string nombre = Usuario.Limpiar(campoNombre.text);
        if (nombre.Length == 0)
        {
            MostrarAyuda(textoFalta, colorFalta);
            Sonidos.Instancia.Error();
            return;
        }
        Usuario.GuardarNombre(nombre);
        AvisoPuntos.Instancia.Mostrar("¡Hola, " + Usuario.NombreCorto + "! Te damos la bienvenida.");
        if (DespuesALaRevista)
        {
            DespuesALaRevista = false;
            Escenas.Cargar(Escenas.Revista);
        }
        else
        {
            Navegador.Instancia.Reemplazar(menu);
        }
    }

    public void AlEnviar(string texto)
    {
        Continuar();
    }

    private void MostrarAyuda(string texto, Color color)
    {
        ayuda.text = texto;
        ayuda.color = color;
    }
}
