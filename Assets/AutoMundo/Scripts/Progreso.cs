using System;
using UnityEngine;

// Puntos, páginas descubiertas y resultado del examen. Se guarda en el teléfono con PlayerPrefs.
// Los logros están en Logros.cs; el nombre y el audio, en Usuario.cs.
public static class Progreso
{
    private const string clavePuntos = "puntos";
    private const string claveCorrectas = "examen_correctas";
    private const string claveIncorrectas = "examen_incorrectas";
    private const string clavePorcentaje = "examen_porcentaje";
    private const string claveMejor = "examen_mejor";
    private const string claveIntentos = "examen_intentos";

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

    // ---------- Examen ----------

    public static bool TieneExamen => PlayerPrefs.HasKey(claveCorrectas);
    public static int ExamenCorrectas => PlayerPrefs.GetInt(claveCorrectas, 0);
    public static int ExamenIncorrectas => PlayerPrefs.GetInt(claveIncorrectas, 0);
    public static int ExamenPorcentaje => PlayerPrefs.GetInt(clavePorcentaje, 0);
    public static int ExamenMejor => PlayerPrefs.GetInt(claveMejor, 0);
    public static int ExamenIntentos => PlayerPrefs.GetInt(claveIntentos, 0);

    public static int Porcentaje(int correctas)
    {
        return Mathf.RoundToInt(100f * correctas / Revista.Preguntas.Length);
    }

    // Guarda el último intento y el mejor porcentaje.
    public static void GuardarExamen(int correctas)
    {
        int porcentaje = Porcentaje(correctas);
        PlayerPrefs.SetInt(claveCorrectas, correctas);
        PlayerPrefs.SetInt(claveIncorrectas, Revista.Preguntas.Length - correctas);
        PlayerPrefs.SetInt(clavePorcentaje, porcentaje);
        PlayerPrefs.SetInt(claveMejor, Mathf.Max(porcentaje, ExamenMejor));
        PlayerPrefs.SetInt(claveIntentos, ExamenIntentos + 1);
        Guardar();
    }

    // Una línea para el menú y los logros.
    public static string ResumenExamen()
    {
        if (!TieneExamen)
        {
            return "Examen: aún no lo presentas";
        }
        return "Último examen: " + ExamenCorrectas + "/" + Revista.Preguntas.Length + " (" + ExamenPorcentaje + " %)  ·  Mejor: " + ExamenMejor + " %";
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

    // Avisa a los contadores (por ejemplo, después de borrar todo).
    public static void Refrescar()
    {
        AlCambiar?.Invoke();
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
