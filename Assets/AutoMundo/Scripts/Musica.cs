using UnityEngine;

// Música de fondo en lazo. Sigue sonando al cambiar de escena (vive en Global).
// El volumen y el encendido salen de la Configuración (Usuario).
[RequireComponent(typeof(AudioSource))]
public class Musica : MonoBehaviour
{
    private AudioSource fuente;

    private void Awake()
    {
        fuente = GetComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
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
        fuente.volume = Usuario.VolumenMusica;
        if (Usuario.MusicaActiva && !fuente.isPlaying)
        {
            fuente.Play();
        }
        else if (!Usuario.MusicaActiva && fuente.isPlaying)
        {
            fuente.Pause();
        }
    }
}
