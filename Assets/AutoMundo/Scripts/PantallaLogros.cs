using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

// Puntos, autos descubiertos y los logros con su estado. El logro secreto no se revela hasta ganarlo.
public class PantallaLogros : Pantalla
{
    private const string textoReiniciar = "Reiniciar progreso";
    private const string textoConfirmar = "Toca otra vez para borrar todo";

    private static readonly Color colorGanada = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color colorPendiente = new Color32(0x5B, 0x6B, 0x88, 0xFF);

    [SerializeField] private TMP_Text puntos;
    [SerializeField] private TMP_Text contador;
    [SerializeField] private Barra barra;
    [SerializeField] private TMP_Text contadorLogros;
    [SerializeField] private Barra barraLogros;
    [SerializeField] private Image[] insignias;
    [SerializeField] private Sprite[] spritesGanadas;
    [SerializeField] private Sprite[] spritesPendientes;
    [SerializeField] private TMP_Text[] nombres;
    [SerializeField] private TMP_Text[] condiciones;
    [SerializeField] private TMP_Text[] estados;
    [SerializeField] private Image[] marcas;
    [SerializeField] private Sprite spriteGanada;
    [SerializeField] private Sprite spritePendiente;
    [SerializeField] private TMP_Text etiquetaReiniciar;

    private bool confirmando;

    public override void AlEntrar()
    {
        confirmando = false;
        etiquetaReiniciar.text = textoReiniciar;
        int descubiertos = Progreso.Descubiertos;
        puntos.text = Progreso.Puntos.ToString();
        contador.text = descubiertos + "/" + Revista.TotalTargets;
        barra.Fijar((float)descubiertos / Revista.TotalTargets);

        int ganados = Logros.Ganados;
        contadorLogros.text = ganados + "/" + Logros.Todos.Length;
        barraLogros.Fijar((float)ganados / Logros.Todos.Length);
        for (int i = 0; i < Logros.Todos.Length; i++)
        {
            Mostrar(i, Logros.Todos[i]);
        }
    }

    public void Reiniciar()
    {
        if (!confirmando)
        {
            confirmando = true;
            etiquetaReiniciar.text = textoConfirmar;
            return;
        }
        Progreso.Reiniciar();
        AlEntrar();
    }

    private void Mostrar(int indice, Logros.Logro logro)
    {
        bool ganado = Logros.Tiene(logro.id);
        bool oculto = logro.secreto && !ganado;
        insignias[indice].sprite = ganado ? spritesGanadas[indice] : spritesPendientes[indice];
        nombres[indice].text = oculto ? Logros.NombreSecreto : logro.nombre;
        condiciones[indice].text = oculto ? Logros.PistaSecreta : logro.condicion;
        estados[indice].text = ganado ? "Completado" : Pendiente(logro.id);
        estados[indice].color = ganado ? colorGanada : colorPendiente;
        marcas[indice].sprite = ganado ? spriteGanada : spritePendiente;
        marcas[indice].color = ganado ? colorGanada : colorPendiente;
    }

    // Cuánto falta, para los logros que se pueden medir.
    private static string Pendiente(string id)
    {
        switch (id)
        {
            case Logros.Coleccionista:
                int faltan = Revista.TotalTargets - Progreso.Descubiertos;
                return "Te faltan " + faltan + (faltan == 1 ? " página." : " páginas.");
            case Logros.Curioso:
                return "Llevas " + Logros.FichasLeidas + " de " + Revista.TotalTargets + " fichas.";
            case Logros.Piloto:
                return "Tu siguiente reto.";
            default:
                return "Pendiente";
        }
    }
}
