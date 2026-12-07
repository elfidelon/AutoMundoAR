using System;
using UnityEngine;

// Catálogo de logros. Cada logro se guarda en PlayerPrefs con la clave "logro_<id>"
// y solo se desbloquea una vez: la segunda vez no repite el aviso ni la recompensa.
public static class Logros
{
    public const string Primera = "primera";
    public const string Coleccionista = "coleccionista";
    public const string Curioso = "curioso";
    public const string Mecanico = "mecanico";
    public const string Piloto = "piloto";
    public const string Claxon = "claxon";
    public const string Copa = "copa";
    public const string Oro = "oro";

    public class Logro
    {
        public string id;
        public string nombre;
        public string condicion;
        public string insignia;
        public bool secreto;
        public string pista;
    }

    public static readonly Logro[] Todos =
    {
        new Logro { id = Primera, nombre = "Primera vuelta", condicion = "Escanea tu primera página.", insignia = "ins_primera" },
        new Logro { id = Coleccionista, nombre = "Coleccionista", condicion = "Escanea las " + Revista.TotalTargets + " páginas de la revista.", insignia = "ins_coleccionista" },
        new Logro { id = Curioso, nombre = "Curioso", condicion = "Lee la ficha de los " + Revista.TotalTargets + " modelos.", insignia = "ins_curioso" },
        new Logro { id = Mecanico, nombre = "Mecánico", condicion = "Desarma el motor V8.", insignia = "ins_mecanico" },
        new Logro
        {
            id = Piloto, nombre = "Piloto", insignia = "ins_piloto",
            condicion = "Aprueba el Examen AR con " + Revista.MinimoAprobar + "/" + Revista.Preguntas.Length + ".",
        },
        // Los tres easter eggs. Hasta ganarlos se ven como «Logro secreto» con su pista,
        // la misma que viene escondida en la revista impresa.
        new Logro
        {
            id = Claxon, nombre = "Claxon secreto", insignia = "ins_claxon", secreto = true,
            condicion = "Tocaste 5 veces seguidas el claxon del clásico.",
            pista = "Hay un secreto escondido en los clásicos.",
        },
        new Logro
        {
            id = Copa, nombre = "Copa escondida", insignia = "ins_copa", secreto = true,
            condicion = "Escaneaste la contraportada: era un marcador secreto.",
            pista = "La última página también se mira de cerca.",
        },
        new Logro
        {
            id = Oro, nombre = "Pintura de oro", insignia = "ins_oro", secreto = true,
            condicion = "15 de 15 en el examen: ya tienes el color dorado.",
            pista = "Una vuelta sin errores brilla en dorado.",
        },
    };

    public const string NombreSecreto = "Logro secreto";
    public const int TotalSecretos = 3;

    public static int Ganados
    {
        get
        {
            int total = 0;
            foreach (Logro logro in Todos)
            {
                if (Tiene(logro.id))
                {
                    total++;
                }
            }
            return total;
        }
    }

    public static bool Tiene(string id)
    {
        return PlayerPrefs.GetInt("logro_" + id, 0) == 1;
    }

    // Devuelve true solo la primera vez: guarda el logro y avisa al jugador.
    public static bool Desbloquear(string id)
    {
        if (Tiene(id))
        {
            return false;
        }
        PlayerPrefs.SetInt("logro_" + id, 1);
        PlayerPrefs.Save();
        if (AvisoPuntos.Instancia != null)
        {
            AvisoPuntos.Instancia.Mostrar("Logro desbloqueado  ·  " + Buscar(id).nombre);
        }
        return true;
    }

    public static Logro Buscar(string id)
    {
        return Array.Find(Todos, logro => logro.id == id);
    }

    // Curioso: cuenta las fichas abiertas de los modelos que tienen página.
    public static int FichasLeidas
    {
        get
        {
            int total = 0;
            for (int i = 0; i < Revista.TotalTargets; i++)
            {
                if (PlayerPrefs.GetInt("ficha_" + Revista.Modelos[i].id, 0) == 1)
                {
                    total++;
                }
            }
            return total;
        }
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
            Desbloquear(Curioso);
        }
    }
}
