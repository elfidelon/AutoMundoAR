using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Examen : MonoBehaviour
{
    private static readonly Color fondoNormal = new Color32(0xE8, 0xEE, 0xF8, 0xFF);
    private static readonly Color azulMarino = new Color32(0x0B, 0x2A, 0x5E, 0xFF);
    private static readonly Color verde = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color rojo = new Color32(0xD8, 0x35, 0x2A, 0xFF);

    [SerializeField] private TMP_Text contador;
    [SerializeField] private TMP_Text fraccion;
    [SerializeField] private RectTransform barra;
    [SerializeField] private TMP_Text tipo;
    [SerializeField] private TMP_Text pregunta;
    [SerializeField] private TMP_Text pagina;
    [SerializeField] private Image dibujo;
    [SerializeField] private Sprite[] dibujos;
    [SerializeField] private Button[] botones;
    [SerializeField] private Image[] fondos;
    [SerializeField] private TMP_Text[] textos;
    [SerializeField] private Image[] circulos;
    [SerializeField] private TMP_Text[] letras;
    [SerializeField] private Image[] marcas;
    [SerializeField] private Sprite spriteAcierto;
    [SerializeField] private Sprite spriteError;
    [SerializeField] private TMP_Text retroalimentacion;
    [SerializeField] private GameObject botonSiguiente;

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

    private int indice;
    private int aciertos;

    public void Empezar()
    {
        indice = 0;
        aciertos = 0;
        Mostrar();
    }

    public void Responder(int opcion)
    {
        Revista.Pregunta actual = Revista.Preguntas[indice];
        bool acerto = opcion == actual.correcta;
        if (acerto)
        {
            aciertos++;
            Sonidos.Encontrado();
        }
        else
        {
            Sonidos.Error();
            Marcar(opcion, rojo, spriteError);
        }
        Marcar(actual.correcta, verde, spriteAcierto);
        foreach (Button boton in botones)
        {
            boton.interactable = false;
        }
        retroalimentacion.text = (acerto ? "¡Correcto! " : "Casi. ") + actual.explicacion;
        botonSiguiente.SetActive(true);
    }

    public void Siguiente()
    {
        indice++;
        if (indice < Revista.Preguntas.Length)
        {
            Mostrar();
            return;
        }
        MostrarResultado();
        Navegador.Instancia.Reemplazar("Resultado");
    }

    public void Repetir()
    {
        Navegador.Instancia.Reemplazar("Examen");
    }

    private void Mostrar()
    {
        Revista.Pregunta actual = Revista.Preguntas[indice];
        int total = Revista.Preguntas.Length;
        contador.text = "PREGUNTA " + (indice + 1) + " DE " + total;
        fraccion.text = (indice + 1) + "/" + total;
        Interfaz.Llenar(barra, (float)(indice + 1) / total);
        tipo.text = actual.tipo.ToUpperInvariant();
        pregunta.text = actual.texto;
        pagina.text = "Página: " + Revista.Modelos[actual.modelo].pagina;
        dibujo.sprite = dibujos[actual.modelo];
        retroalimentacion.text = "Observa el modelo y elige una respuesta.";
        botonSiguiente.SetActive(false);
        for (int i = 0; i < botones.Length; i++)
        {
            botones[i].interactable = true;
            fondos[i].color = fondoNormal;
            textos[i].text = actual.opciones[i];
            textos[i].color = azulMarino;
            circulos[i].color = azulMarino;
            letras[i].color = Color.white;
            marcas[i].gameObject.SetActive(false);
        }
    }

    private void Marcar(int opcion, Color color, Sprite marca)
    {
        fondos[opcion].color = color;
        textos[opcion].color = Color.white;
        circulos[opcion].color = Color.white;
        letras[opcion].color = color;
        marcas[opcion].sprite = marca;
        marcas[opcion].gameObject.SetActive(true);
    }

    private void MostrarResultado()
    {
        int total = Revista.Preguntas.Length;
        bool aprobado = aciertos >= Revista.MinimoAprobar;
        Datos.GuardarExamen(aciertos);

        porcentaje.text = Datos.Porcentaje(aciertos) + " %";
        correctas.text = aciertos.ToString();
        incorrectas.text = (total - aciertos).ToString();
        Revista.Retroalimentacion retro = Revista.Calificar(aciertos);
        titular.text = retro.titular;
        detalle.text = Datos.Nombre + ", " + retro.mensaje;
        insignia.sprite = aprobado ? spriteGanada : spritePendiente;
        subtitulo.text = aprobado ? "APROBADO  ·  INSIGNIA PILOTO" : "NECESITAS " + Revista.MinimoAprobar + " DE " + total;

        pastillaPuntos.SetActive(aprobado && Datos.AprobarExamen());
        etiquetaPuntos.text = "+" + Revista.PuntosAprobar + " pts";
        if (aprobado)
        {
            Sonidos.Logro();
        }
        if (aciertos == total && !Datos.Tiene("oro"))
        {
            Sonidos.Vibrar();
            Interfaz.Avisar("¡Easter egg! Desbloqueaste la pintura de oro");
            Datos.Desbloquear("oro");
        }
        else
        {
            Sonidos.Error();
        }
    }
}
