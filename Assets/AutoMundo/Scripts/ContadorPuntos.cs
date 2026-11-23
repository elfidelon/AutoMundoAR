using TMPro;
using UnityEngine;

// Pastilla de puntos que siempre va arriba a la derecha.
public class ContadorPuntos : MonoBehaviour
{
    private const float velocidad = 9f;

    [SerializeField] private TMP_Text etiqueta;

    private int mostrados = -1;
    private float pulso;

    private void OnEnable()
    {
        Progreso.AlCambiar += Actualizar;
        mostrados = -1;
        Actualizar();
    }

    private void OnDisable()
    {
        Progreso.AlCambiar -= Actualizar;
    }

    private void Actualizar()
    {
        int puntos = Progreso.Puntos;
        if (mostrados >= 0 && puntos > mostrados)
        {
            pulso = 1f;
        }
        mostrados = puntos;
        etiqueta.text = puntos + " pts";
    }

    private void Update()
    {
        pulso = Mathf.MoveTowards(pulso, 0f, velocidad * Time.unscaledDeltaTime * 0.5f);
        float escala = 1f + 0.18f * Mathf.Sin(pulso * Mathf.PI);
        transform.localScale = new Vector3(escala, escala, 1f);
    }
}
