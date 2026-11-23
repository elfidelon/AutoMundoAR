using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Respuesta táctil de todos los botones: se encoge al presionar y suena el clic.
[RequireComponent(typeof(Button))]
public class BotonVivo : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private const float escalaPresionado = 0.96f;
    private const float velocidad = 18f;

    private float escalaObjetivo = 1f;

    public void OnPointerDown(PointerEventData datos)
    {
        if (GetComponent<Button>().interactable)
        {
            escalaObjetivo = escalaPresionado;
            Sonidos.Instancia.Clic();
        }
    }

    public void OnPointerUp(PointerEventData datos) => escalaObjetivo = 1f;
    public void OnPointerExit(PointerEventData datos) => escalaObjetivo = 1f;

    private void OnDisable()
    {
        escalaObjetivo = 1f;
        transform.localScale = Vector3.one;
    }

    private void Update()
    {
        float escala = Mathf.Lerp(transform.localScale.x, escalaObjetivo, velocidad * Time.unscaledDeltaTime);
        transform.localScale = new Vector3(escala, escala, 1f);
    }
}
