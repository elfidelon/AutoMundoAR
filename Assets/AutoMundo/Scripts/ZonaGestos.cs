using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Capa transparente detrás de los botones: un dedo gira el modelo y dos dedos hacen zoom.
// En el editor, la rueda del ratón hace zoom.
public class ZonaGestos : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
{
    private const float gradosPorPixel = 0.35f;
    private const float zoomPorRueda = 0.05f;

    [SerializeField] private ControlesModelo controles;

    private readonly Dictionary<int, Vector2> dedos = new Dictionary<int, Vector2>();
    private float distanciaInicial;
    private float zoomInicial;

    public void OnPointerDown(PointerEventData datos)
    {
        dedos[datos.pointerId] = datos.position;
        if (dedos.Count == 2 && controles.Modelo != null)
        {
            distanciaInicial = Mathf.Max(DistanciaEntreDedos(), 1f);
            zoomInicial = controles.Modelo.Zoom;
        }
    }

    public void OnPointerUp(PointerEventData datos)
    {
        dedos.Remove(datos.pointerId);
    }

    public void OnDrag(PointerEventData datos)
    {
        dedos[datos.pointerId] = datos.position;
        if (controles.Modelo == null)
        {
            return;
        }
        if (dedos.Count == 1)
        {
            controles.Modelo.GirarManual(-datos.delta.x * gradosPorPixel);
            controles.Registrar("girar");
        }
        else if (dedos.Count == 2)
        {
            controles.AjustarZoom(zoomInicial * DistanciaEntreDedos() / distanciaInicial);
        }
    }

    public void OnScroll(PointerEventData datos)
    {
        if (controles.Modelo != null)
        {
            controles.AjustarZoom(controles.Modelo.Zoom + datos.scrollDelta.y * zoomPorRueda);
        }
    }

    private void OnDisable()
    {
        dedos.Clear();
    }

    private float DistanciaEntreDedos()
    {
        var posiciones = new List<Vector2>(dedos.Values);
        return Vector2.Distance(posiciones[0], posiciones[1]);
    }
}
