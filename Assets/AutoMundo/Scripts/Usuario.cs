using System;
using UnityEngine;

public static class Usuario
{
    public const int LargoMaximo = 14;
    public const float VolumenMusicaInicial = 0.6f;
    public const float VolumenEfectosInicial = 0.9f;

    private const string claveNombre = "nombre";
    private const string claveVolumenMusica = "volumen_musica";
    private const string claveVolumenEfectos = "volumen_efectos";
    private const string claveMusicaActiva = "musica_activa";
    private const string porDefecto = "Piloto";

    public static event Action AlCambiar;
    public static event Action AlCambiarAudio;

    public static bool TieneNombre => NombreGuardado.Length > 0;
    public static string NombreGuardado => PlayerPrefs.GetString(claveNombre, "").Trim();
    public static string Nombre => TieneNombre ? NombreGuardado : porDefecto;

    public static string NombreCorto => Nombre.Split(' ')[0];

    public static float VolumenMusica => PlayerPrefs.GetFloat(claveVolumenMusica, VolumenMusicaInicial);
    public static float VolumenEfectos => PlayerPrefs.GetFloat(claveVolumenEfectos, VolumenEfectosInicial);
    public static bool MusicaActiva => PlayerPrefs.GetInt(claveMusicaActiva, 1) == 1;

    public static string Limpiar(string nombre)
    {
        string limpio = string.Join(" ", (nombre ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        return limpio.Length > LargoMaximo ? limpio.Substring(0, LargoMaximo).Trim() : limpio;
    }

    public static string Rellenar(string plantilla)
    {
        return plantilla.Replace("{nombre}", NombreCorto).Replace("{NOMBRE}", NombreCorto.ToUpperInvariant());
    }

    public static void GuardarNombre(string nombre)
    {
        PlayerPrefs.SetString(claveNombre, Limpiar(nombre));
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
    }

    public static void CambiarVolumenMusica(float valor)
    {
        PlayerPrefs.SetFloat(claveVolumenMusica, Mathf.Clamp01(valor));
        AlCambiarAudio?.Invoke();
    }

    public static void CambiarVolumenEfectos(float valor)
    {
        PlayerPrefs.SetFloat(claveVolumenEfectos, Mathf.Clamp01(valor));
        AlCambiarAudio?.Invoke();
    }

    public static void CambiarMusica(bool activa)
    {
        PlayerPrefs.SetInt(claveMusicaActiva, activa ? 1 : 0);
        PlayerPrefs.Save();
        AlCambiarAudio?.Invoke();
    }

    public static void BorrarTodo()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
        AlCambiarAudio?.Invoke();
        Progreso.Refrescar();
    }
}
