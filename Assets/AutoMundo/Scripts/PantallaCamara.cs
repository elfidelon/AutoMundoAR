using TMPro;
using UnityEngine;
using Vuforia;
using Image = UnityEngine.UI.Image;

// Cámara AR. Busca páginas de la revista y, al encontrar una, muestra el modelo con sus controles.
// Aquí viven dos de los tres easter eggs: el claxon secreto del clásico y la copa de la contraportada
// (un undécimo marcador sin sello AR). El tercero, la pintura de oro, se gana en PantallaResultado.
public class PantallaCamara : Pantalla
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
    [SerializeField] private Ficha ficha;
    [SerializeField] private ControladorModelo modeloTarget;
    [SerializeField] private ControladorModelo modeloSimulado;
    [SerializeField] private Transform[] targets;

    private int modeloActual = -1;
    private int siguienteSimulado;
    private int toquesClaxon;
    private float ultimoToque;
    private bool enPantalla;

    public override void AlEntrar()
    {
        enPantalla = true;
        modeloSimulado.gameObject.SetActive(false);
        Buscar();
        EncenderCamara();
    }

    public override void AlSalir()
    {
        enPantalla = false;
        controles.Soltar();
        modeloActual = -1;
        modeloSimulado.gameObject.SetActive(false);
        ficha.gameObject.SetActive(false);
        ApagarCamara();
    }

    public override bool AlRegresar()
    {
        if (ficha.Abierta)
        {
            ficha.Cerrar();
            return true;
        }
        return false;
    }

    // Eventos del Image Target (DefaultObserverEventHandler).
    public void TargetEncontrado(int modelo)
    {
        if (enPantalla)
        {
            modeloSimulado.gameObject.SetActive(false);
            LlevarModelo(modelo);
            Mostrar(modelo, modeloTarget);
        }
    }

    // Hay un solo modelo AR: se pasa a la página que la cámara acaba de ver. Al cambiar de página,
    // Vuforia ya apagó sus piezas en la anterior, así que se vuelven a prender.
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

    // Botón de demostración: hace como si la cámara viera la siguiente página.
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
            Sonidos.Instancia.Claxon();
            if (ClaxonSecreto())
            {
                // Easter egg encontrado: el clásico despega, suena el logro, vibra y se avisa.
                controles.Modelo.Despegar();
                Sonidos.Instancia.Logro();
                Sonidos.Vibrar();
                AvisoPuntos.Instancia.Mostrar("¡Easter egg! Encontraste el claxon secreto");
                Logros.Desbloquear(Logros.Claxon);
                return;
            }
        }
        else if (modeloActual == Revista.ModeloSecreto)
        {
            Sonidos.Instancia.Logro();
        }
        controles.Modelo.Accion();
        if (modeloActual == indiceMotor)
        {
            Logros.Desbloquear(Logros.Mecanico);
        }
    }

    // Easter egg: 5 toques seguidos al claxon del clásico, sin pasar más de 2 s entre uno y otro.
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
        ficha.Abrir(modeloActual);
    }

    private void Buscar()
    {
        controles.Soltar();
        modeloActual = -1;
        mensaje.text = mensajeBuscar;
        capaBusqueda.SetActive(true);
        capaModelo.SetActive(false);
        paginas.text = Progreso.Descubiertos + " de " + Revista.TotalTargets + " páginas descubiertas";
        for (int i = 0; i < puntosPagina.Length; i++)
        {
            puntosPagina[i].color = Progreso.Desbloqueado(i) ? puntoEncendido : puntoApagado;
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
        Sonidos.Instancia.Encontrado();

        if (Progreso.Descubrir(modelo))
        {
            AvisoPuntos.Instancia.Mostrar("+" + Revista.PuntosTarget + " pts  ·  " + datos.nombre + " descubierto");
            Logros.Desbloquear(Logros.Primera);
        }
        if (Progreso.Coleccionista)
        {
            Logros.Desbloquear(Logros.Coleccionista);
        }
        if (modelo == Revista.ModeloSecreto && !Logros.Tiene(Logros.Copa))
        {
            // Easter egg: la contraportada también era un marcador.
            Sonidos.Instancia.Logro();
            Sonidos.Vibrar();
            AvisoPuntos.Instancia.Mostrar("¡Easter egg! Encontraste la página secreta");
            Logros.Desbloquear(Logros.Copa);
        }
    }

#if UNITY_EDITOR
    // Solo en el editor: la demostración grabada (Demo/Demostracion.cs) nunca enciende Vuforia ni la webcam.
    public static bool SinCamaraEnEditor;
#endif

    private void EncenderCamara()
    {
#if UNITY_EDITOR
        if (SinCamaraEnEditor)
        {
            return;
        }
#endif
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
