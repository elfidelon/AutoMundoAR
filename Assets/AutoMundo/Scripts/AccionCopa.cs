using System.Collections;
using UnityEngine;

// "Levantar la copa" (modelo secreto de la contraportada): la copa se separa del pedestal,
// da dos vueltas en el aire y vuelve a bajar. ImportarPiezas deja la copa en el nodo "Copa"
// (pivote en su pie) y en "Arriba" la altura a la que sube.
public class AccionCopa : AccionPieza
{
    private const float duracion = 2.8f;
    private const float vueltas = 720f;

    private Transform copa;
    private Vector3 posicionInicial;
    private Quaternion giroInicial;
    private Vector3 subida;

    protected override void Buscar()
    {
        copa = Parte("Copa");
        posicionInicial = copa.localPosition;
        giroInicial = copa.localRotation;
        subida = Parte("Arriba").localPosition;
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            float altura = Envolvente(t, duracion, 0.6f, 0.7f);
            float giro = Mathf.SmoothStep(0f, 1f, t / duracion) * vueltas;
            copa.localPosition = posicionInicial + subida * altura;
            copa.localRotation = Quaternion.AngleAxis(giro, Vector3.up) * giroInicial;
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        copa.localPosition = posicionInicial;
        copa.localRotation = giroInicial;
    }
}
