// Las tres escenas de la app y el cambio entre ellas.
// Menu: inicio, bienvenida, menú principal, logros y créditos.
// Revista: la revista en la app, cámara AR, galería, visor 3D y cómo usar.
// Examen: las preguntas y el resultado.
public static class Escenas
{
    public const string Menu = "Menu";
    public const string Revista = "Revista";
    public const string Examen = "Examen";

    // Pantallas que se pueden pedir al cargar una escena (nombre del objeto de la pantalla).
    public const string PantallaMenu = "PantallaMenu";
    public const string PantallaLogros = "PantallaLogros";

    private static string pantallaPedida;

    public static void Cargar(string escena, string pantalla = null)
    {
        pantallaPedida = pantalla;
        Global.CambiarEscena(escena);
    }

    // El Navegador de la escena nueva la toma una sola vez al empezar.
    public static string TomarPantallaPedida()
    {
        string pantalla = pantallaPedida;
        pantallaPedida = null;
        return pantalla;
    }
}
