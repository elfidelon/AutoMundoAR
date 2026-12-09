using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Galeria : MonoBehaviour
{
    private const float duracionSacudida = 0.32f;

    private static readonly Color tintaSilueta = new Color32(0x87, 0x99, 0xB4, 0xFF);

    [SerializeField] private Image[] dibujos;
    [SerializeField] private Sprite[] spritesColor;
    [SerializeField] private Sprite[] spritesSilueta;
    [SerializeField] private TMP_Text[] nombres;
    [SerializeField] private TMP_Text[] pistas;
    [SerializeField] private Image[] estados;
    [SerializeField] private Sprite spriteAbierto;
    [SerializeField] private Sprite spriteCerrado;

    [SerializeField] private GameObject escenario;
    [SerializeField] private ControladorModelo modelo;
    [SerializeField] private ControlesModelo controles;
    [SerializeField] private TMP_Text pagina;
    [SerializeField] private TMP_Text nombre;
    [SerializeField] private TMP_Text dato;
    [SerializeField] private GameObject avisoProvisional;

    private Vector2[] posiciones;
    private int indice;

    private void Awake()
    {
        posiciones = new Vector2[dibujos.Length];
        for (int i = 0; i < dibujos.Length; i++)
        {
            posiciones[i] = dibujos[i].rectTransform.anchoredPosition;
        }
    }

    public void EntrarGaleria()
    {
        for (int i = 0; i < dibujos.Length; i++)
        {
            Revista.Modelo datos = Revista.Modelos[i];
            bool abierto = Datos.Desbloqueado(i);
            dibujos[i].sprite = abierto ? spritesColor[i] : spritesSilueta[i];
            dibujos[i].color = abierto ? Color.white : tintaSilueta;
            estados[i].sprite = abierto ? spriteAbierto : spriteCerrado;
            nombres[i].text = datos.nombre;
            pistas[i].text = abierto ? datos.pagina : "Escanea " + datos.pagina;
        }
    }

    public void Tocar(int tarjeta)
    {
        if (Datos.Desbloqueado(tarjeta))
        {
            indice = tarjeta;
            Navegador.Instancia.Ir("Visor");
        }
        else
        {
            Sonidos.Error();
            StartCoroutine(Sacudir(tarjeta));
        }
    }

    private IEnumerator Sacudir(int tarjeta)
    {
        RectTransform dibujo = dibujos[tarjeta].rectTransform;
        for (float t = 0f; t < duracionSacudida; t += Time.unscaledDeltaTime)
        {
            float fuerza = 1f - t / duracionSacudida;
            dibujo.anchoredPosition = posiciones[tarjeta] + Vector2.right * Mathf.Sin(t * 60f) * 14f * fuerza;
            yield return null;
        }
        dibujo.anchoredPosition = posiciones[tarjeta];
    }

    public void EntrarVisor()
    {
        Revista.Modelo datos = Revista.Modelos[indice];
        pagina.text = datos.pagina.ToUpperInvariant() + " / " + (indice + 1).ToString("00");
        nombre.text = datos.nombre.ToUpperInvariant();
        dato.text = datos.datoCorto;
        avisoProvisional.SetActive(Revista.ModeloProvisional(indice));
        escenario.SetActive(true);
        controles.Conectar(modelo, indice);
    }

    public void SalirVisor()
    {
        controles.Soltar();
        escenario.SetActive(false);
    }

    public void AbrirFicha()
    {
        Ventanas.Instancia.AbrirFicha(indice);
    }
}
