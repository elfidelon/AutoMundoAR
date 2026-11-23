using System;
using UnityEngine;

// Nombre del lector y ajuste de sonido. Se guardan en el teléfono con PlayerPrefs.
public static class Usuario
{
    public const int LargoMaximo = 14;
    private const string claveNombre = "nombre";
    private const string claveSonido = "sonido";
    private const string porDefecto = "Piloto";

    public static event Action AlCambiar;

    public static bool TieneNombre => NombreGuardado.Length > 0;
    public static string NombreGuardado => PlayerPrefs.GetString(claveNombre, "").Trim();
    public static string Nombre => TieneNombre ? NombreGuardado : porDefecto;

    // Solo el primer nombre, para los saludos.
    public static string NombreCorto => Nombre.Split(' ')[0];

    public static bool Sonido => PlayerPrefs.GetInt(claveSonido, 1) == 1;

    // Quita espacios de más y corta el nombre al largo máximo.
    public static string Limpiar(string nombre)
    {
        string limpio = string.Join(" ", (nombre ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        return limpio.Length > LargoMaximo ? limpio.Substring(0, LargoMaximo).Trim() : limpio;
    }

    // Cambia {nombre} y {NOMBRE} por el nombre del lector.
    public static string Rellenar(string plantilla)
    {
        return plantilla.Replace("{nombre}", NombreCorto).Replace("{NOMBRE}", NombreCorto.ToUpperInvariant());
    }

    public static void GuardarNombre(string nombre)
    {
        PlayerPrefs.SetString(claveNombre, Limpiar(nombre));
        Guardar();
    }

    public static void CambiarSonido(bool activo)
    {
        PlayerPrefs.SetInt(claveSonido, activo ? 1 : 0);
        AplicarSonido();
        Guardar();
    }

    public static void AplicarSonido()
    {
        AudioListener.volume = Sonido ? 1f : 0f;
    }

    // Progreso.Reiniciar borra todo; esto devuelve el nombre y el sonido.
    public static void Restaurar(string nombre, bool sonido)
    {
        PlayerPrefs.SetString(claveNombre, nombre);
        PlayerPrefs.SetInt(claveSonido, sonido ? 1 : 0);
        Guardar();
    }

    private static void Guardar()
    {
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
    }
}
