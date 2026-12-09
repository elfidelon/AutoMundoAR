public static class Escenas
{
    public const string Menu = "Menu";
    public const string Revista = "Revista";
    public const string Examen = "Examen";

    public const string PantallaMenu = "PantallaMenu";
    public const string PantallaLogros = "PantallaLogros";

    private static string pantallaPedida;

    public static void Cargar(string escena, string pantalla = null)
    {
        pantallaPedida = pantalla;
        Global.CambiarEscena(escena);
    }

    public static string TomarPantallaPedida()
    {
        string pantalla = pantallaPedida;
        pantallaPedida = null;
        return pantalla;
    }
}
