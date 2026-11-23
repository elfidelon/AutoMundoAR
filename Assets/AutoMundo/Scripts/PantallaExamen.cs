using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

// Examen de 15 preguntas. Marca la respuesta en verde o rojo y explica antes de seguir.
public class PantallaExamen : Pantalla
{
    private const string pistaInicial = "Observa el modelo y elige una respuesta.";
    private const string pistaEscaneo = "Busca la página en tu revista";

    private static readonly Color fondoNormal = new Color32(0xE8, 0xEE, 0xF8, 0xFF);
    private static readonly Color textoNormal = new Color32(0x0B, 0x2A, 0x5E, 0xFF);
    private static readonly Color circuloNormal = new Color32(0x0B, 0x2A, 0x5E, 0xFF);
    private static readonly Color verde = new Color32(0x1F, 0xA9, 0x71, 0xFF);
    private static readonly Color rojo = new Color32(0xD8, 0x35, 0x2A, 0xFF);

    [SerializeField] private TMP_Text contador;
    [SerializeField] private TMP_Text fraccion;
    [SerializeField] private Barra barra;
    [SerializeField] private TMP_Text tipo;
    [SerializeField] private TMP_Text pregunta;
    [SerializeField] private TMP_Text pagina;
    [SerializeField] private Image dibujo;
    [SerializeField] private Sprite[] dibujos;
    [SerializeField] private Sprite spriteEscaneo;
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
    [SerializeField] private PantallaResultado resultado;

    private int indice;
    private int aciertos;

    public override void AlEntrar()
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
            Sonidos.Instancia.Encontrado();
        }
        else
        {
            Sonidos.Instancia.Error();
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
        }
        else
        {
            resultado.Preparar(aciertos);
            Navegador.Instancia.Reemplazar(resultado);
        }
    }

    private void Mostrar()
    {
        Revista.Pregunta actual = Revista.Preguntas[indice];
        int total = Revista.Preguntas.Length;
        contador.text = "PREGUNTA " + (indice + 1) + " DE " + total;
        fraccion.text = (indice + 1) + "/" + total;
        barra.Fijar((float)(indice + 1) / total);
        tipo.text = actual.tipo.ToUpperInvariant();
        pregunta.text = actual.texto;
        bool sinPista = actual.modelo == Revista.SinPista;
        pagina.text = sinPista ? pistaEscaneo : "Página: " + Revista.Modelos[actual.modelo].pagina;
        dibujo.sprite = sinPista ? spriteEscaneo : dibujos[actual.modelo];
        retroalimentacion.text = pistaInicial;
        botonSiguiente.SetActive(false);
        for (int i = 0; i < botones.Length; i++)
        {
            botones[i].interactable = true;
            fondos[i].color = fondoNormal;
            textos[i].text = actual.opciones[i];
            textos[i].color = textoNormal;
            circulos[i].color = circuloNormal;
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
}
