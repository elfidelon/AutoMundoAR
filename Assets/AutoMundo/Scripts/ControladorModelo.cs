using UnityEngine;

// El modelo 3D de cada página: girar, saltar, acción, zoom, color y sonido del motor.
// Girar, saltar, despegar y la acción de cada pieza son clips de animación
// (Assets/AutoMundo/Animaciones). Aquí solo se disparan sus parámetros.
public class ControladorModelo : MonoBehaviour
{
    public const float ZoomMinimo = 0.6f;
    public const float ZoomMaximo = 1.8f;

    [SerializeField] private Animator animador;
    [SerializeField] private Transform nodoEscala;
    [SerializeField] private Transform nodoSalto;
    [SerializeField] private GameObject autoOriginal;
    [SerializeField] private Renderer[] carroceria;
    [SerializeField] private Color colorOriginal = Color.white;
    [SerializeField] private AudioSource motor;

    private GameObject[] piezas;
    private GameObject piezaActual;

    public bool Rotando => animador.GetBool("Girando");
    public float Zoom => nodoEscala.localScale.x;
    public bool SonidoEncendido => motor.isPlaying;

    // Muestra el modelo de la página (Resources/Modelos/<id>). Cada uno se crea una sola vez.
    public void SeleccionarModelo(int indice)
    {
        if (piezas == null)
        {
            piezas = new GameObject[Revista.Modelos.Length];
        }
        if (piezaActual != null)
        {
            piezaActual.SetActive(false);
        }
        if (piezas[indice] == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Modelos/" + Revista.Modelos[indice].id);
            piezas[indice] = prefab != null ? Instantiate(prefab, nodoSalto, false) : autoOriginal;
        }
        piezaActual = piezas[indice];
        piezaActual.SetActive(true);
        if (piezaActual != autoOriginal)
        {
            autoOriginal.SetActive(false);
        }
        BuscarPintura();
    }

    // Las mallas con material «Carroceria...» son las que se pintan.
    private void BuscarPintura()
    {
        var conPintura = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer pieza in piezaActual.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in pieza.sharedMaterials)
            {
                if (EsPintura(material))
                {
                    conPintura.Add(pieza);
                    colorOriginal = material.GetColor("_BaseColor");
                    break;
                }
            }
        }
        carroceria = conPintura.ToArray();
    }

    private static bool EsPintura(Material material)
    {
        return material != null && material.name.StartsWith("Carroceria");
    }

    public void AlternarRotacion()
    {
        animador.SetBool("Girando", !Rotando);
    }

    public void CambiarZoom(float valor)
    {
        nodoEscala.localScale = Vector3.one * Mathf.Clamp(valor, ZoomMinimo, ZoomMaximo);
    }

    // El oro (easter egg del examen) brilla como metal.
    public void Pintar(Color color, bool metalico = false)
    {
        var propiedades = new MaterialPropertyBlock();
        propiedades.SetColor("_BaseColor", color);
        if (metalico)
        {
            propiedades.SetFloat("_Metallic", 0.55f);
            propiedades.SetFloat("_Smoothness", 0.75f);
        }
        foreach (Renderer pieza in carroceria)
        {
            // Solo el material de pintura; vidrios, llantas y cromos se quedan igual.
            Material[] materiales = pieza.sharedMaterials;
            for (int i = 0; i < materiales.Length; i++)
            {
                if (EsPintura(materiales[i]))
                {
                    pieza.SetPropertyBlock(propiedades, i);
                }
            }
        }
    }

    public void AlternarSonido()
    {
        if (motor.isPlaying)
        {
            motor.Stop();
        }
        else
        {
            motor.volume = Usuario.VolumenEfectos;
            motor.Play();
        }
    }

    // Botón de acción: cada pieza trae su clip «Accion» (puertas, batería, motor...)
    // y el auto que no tiene uno da un salto.
    public void Accion()
    {
        Animator animadorPieza = piezaActual.GetComponent<Animator>();
        if (animadorPieza != null)
        {
            animadorPieza.SetTrigger("Accion");
        }
        else
        {
            animador.SetTrigger("Saltar");
        }
    }

    // Easter egg del claxon: el auto despega, da dos vueltas en el aire y aterriza.
    public void Despegar()
    {
        animador.SetTrigger("Despegar");
    }

    // Regresa todo a como empezó: animaciones quietas, tamaño, color y sin sonido.
    public void Restablecer()
    {
        animador.Rebind();
        if (piezaActual != null && piezaActual.TryGetComponent(out Animator animadorPieza))
        {
            animadorPieza.Rebind();
        }
        motor.Stop();
        CambiarZoom(1f);
        Pintar(colorOriginal);
    }
}
