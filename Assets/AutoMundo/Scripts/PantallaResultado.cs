using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

// Resultado del examen: correctas, incorrectas, porcentaje y un mensaje según los aciertos.
// Se guarda con PlayerPrefs (Progreso.GuardarExamen). Con 12 de 15 o más se gana el logro Piloto;
// con 15 de 15, el logro secreto Pintura de oro.
public class PantallaResultado : Pantalla
{
    [SerializeField] private TMP_Text porcentaje;
    [SerializeField] private TMP_Text correctas;
    [SerializeField] private TMP_Text incorrectas;
    [SerializeField] private TMP_Text titular;
    [SerializeField] private TMP_Text subtitulo;
    [SerializeField] private TMP_Text detalle;
    [SerializeField] private Image insignia;
    [SerializeField] private Sprite spriteGanada;
    [SerializeField] private Sprite spritePendiente;
    [SerializeField] private GameObject pastillaPuntos;
    [SerializeField] private TMP_Text etiquetaPuntos;
    [SerializeField] private Pantalla examen;

    private int aciertos;
    private bool guardado;

    public void Preparar(int total)
    {
        aciertos = total;
        guardado = false;
    }

    public override void AlEntrar()
    {
        int total = Revista.Preguntas.Length;
        bool aprobado = aciertos >= Revista.MinimoAprobar;
        if (!guardado)
        {
            Progreso.GuardarExamen(aciertos);
            guardado = true;
        }

        porcentaje.text = Progreso.Porcentaje(aciertos) + " %";
        correctas.text = aciertos.ToString();
        incorrectas.text = (total - aciertos).ToString();
        Revista.Retroalimentacion retro = Revista.Calificar(aciertos);
        titular.text = retro.titular;
        detalle.text = Usuario.NombreCorto + ", " + retro.mensaje;
        insignia.sprite = aprobado ? spriteGanada : spritePendiente;
        subtitulo.text = aprobado ? "APROBADO  ·  INSIGNIA PILOTO" : "NECESITAS " + Revista.MinimoAprobar + " DE " + total;

        bool primeraVez = aprobado && Progreso.AprobarExamen();
        pastillaPuntos.SetActive(primeraVez);
        etiquetaPuntos.text = "+" + Revista.PuntosAprobar + " pts";
        if (aprobado)
        {
            Sonidos.Instancia.Logro();
        }
        // Easter egg: una vuelta perfecta desbloquea la pintura de oro para todos los modelos.
        if (aciertos == total && !Logros.Tiene(Logros.Oro))
        {
            Sonidos.Vibrar();
            AvisoPuntos.Instancia.Mostrar("¡Easter egg! Desbloqueaste la pintura de oro");
            Logros.Desbloquear(Logros.Oro);
        }
        else
        {
            Sonidos.Instancia.Error();
        }
    }

    public void Repetir()
    {
        Navegador.Instancia.Reemplazar(examen);
    }
}
