using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    private const float duracionCarga = 2f;

    private static readonly Color hielo = new Color32(0xE8, 0xEE, 0xF8, 0xFF);
    private static readonly Color ambar = new Color32(0xF5, 0xC2, 0x11, 0xFF);
    private static readonly Color verde = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color gris = new Color32(0x5B, 0x6B, 0x88, 0xFF);

    [SerializeField] private RectTransform barraCarga;
    [SerializeField] private TMP_InputField campoNombre;
    [SerializeField] private TMP_Text ayuda;
    [SerializeField] private TMP_Text resumen;
    [SerializeField] private CanvasGroup botonContinuar;
    [SerializeField] private TMP_Text etiquetaContinuar;
    [SerializeField] private TMP_Text puntosLogros;
    [SerializeField] private TMP_Text contadorLogros;
    [SerializeField] private RectTransform barraLogros;
    [SerializeField] private Image[] insignias;
    [SerializeField] private Sprite[] spritesGanadas;
    [SerializeField] private Sprite[] spritesPendientes;
    [SerializeField] private TMP_Text[] nombres;
    [SerializeField] private TMP_Text[] condiciones;
    [SerializeField] private TMP_Text[] estados;
    [SerializeField] private Image[] marcas;
    [SerializeField] private Sprite spriteGanada;
    [SerializeField] private Sprite spritePendiente;

    private bool despuesALaRevista;

    public void EntrarInicio()
    {
        StartCoroutine(Cargar());
    }

    private IEnumerator Cargar()
    {
        for (float t = 0f; t < duracionCarga; t += Time.unscaledDeltaTime)
        {
            Interfaz.Llenar(barraCarga, t / duracionCarga);
            yield return null;
        }
        Avanzar();
    }

    public void Avanzar()
    {
        StopAllCoroutines();
        despuesALaRevista = false;
        Navegador.Instancia.Reemplazar(Datos.TieneNombre ? "Menu" : "Bienvenida");
    }

    public void EntrarBienvenida()
    {
        campoNombre.text = Datos.NombreGuardado;
        ayuda.text = "Lo usaremos para saludarte en toda la app.";
        ayuda.color = hielo;
    }

    public void Arrancar()
    {
        string nombre = Datos.Limpiar(campoNombre.text);
        if (nombre.Length == 0)
        {
            ayuda.text = "Escribe tu nombre para arrancar.";
            ayuda.color = ambar;
            Sonidos.Error();
            return;
        }
        Datos.GuardarNombre(nombre);
        Interfaz.Avisar("¡Hola, " + Datos.Nombre + "! Te damos la bienvenida.");
        Navegador.Instancia.Reemplazar(despuesALaRevista ? "Revista" : "Menu");
        despuesALaRevista = false;
    }

    public void EntrarMenu()
    {
        resumen.text = "Logros: " + Datos.LogrosGanados + "/" + Revista.Logros.Length + "  ·  " + Datos.ResumenExamen();
        botonContinuar.alpha = Datos.TieneNombre ? 1f : 0.45f;
        etiquetaContinuar.text = Datos.TieneNombre ? "Continuar" : "Continuar (sin partida)";
    }

    public void NuevaExperiencia()
    {
        if (!Datos.TieneNombre)
        {
            Empezar();
            return;
        }
        Ventanas.Instancia.Preguntar("¿EMPEZAR DE CERO?",
            "Se borrará todo lo guardado: tu nombre, las páginas descubiertas, el examen, los logros y la configuración.",
            "Sí, empezar", "Cancelar", Empezar);
    }

    private void Empezar()
    {
        Datos.BorrarTodo();
        despuesALaRevista = true;
        Navegador.Instancia.Ir("Bienvenida");
    }

    public void Continuar()
    {
        if (!Datos.TieneNombre)
        {
            Sonidos.Error();
            Interfaz.Avisar("Primero toca Iniciar nueva experiencia.");
            return;
        }
        Navegador.Instancia.Ir("Revista");
    }

    public void EntrarLogros()
    {
        int ganados = Datos.LogrosGanados;
        puntosLogros.text = Datos.Puntos.ToString();
        contadorLogros.text = ganados + "/" + Revista.Logros.Length;
        Interfaz.Llenar(barraLogros, (float)ganados / Revista.Logros.Length);
        for (int i = 0; i < Revista.Logros.Length; i++)
        {
            Revista.Logro logro = Revista.Logros[i];
            bool ganado = Datos.Tiene(logro.id);
            bool oculto = logro.secreto && !ganado;
            insignias[i].sprite = ganado ? spritesGanadas[i] : spritesPendientes[i];
            nombres[i].text = oculto ? "Logro secreto" : logro.nombre;
            condiciones[i].text = oculto ? logro.pista : logro.condicion;
            estados[i].text = ganado ? "Completado" : Pendiente(logro.id);
            estados[i].color = ganado ? verde : gris;
            marcas[i].sprite = ganado ? spriteGanada : spritePendiente;
            marcas[i].color = ganado ? verde : gris;
        }
    }

    private static string Pendiente(string id)
    {
        switch (id)
        {
            case "coleccionista":
                int faltan = Revista.TotalTargets - Datos.Descubiertos;
                return "Te faltan " + faltan + (faltan == 1 ? " página." : " páginas.");
            case "curioso":
                return "Llevas " + Datos.FichasLeidas + " de " + Revista.TotalTargets + " fichas.";
            case "piloto":
                return "Tu siguiente reto.";
            default:
                return "Pendiente";
        }
    }
}
