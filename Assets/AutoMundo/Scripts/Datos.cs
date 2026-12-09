using System;
using UnityEngine;

public static class Datos
{
    public const int LargoMaximo = 14;

    public static event Action AlCambiar;

    public static string NombreGuardado => PlayerPrefs.GetString("nombre", "").Trim();
    public static bool TieneNombre => NombreGuardado.Length > 0;
    public static string Nombre => (TieneNombre ? NombreGuardado : "Piloto").Split(' ')[0];

    public static float VolumenMusica => PlayerPrefs.GetFloat("volumen_musica", 0.6f);
    public static float VolumenEfectos => PlayerPrefs.GetFloat("volumen_efectos", 0.9f);
    public static bool MusicaActiva => PlayerPrefs.GetInt("musica_activa", 1) == 1;

    public static int Puntos => PlayerPrefs.GetInt("puntos", 0);
    public static int Descubiertos => Contar("descubierto_");
    public static int FichasLeidas => Contar("ficha_");

    public static bool TieneExamen => PlayerPrefs.HasKey("examen_correctas");
    public static int ExamenCorrectas => PlayerPrefs.GetInt("examen_correctas", 0);
    public static int ExamenPorcentaje => PlayerPrefs.GetInt("examen_porcentaje", 0);
    public static int ExamenMejor => PlayerPrefs.GetInt("examen_mejor", 0);

    public static string Limpiar(string nombre)
    {
        string limpio = string.Join(" ", (nombre ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        return limpio.Length > LargoMaximo ? limpio.Substring(0, LargoMaximo).Trim() : limpio;
    }

    public static void GuardarNombre(string nombre)
    {
        PlayerPrefs.SetString("nombre", Limpiar(nombre));
        Guardar();
    }

    public static void CambiarVolumenMusica(float valor)
    {
        PlayerPrefs.SetFloat("volumen_musica", Mathf.Clamp01(valor));
        AlCambiar?.Invoke();
    }

    public static void CambiarVolumenEfectos(float valor)
    {
        PlayerPrefs.SetFloat("volumen_efectos", Mathf.Clamp01(valor));
        AlCambiar?.Invoke();
    }

    public static void CambiarMusica(bool activa)
    {
        PlayerPrefs.SetInt("musica_activa", activa ? 1 : 0);
        Guardar();
    }

    public static bool Desbloqueado(int modelo)
    {
        return PlayerPrefs.GetInt("descubierto_" + Revista.Modelos[modelo].id, 0) == 1;
    }

    public static bool Descubrir(int modelo)
    {
        if (modelo >= Revista.TotalTargets || Desbloqueado(modelo))
        {
            return false;
        }
        PlayerPrefs.SetInt("descubierto_" + Revista.Modelos[modelo].id, 1);
        Sumar(Revista.PuntosTarget);
        return true;
    }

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

    public static void LeerFicha(int modelo)
    {
        if (modelo >= Revista.TotalTargets)
        {
            return;
        }
        PlayerPrefs.SetInt("ficha_" + Revista.Modelos[modelo].id, 1);
        PlayerPrefs.Save();
        if (FichasLeidas >= Revista.TotalTargets)
        {
            Desbloquear("curioso");
        }
    }

    public static int Porcentaje(int correctas)
    {
        return Mathf.RoundToInt(100f * correctas / Revista.Preguntas.Length);
    }

    public static void GuardarExamen(int correctas)
    {
        int porcentaje = Porcentaje(correctas);
        PlayerPrefs.SetInt("examen_correctas", correctas);
        PlayerPrefs.SetInt("examen_incorrectas", Revista.Preguntas.Length - correctas);
        PlayerPrefs.SetInt("examen_porcentaje", porcentaje);
        PlayerPrefs.SetInt("examen_mejor", Mathf.Max(porcentaje, ExamenMejor));
        PlayerPrefs.SetInt("examen_intentos", PlayerPrefs.GetInt("examen_intentos", 0) + 1);
        Guardar();
    }

    public static string ResumenExamen()
    {
        if (!TieneExamen)
        {
            return "Examen: aún no lo presentas";
        }
        return "Último examen: " + ExamenCorrectas + "/" + Revista.Preguntas.Length + " (" + ExamenPorcentaje + " %)  ·  Mejor: " + ExamenMejor + " %";
    }

    public static bool AprobarExamen()
    {
        if (!Desbloquear("piloto"))
        {
            return false;
        }
        Sumar(Revista.PuntosAprobar);
        return true;
    }

    public static bool Tiene(string logro)
    {
        return PlayerPrefs.GetInt("logro_" + logro, 0) == 1;
    }

    public static int LogrosGanados
    {
        get
        {
            int total = 0;
            foreach (Revista.Logro logro in Revista.Logros)
            {
                if (Tiene(logro.id))
                {
                    total++;
                }
            }
            return total;
        }
    }

    public static bool Desbloquear(string logro)
    {
        if (Tiene(logro))
        {
            return false;
        }
        PlayerPrefs.SetInt("logro_" + logro, 1);
        Guardar();
        Interfaz.Avisar("Logro desbloqueado  ·  " + Revista.BuscarLogro(logro).nombre);
        return true;
    }

    public static void BorrarTodo()
    {
        PlayerPrefs.DeleteAll();
        Guardar();
    }

    private static int Contar(string clave)
    {
        int total = 0;
        for (int i = 0; i < Revista.TotalTargets; i++)
        {
            if (PlayerPrefs.GetInt(clave + Revista.Modelos[i].id, 0) == 1)
            {
                total++;
            }
        }
        return total;
    }

    private static void Sumar(int puntos)
    {
        PlayerPrefs.SetInt("puntos", Puntos + puntos);
        Guardar();
    }

    private static void Guardar()
    {
        PlayerPrefs.Save();
        AlCambiar?.Invoke();
    }
}
