using UnityEngine;
using UnityEngine.UI;

public class Sonidos : MonoBehaviour
{
    private static Sonidos instancia;

    [SerializeField] private AudioSource efectos;
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioClip clic;
    [SerializeField] private AudioClip deslizar;
    [SerializeField] private AudioClip encontrado;
    [SerializeField] private AudioClip logro;
    [SerializeField] private AudioClip error;
    [SerializeField] private AudioClip claxon;

    private void Awake()
    {
        instancia = this;
    }

    private void OnEnable()
    {
        Datos.AlCambiar += Aplicar;
    }

    private void OnDisable()
    {
        Datos.AlCambiar -= Aplicar;
    }

    private void Start()
    {
        foreach (Button boton in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            boton.onClick.AddListener(Clic);
        }
        Aplicar();
    }

    private void Aplicar()
    {
        efectos.volume = Datos.VolumenEfectos;
        musica.volume = Datos.VolumenMusica;
        if (Datos.MusicaActiva && !musica.isPlaying)
        {
            musica.Play();
        }
        else if (!Datos.MusicaActiva && musica.isPlaying)
        {
            musica.Pause();
        }
    }

    public static void Clic() => instancia.Reproducir(instancia.clic, 0.8f);
    public static void Deslizar() => instancia.Reproducir(instancia.deslizar, 0.5f);
    public static void Encontrado() => instancia.Reproducir(instancia.encontrado, 0.8f);
    public static void Logro() => instancia.Reproducir(instancia.logro, 0.9f);
    public static void Error() => instancia.Reproducir(instancia.error, 0.7f);
    public static void Claxon() => instancia.Reproducir(instancia.claxon, 0.8f);

    public static void Vibrar()
    {
#if UNITY_IOS || UNITY_ANDROID
        Handheld.Vibrate();
#endif
    }

    private void Reproducir(AudioClip clip, float volumen)
    {
        efectos.PlayOneShot(clip, volumen);
    }
}
