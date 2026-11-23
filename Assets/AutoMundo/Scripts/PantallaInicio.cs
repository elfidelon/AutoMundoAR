using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Logo con barra de carga. Avanza sola a los 2 segundos o con un toque, a la bienvenida.
public class PantallaInicio : Pantalla, IPointerClickHandler
{
    private const float duracion = 2f;

    [SerializeField] private Barra carga;
    [SerializeField] private Pantalla siguiente;

    public override void AlEntrar()
    {
        StartCoroutine(Cargar());
    }

    public void OnPointerClick(PointerEventData datos)
    {
        Avanzar();
    }

    private IEnumerator Cargar()
    {
        for (float t = 0f; t < duracion; t += Time.unscaledDeltaTime)
        {
            carga.Fijar(t / duracion);
            yield return null;
        }
        Avanzar();
    }

    private void Avanzar()
    {
        StopAllCoroutines();
        Navegador.Instancia.Reemplazar(siguiente);
    }
}
