using UnityEngine;

public class Barra : MonoBehaviour
{
    [SerializeField] private RectTransform relleno;

    public void Fijar(float avance)
    {
        relleno.gameObject.SetActive(avance > 0f);
        relleno.anchorMax = new Vector2(Mathf.Clamp01(avance), 1f);
    }
}
