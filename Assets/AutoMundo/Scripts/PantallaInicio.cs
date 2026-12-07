using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Logo con barra de carga. Avanza sola a los 2 segundos (o con un toque):
// la primera vez pide el nombre; si ya hay nombre, va directo al menú principal.
public class PantallaInicio : Pantalla, IPointerClickHandler
{
    private const float duracion = 2f;

    [SerializeField] private Barra carga;
    [SerializeField] private Pantalla bienvenida;
    [SerializeField] private Pantalla menu;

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
        PantallaBienvenida.DespuesALaRevista = false;
        Navegador.Instancia.Reemplazar(Usuario.TieneNombre ? menu : bienvenida);
    }
}
