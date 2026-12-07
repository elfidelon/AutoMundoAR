using UnityEngine;

// Efectos de la interfaz. Cualquier script los pide con Sonidos.Instancia.
// Su volumen es el de "Efectos de sonido" en la Configuración.
[RequireComponent(typeof(AudioSource))]
public class Sonidos : MonoBehaviour
{
    public static Sonidos Instancia { get; private set; }

    [SerializeField] private AudioClip clic;
    [SerializeField] private AudioClip deslizar;
    [SerializeField] private AudioClip encontrado;
    [SerializeField] private AudioClip logro;
    [SerializeField] private AudioClip error;
    [SerializeField] private AudioClip claxon;

    private AudioSource fuente;

    private void Awake()
    {
        Instancia = this;
        fuente = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        Usuario.AlCambiarAudio += Aplicar;
        Aplicar();
    }

    private void OnDisable()
    {
        Usuario.AlCambiarAudio -= Aplicar;
    }

    private void Aplicar()
    {
        fuente.volume = Usuario.VolumenEfectos;
    }

    public void Clic() => Reproducir(clic, 0.8f);
    public void Deslizar() => Reproducir(deslizar, 0.5f);
    public void Encontrado() => Reproducir(encontrado, 0.8f);
    public void Logro() => Reproducir(logro, 0.9f);
    public void Error() => Reproducir(error, 0.7f);
    public void Claxon() => Reproducir(claxon, 0.8f);

    // Vibración corta del teléfono para los easter eggs (en el editor no hace nada).
    public static void Vibrar()
    {
#if UNITY_IOS || UNITY_ANDROID
        Handheld.Vibrate();
#endif
    }

    private void Reproducir(AudioClip clip, float volumen)
    {
        if (clip != null)
        {
            fuente.PlayOneShot(clip, volumen);
        }
    }
}
