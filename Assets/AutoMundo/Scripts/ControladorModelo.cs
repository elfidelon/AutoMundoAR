using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// El modelo 3D: giro, zoom, color de pintura y sonido del motor.
// Se usa igual sobre el Image Target, en la simulación y en el Visor.
public class ControladorModelo : MonoBehaviour
{
    public const float ZoomMinimo = 0.6f;
    public const float ZoomMaximo = 1.8f;

    private const float velocidadGiro = 45f;
    private const float alturaSalto = 0.03f;
    private const float duracionSalto = 0.45f;
    private const float alturaVuelo = 0.22f;
    private const float duracionVuelo = 2.4f;

    [SerializeField] private Transform nodoGiro;
    [SerializeField] private Transform nodoEscala;
    [SerializeField] private Transform nodoSalto;
    [SerializeField] private Renderer[] carroceria;
    [SerializeField] private Color colorOriginal = Color.white;
    [SerializeField] private AudioSource motor;

    private MaterialPropertyBlock propiedades;
    private float giroInicial;
    private readonly Dictionary<int, GameObject> variantes = new Dictionary<int, GameObject>();
    private GameObject contenidoOriginal;
    private GameObject varianteActual;
    private Renderer[] carroceriaOriginal;
    private Color pinturaOriginal;
    private int modeloElegido = -1;

    public bool UsaModeloImportado => varianteActual != null;

    // La misma cámara y el mismo visor conservan sus controles. Cada página elige
    // su propio prefab normalizado a 16 cm; los modelos pendientes usan el original.
    public void SeleccionarModelo(int indice)
    {
        if (indice < 0 || indice >= Revista.Modelos.Length || modeloElegido == indice)
        {
            return;
        }
        if (contenidoOriginal == null)
        {
            Transform original = nodoSalto.Find("Auto");
            if (original == null)
            {
                Debug.LogWarning("El controlador no tiene su contenido original.", this);
                return;
            }
            contenidoOriginal = original.gameObject;
            carroceriaOriginal = carroceria;
            pinturaOriginal = colorOriginal;
        }
        if (varianteActual != null)
        {
            if (varianteActual.TryGetComponent(out AccionPieza anterior))
            {
                anterior.Detener();
            }
            varianteActual.SetActive(false);
        }
        varianteActual = null;
        GameObject prefab = Resources.Load<GameObject>("Modelos/" + Revista.Modelos[indice].id);
        contenidoOriginal.SetActive(prefab == null);
        carroceria = carroceriaOriginal;
        colorOriginal = pinturaOriginal;
        modeloElegido = indice;
        if (prefab == null)
        {
            return;
        }
        if (!variantes.TryGetValue(indice, out varianteActual))
        {
            varianteActual = Instantiate(prefab, nodoSalto, false);
            varianteActual.name = "Blendkit_" + Revista.Modelos[indice].id;
            variantes.Add(indice, varianteActual);
        }
        varianteActual.SetActive(true);
        carroceria = varianteActual.GetComponentsInChildren<Renderer>(true)
            .Where(pieza => pieza.sharedMaterials.Any(EsPintura)).ToArray();
        Material pintura = carroceria.SelectMany(pieza => pieza.sharedMaterials).FirstOrDefault(EsPintura);
        if (pintura != null && pintura.HasProperty("_BaseColor"))
        {
            colorOriginal = pintura.GetColor("_BaseColor");
        }
    }

    private static bool EsPintura(Material material)
    {
        return material != null && material.name.StartsWith("Carroceria");
    }

    public bool Rotando { get; private set; }
    public float Zoom { get; private set; } = 1f;
    public bool SonidoEncendido => motor != null && motor.isPlaying;

    private void Awake()
    {
        propiedades = new MaterialPropertyBlock();
        giroInicial = nodoGiro.localEulerAngles.y;
    }

    private void Update()
    {
        if (Rotando)
        {
            nodoGiro.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.Self);
        }
    }

    public void AlternarRotacion()
    {
        Rotando = !Rotando;
    }

    public void GirarManual(float grados)
    {
        nodoGiro.Rotate(0f, grados, 0f, Space.Self);
    }

    public void CambiarZoom(float valor)
    {
        Zoom = Mathf.Clamp(valor, ZoomMinimo, ZoomMaximo);
        nodoEscala.localScale = Vector3.one * Zoom;
    }

    // El oro (easter egg del examen) brilla como metal; los demás colores dejan el acabado del material.
    public void Pintar(Color color, bool metalico = false)
    {
        if (propiedades == null)
        {
            propiedades = new MaterialPropertyBlock();
        }
        propiedades.Clear();
        propiedades.SetColor("_BaseColor", color);
        if (metalico)
        {
            propiedades.SetFloat("_Metallic", 0.55f);
            propiedades.SetFloat("_Smoothness", 0.75f);
        }
        foreach (Renderer pieza in carroceria)
        {
            // Conserva vidrio, llantas y cromos cuando una malla tiene varios materiales.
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
        if (motor == null)
        {
            return;
        }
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

    // Botón de acción: las piezas mecánicas traen su propia animación (AccionPieza);
    // los autos que todavía no la tienen dan un salto.
    public void Accion()
    {
        AccionPieza pieza = varianteActual != null ? varianteActual.GetComponent<AccionPieza>() : null;
        if (pieza != null)
        {
            pieza.Reproducir();
        }
        else
        {
            Saltar();
        }
    }

    public void Saltar()
    {
        StopAllCoroutines();
        StartCoroutine(AnimarSalto());
    }

    // Easter egg del claxon: el auto despega, da dos vueltas en el aire y aterriza.
    public void Despegar()
    {
        StopAllCoroutines();
        StartCoroutine(AnimarVuelo());
    }

    public void Restablecer()
    {
        StopAllCoroutines();
        if (varianteActual != null && varianteActual.TryGetComponent(out AccionPieza pieza))
        {
            pieza.Detener();
        }
        nodoSalto.localPosition = Vector3.zero;
        nodoSalto.localRotation = Quaternion.identity;
        Rotando = false;
        if (motor != null)
        {
            motor.Stop();
        }
        CambiarZoom(1f);
        nodoGiro.localRotation = Quaternion.Euler(0f, giroInicial, 0f);
        Pintar(colorOriginal);
    }

    private IEnumerator AnimarSalto()
    {
        for (float t = 0f; t < duracionSalto; t += Time.deltaTime)
        {
            nodoSalto.localPosition = Vector3.up * alturaSalto * Mathf.Sin(Mathf.PI * t / duracionSalto);
            yield return null;
        }
        nodoSalto.localPosition = Vector3.zero;
    }

    private IEnumerator AnimarVuelo()
    {
        for (float t = 0f; t < duracionVuelo; t += Time.deltaTime)
        {
            float avance = t / duracionVuelo;
            float giro = 720f * Mathf.SmoothStep(0f, 1f, avance);
            float inclinacion = 25f * Mathf.Sin(Mathf.PI * avance);
            nodoSalto.localPosition = Vector3.up * alturaVuelo * Mathf.Sin(Mathf.PI * avance);
            nodoSalto.localRotation = Quaternion.Euler(inclinacion, giro, 0f);
            yield return null;
        }
        nodoSalto.localPosition = Vector3.zero;
        nodoSalto.localRotation = Quaternion.identity;
    }
}
