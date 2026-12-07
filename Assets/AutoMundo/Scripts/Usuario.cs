using System;
using UnityEngine;

// Nombre del lector y configuración de audio. Se guardan en el teléfono con PlayerPrefs.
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

    // Cambió el nombre (textos con {nombre}).
    public static event Action AlCambiar;
    // Cambió la música o los efectos.
    public static event Action AlCambiarAudio;

    public static bool TieneNombre => NombreGuardado.Length > 0;
    public static string NombreGuardado => PlayerPrefs.GetString(claveNombre, "").Trim();
    public static string Nombre => TieneNombre ? NombreGuardado : porDefecto;

    // Solo el primer nombre, para los saludos.
    public static string NombreCorto => Nombre.Split(' ')[0];

    public static float VolumenMusica => PlayerPrefs.GetFloat(claveVolumenMusica, VolumenMusicaInicial);
    public static float VolumenEfectos => PlayerPrefs.GetFloat(claveVolumenEfectos, VolumenEfectosInicial);
    public static bool MusicaActiva => PlayerPrefs.GetInt(claveMusicaActiva, 1) == 1;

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
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
    }

    // Los deslizadores cambian el valor muchas veces por segundo: se escribe en disco al cerrar la Configuración.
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

    // Iniciar nueva experiencia: borra TODO lo guardado (nombre, audio, progreso, examen y logros).
    public static void BorrarTodo()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
        AlCambiarAudio?.Invoke();
        Progreso.Refrescar();
    }
}
