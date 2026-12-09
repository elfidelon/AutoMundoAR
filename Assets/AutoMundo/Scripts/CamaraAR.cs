using TMPro;
using UnityEngine;
using Vuforia;
using Image = UnityEngine.UI.Image;

public class CamaraAR : MonoBehaviour
{
    private const string mensajeBuscar = "Apunta a una página\nde la revista";
    private const string mensajeError = "No se pudo abrir la cámara. Revisa el permiso.";
    private const int indiceClasico = 1;
    private const int indiceMotor = 4;
    private const int toquesSecretos = 5;
    private const float pausaMaxima = 2f;

    private static readonly Color puntoApagado = new Color(1f, 1f, 1f, 0.35f);
    private static readonly Color puntoEncendido = new Color32(0xF5, 0xC2, 0x11, 0xFF);

    [SerializeField] private GameObject capaBusqueda;
    [SerializeField] private GameObject capaModelo;
    [SerializeField] private TMP_Text mensaje;
    [SerializeField] private TMP_Text paginas;
    [SerializeField] private Image[] puntosPagina;
    [SerializeField] private TMP_Text etiquetaModelo;
    [SerializeField] private GameObject avisoProvisional;
    [SerializeField] private TMP_Text etiquetaAccion;
    [SerializeField] private Image iconoAccion;
    [SerializeField] private Sprite[] iconosAccion;
    [SerializeField] private ControlesModelo controles;
    [SerializeField] private ControladorModelo modeloTarget;
    [SerializeField] private ControladorModelo modeloSimulado;
    [SerializeField] private Transform[] targets;

    private int modeloActual = -1;
    private int siguienteSimulado;
    private int toquesClaxon;
    private float ultimoToque;
    private bool enPantalla;

    public void Entrar()
    {
        enPantalla = true;
        modeloSimulado.gameObject.SetActive(false);
        Buscar();
        EncenderCamara();
    }

    public void Salir()
    {
        enPantalla = false;
        controles.Soltar();
        modeloActual = -1;
        modeloSimulado.gameObject.SetActive(false);
        ApagarCamara();
    }

    public void TargetEncontrado(int modelo)
    {
        if (enPantalla)
        {
            modeloSimulado.gameObject.SetActive(false);
            LlevarModelo(modelo);
            Mostrar(modelo, modeloTarget);
        }
    }

    private void LlevarModelo(int modelo)
    {
        if (modelo >= targets.Length || modeloTarget.transform.parent == targets[modelo])
        {
            return;
        }
        modeloTarget.transform.SetParent(targets[modelo], false);
        foreach (Renderer pieza in modeloTarget.GetComponentsInChildren<Renderer>(true))
        {
            pieza.enabled = true;
        }
    }

    public void TargetPerdido(int modelo)
    {
        if (enPantalla && modeloActual == modelo && controles.Modelo == modeloTarget)
        {
            Buscar();
        }
    }

    public void Simular()
    {
        int modelo = siguienteSimulado;
        siguienteSimulado = (siguienteSimulado + 1) % Revista.TotalTargets;
        controles.Soltar();
        modeloSimulado.gameObject.SetActive(true);
        Mostrar(modelo, modeloSimulado);
    }

    public void AccionDelModelo()
    {
        controles.Registrar("accion");
        if (modeloActual == indiceClasico)
        {
            Sonidos.Claxon();
            if (ClaxonSecreto())
            {
                controles.Modelo.Despegar();
                Sonidos.Logro();
                Sonidos.Vibrar();
                Interfaz.Avisar("¡Easter egg! Encontraste el claxon secreto");
                Datos.Desbloquear("claxon");
                return;
            }
        }
        else if (modeloActual == Revista.ModeloSecreto)
        {
            Sonidos.Logro();
        }
        controles.Modelo.Accion();
        if (modeloActual == indiceMotor)
        {
            Datos.Desbloquear("mecanico");
        }
    }

    private bool ClaxonSecreto()
    {
        bool seguido = Time.unscaledTime - ultimoToque <= pausaMaxima;
        toquesClaxon = seguido ? toquesClaxon + 1 : 1;
        ultimoToque = Time.unscaledTime;
        if (toquesClaxon < toquesSecretos)
        {
            return false;
        }
        toquesClaxon = 0;
        return true;
    }

    public void AbrirFicha()
    {
        Ventanas.Instancia.AbrirFicha(modeloActual);
    }

    private void Buscar()
    {
        controles.Soltar();
        modeloActual = -1;
        mensaje.text = mensajeBuscar;
        capaBusqueda.SetActive(true);
        capaModelo.SetActive(false);
        paginas.text = Datos.Descubiertos + " de " + Revista.TotalTargets + " páginas descubiertas";
        for (int i = 0; i < puntosPagina.Length; i++)
        {
            puntosPagina[i].color = Datos.Desbloqueado(i) ? puntoEncendido : puntoApagado;
        }
    }

    private void Mostrar(int modelo, ControladorModelo controlador)
    {
        Revista.Modelo datos = Revista.Modelos[modelo];
        modeloActual = modelo;
        toquesClaxon = 0;
        etiquetaModelo.text = datos.nombre + "  ·  " + datos.datoCorto;
        avisoProvisional.SetActive(Revista.ModeloProvisional(modelo));
        etiquetaAccion.text = datos.accion;
        iconoAccion.sprite = iconosAccion[modelo];
        capaBusqueda.SetActive(false);
        capaModelo.SetActive(true);
        controles.Conectar(controlador, modelo);
        Sonidos.Encontrado();

        if (Datos.Descubrir(modelo))
        {
            Interfaz.Avisar("+" + Revista.PuntosTarget + " pts  ·  " + datos.nombre + " descubierto");
            Datos.Desbloquear("primera");
        }
        if (Datos.Descubiertos >= Revista.TotalTargets)
        {
            Datos.Desbloquear("coleccionista");
        }
        if (modelo == Revista.ModeloSecreto && !Datos.Tiene("copa"))
        {
            Sonidos.Logro();
            Sonidos.Vibrar();
            Interfaz.Avisar("¡Easter egg! Encontraste la página secreta");
            Datos.Desbloquear("copa");
        }
    }

    private void EncenderCamara()
    {
        if (VuforiaApplication.Instance.IsInitialized)
        {
            VuforiaBehaviour.Instance.enabled = true;
            return;
        }
        VuforiaApplication.Instance.OnVuforiaInitialized += AlIniciarVuforia;
        VuforiaApplication.Instance.Initialize();
    }

    private void ApagarCamara()
    {
        if (VuforiaApplication.Instance.IsInitialized)
        {
            VuforiaBehaviour.Instance.enabled = false;
        }
    }

    private void AlIniciarVuforia(VuforiaInitError error)
    {
        VuforiaApplication.Instance.OnVuforiaInitialized -= AlIniciarVuforia;
        if (error != VuforiaInitError.NONE)
        {
            Debug.LogWarning("Vuforia no inició: " + error);
            mensaje.text = mensajeError;
        }
        else if (!enPantalla)
        {
            ApagarCamara();
        }
    }
}
