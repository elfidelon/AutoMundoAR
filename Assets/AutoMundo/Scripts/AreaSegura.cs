using UnityEngine;

// Ajusta este RectTransform a la zona libre de la pantalla (recorte de cámara y barra de gestos).
[RequireComponent(typeof(RectTransform))]
public class AreaSegura : MonoBehaviour
{
    private Rect ultimaArea;
    private Vector2Int ultimaPantalla;

    private void OnEnable()
    {
        Aplicar();
    }

    private void Update()
    {
        if (Screen.safeArea != ultimaArea || Screen.width != ultimaPantalla.x || Screen.height != ultimaPantalla.y)
        {
            Aplicar();
        }
    }

    private void Aplicar()
    {
        ultimaArea = Screen.safeArea;
        ultimaPantalla = new Vector2Int(Screen.width, Screen.height);

        var rect = (RectTransform)transform;
        rect.anchorMin = new Vector2(ultimaArea.xMin / Screen.width, ultimaArea.yMin / Screen.height);
        rect.anchorMax = new Vector2(ultimaArea.xMax / Screen.width, ultimaArea.yMax / Screen.height);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
