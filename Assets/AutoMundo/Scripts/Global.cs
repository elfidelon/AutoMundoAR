using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Lo que vive en todas las escenas: música, efectos, avisos, Configuración, diálogos y el fundido
// entre escenas. Se crea solo al abrir la app desde Resources/Global.prefab y no se destruye.
public class Global : MonoBehaviour
{
    private const float duracionFundido = 0.22f;

    private static Global instancia;

    [SerializeField] private CanvasGroup fundido;
    [SerializeField] private PanelAjustes ajustes;
    [SerializeField] private Dialogo dialogo;

    private bool cambiando;

    public static PanelAjustes Ajustes => instancia != null ? instancia.ajustes : null;
    public static Dialogo Dialogo => instancia != null ? instancia.dialogo : null;

    // Configuración o diálogo abiertos: el botón atrás de Android los cierra primero.
    public static bool CerrarVentana()
    {
        if (Dialogo != null && Dialogo.Abierto)
        {
            Dialogo.Cancelar();
            return true;
        }
        if (Ajustes != null && Ajustes.Abierto)
        {
            Ajustes.Cerrar();
            return true;
        }
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Crear()
    {
        if (instancia != null)
        {
            return;
        }
        var prefab = Resources.Load<GameObject>("Global");
        if (prefab == null)
        {
            Debug.LogError("Falta Resources/Global.prefab: arma la app con Tools > AutoMundo AR.");
            return;
        }
        Instantiate(prefab).name = "Global";
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;
        AudioListener.volume = 1f;
        fundido.alpha = 0f;
        fundido.blocksRaycasts = false;
    }

    private void OnApplicationPause(bool pausa)
    {
        if (pausa)
        {
            PlayerPrefs.Save();
        }
    }

    public static void CambiarEscena(string escena)
    {
        if (instancia == null)
        {
            SceneManager.LoadScene(escena);
            return;
        }
        if (!instancia.cambiando)
        {
            instancia.StartCoroutine(instancia.Cambiar(escena));
        }
    }

    private IEnumerator Cambiar(string escena)
    {
        cambiando = true;
        fundido.blocksRaycasts = true;
        if (ajustes.Abierto)
        {
            ajustes.Cerrar();
        }
        yield return Fundir(0f, 1f);
        AsyncOperation carga = SceneManager.LoadSceneAsync(escena);
        while (!carga.isDone)
        {
            yield return null;
        }
        yield return null;
        yield return Fundir(1f, 0f);
        fundido.blocksRaycasts = false;
        cambiando = false;
    }

    private IEnumerator Fundir(float desde, float hasta)
    {
        for (float t = 0f; t < duracionFundido; t += Time.unscaledDeltaTime)
        {
            fundido.alpha = Mathf.Lerp(desde, hasta, t / duracionFundido);
            yield return null;
        }
        fundido.alpha = hasta;
    }
}
