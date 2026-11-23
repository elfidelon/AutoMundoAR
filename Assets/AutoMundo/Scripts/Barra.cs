using UnityEngine;

// Barra de progreso: estira el relleno según el avance de 0 a 1.
public class Barra : MonoBehaviour
{
    [SerializeField] private RectTransform relleno;

    public void Fijar(float avance)
    {
        relleno.gameObject.SetActive(avance > 0f);
        relleno.anchorMax = new Vector2(Mathf.Clamp01(avance), 1f);
    }
}
