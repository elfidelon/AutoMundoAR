using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

// Calificación final. Con 12 de 15 o más se gana el logro Piloto.
public class PantallaResultado : Pantalla
{
    private const int minimoCasi = 9;

    [SerializeField] private TMP_Text calificacion;
    [SerializeField] private TMP_Text titular;
    [SerializeField] private TMP_Text subtitulo;
    [SerializeField] private TMP_Text detalle;
    [SerializeField] private Image insignia;
    [SerializeField] private Sprite spriteGanada;
    [SerializeField] private Sprite spritePendiente;
    [SerializeField] private GameObject pastillaPuntos;
    [SerializeField] private TMP_Text etiquetaPuntos;
    [SerializeField] private TMP_Text etiquetaPrincipal;
    [SerializeField] private Pantalla logros;
    [SerializeField] private Pantalla examen;

    private int aciertos;
    private bool aprobado;

    public void Preparar(int total)
    {
        aciertos = total;
    }

    public override void AlEntrar()
    {
        aprobado = aciertos >= Revista.MinimoAprobar;
        calificacion.text = aciertos + "/" + Revista.Preguntas.Length;
        insignia.sprite = aprobado ? spriteGanada : spritePendiente;
        etiquetaPrincipal.text = aprobado ? "Ver logros" : "Repetir examen";

        bool primeraVez = aprobado && Progreso.AprobarExamen();
        pastillaPuntos.SetActive(primeraVez);
        etiquetaPuntos.text = "+" + Revista.PuntosAprobar + " pts";
        titular.text = aprobado ? "¡A TODA MÁQUINA!" : "UNA VUELTA MÁS";
        subtitulo.text = aprobado ? "INSIGNIA PILOTO" : aciertos >= minimoCasi ? "TE FALTÓ POCO" : "SIGUE PRACTICANDO";
        detalle.text = aprobado
            ? "Ya conoces lo que mueve al mundo, " + Usuario.NombreCorto + "."
            : Usuario.NombreCorto + ", necesitas " + Revista.MinimoAprobar + "/" + Revista.Preguntas.Length + " para ganar Piloto.\nExplora los modelos y vuelve a intentarlo.";
        if (aprobado)
        {
            Sonidos.Instancia.Logro();
        }
    }

    public void AccionPrincipal()
    {
        Navegador.Instancia.Reemplazar(aprobado ? logros : examen);
    }
}
