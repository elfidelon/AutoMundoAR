using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Menú principal: Iniciar nueva experiencia, Continuar, Logros, Configuración, Créditos y Salir.
public class PantallaMenu : Pantalla
{
    [SerializeField] private TMP_Text contador;
    [SerializeField] private Barra barra;
    [SerializeField] private TMP_Text resumen;
    [SerializeField] private CanvasGroup botonContinuar;
    [SerializeField] private TMP_Text etiquetaContinuar;
    [SerializeField] private Pantalla bienvenida;

    public override void AlEntrar()
    {
        int descubiertos = Progreso.Descubiertos;
        contador.text = descubiertos + "/" + Revista.TotalTargets;
        barra.Fijar((float)descubiertos / Revista.TotalTargets);
        resumen.text = "Logros: " + Logros.Ganados + "/" + Logros.Todos.Length + "  ·  " + Progreso.ResumenExamen();
        bool hayPartida = Usuario.TieneNombre;
        botonContinuar.alpha = hayPartida ? 1f : 0.45f;
        etiquetaContinuar.text = hayPartida ? "Continuar" : "Continuar (sin partida)";
    }

    // El atrás de Android en el menú pregunta si quieres salir.
    public override bool AlRegresar()
    {
        Salir();
        return true;
    }

    public void NuevaExperiencia()
    {
        if (!Usuario.TieneNombre)
        {
            Empezar();
            return;
        }
        Global.Dialogo.Preguntar("¿EMPEZAR DE CERO?",
            "Se borrará todo lo guardado: tu nombre, las páginas descubiertas, el examen, los logros y la configuración.",
            "Sí, empezar", "Cancelar", Empezar);
    }

    private void Empezar()
    {
        Usuario.BorrarTodo();
        PantallaBienvenida.DespuesALaRevista = true;
        Navegador.Instancia.Ir(bienvenida);
    }

    public void Continuar()
    {
        if (!Usuario.TieneNombre)
        {
            Sonidos.Instancia.Error();
            AvisoPuntos.Instancia.Mostrar("Primero toca Iniciar nueva experiencia.");
            return;
        }
        Escenas.Cargar(Escenas.Revista);
    }

    public void Configuracion()
    {
        Global.Ajustes.Abrir();
    }

    public void Salir()
    {
        Global.Dialogo.Preguntar("¿SALIR DE AUTOMUNDO AR?",
            "Tu progreso queda guardado en este teléfono.", "Salir", "Quedarme", Cerrar);
    }

    private static void Cerrar()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
