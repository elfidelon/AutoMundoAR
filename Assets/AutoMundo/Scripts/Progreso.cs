using System;
using UnityEngine;

// Puntos y autos descubiertos. Se guarda en el teléfono con PlayerPrefs. Los logros están en Logros.cs.
public static class Progreso
{
    private const string clavePuntos = "puntos";

    public static event Action AlCambiar;

    public static int Puntos => PlayerPrefs.GetInt(clavePuntos, 0);
    public static bool Coleccionista => Descubiertos >= Revista.TotalTargets;

    public static int Descubiertos
    {
        get
        {
            int total = 0;
            for (int i = 0; i < Revista.TotalTargets; i++)
            {
                if (PlayerPrefs.GetInt(ClaveModelo(i), 0) == 1)
                {
                    total++;
                }
            }
            return total;
        }
    }

    public static bool Desbloqueado(int modelo)
    {
        return PlayerPrefs.GetInt(ClaveModelo(modelo), 0) == 1;
    }

    // Devuelve true solo la primera vez que se escanea ese target.
    public static bool Descubrir(int modelo)
    {
        if (modelo >= Revista.TotalTargets || Desbloqueado(modelo))
        {
            return false;
        }
        PlayerPrefs.SetInt(ClaveModelo(modelo), 1);
        Sumar(Revista.PuntosTarget);
        return true;
    }

    // Devuelve true solo la primera vez que se usa esa interacción en ese modelo.
    public static bool Interactuar(int modelo, string accion)
    {
        string clave = "interaccion_" + Revista.Modelos[modelo].id + "_" + accion;
        if (PlayerPrefs.GetInt(clave, 0) == 1)
        {
            return false;
        }
        PlayerPrefs.SetInt(clave, 1);
        Sumar(Revista.PuntosInteraccion);
        return true;
    }

    // Devuelve true solo la primera vez que se aprueba.
    public static bool AprobarExamen()
    {
        if (!Logros.Desbloquear(Logros.Piloto))
        {
            return false;
        }
        Sumar(Revista.PuntosAprobar);
        return true;
    }

    // Borra puntos, páginas e insignias. El nombre y el sonido se quedan.
    public static void Reiniciar()
    {
        string nombre = Usuario.NombreGuardado;
        bool sonido = Usuario.Sonido;
        PlayerPrefs.DeleteAll();
        Usuario.Restaurar(nombre, sonido);
        Guardar();
    }

    private static string ClaveModelo(int modelo)
    {
        return "descubierto_" + Revista.Modelos[modelo].id;
    }

    private static void Sumar(int puntos)
    {
        PlayerPrefs.SetInt(clavePuntos, Puntos + puntos);
        Guardar();
    }

    private static void Guardar()
    {
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
    }
}
