using UnityEngine;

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

    public void Despegar()
    {
        animador.SetTrigger("Despegar");
    }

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
