using System.Collections;
using UnityEngine;

// "Comprimir resorte": la parte de arriba baja, el resorte se comprime y el amortiguador frena el rebote.
// "Resorte" tiene su pivote en la base del resorte y su Z local apunta hacia arriba por el eje.
public class AccionSuspension : AccionPieza
{
    private const float hundimiento = 0.22f;
    private const float bajada = 0.35f;
    private const float rebote = 2.2f;
    private const float frecuencia = 1.4f;
    private const float amortiguacion = 3.2f;

    private Transform arriba;
    private Transform resorte;
    private Vector3 posicionArriba;
    private Vector3 escalaResorte;
    private Vector3 haciaAbajo;
    private float largoResorte;

    protected override void Buscar()
    {
        arriba = Parte("Arriba");
        resorte = Parte("Resorte");
        posicionArriba = arriba.localPosition;
        escalaResorte = resorte.localScale;
        haciaAbajo = arriba.parent.InverseTransformDirection(-resorte.forward).normalized;
        largoResorte = resorte.GetComponent<LargoPieza>().largo;
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < bajada; t += Time.deltaTime)
        {
            Hundir(hundimiento * Mathf.SmoothStep(0f, 1f, t / bajada));
            yield return null;
        }
        for (float t = 0f; t < rebote; t += Time.deltaTime)
        {
            Hundir(hundimiento * Mathf.Exp(-amortiguacion * t) * Mathf.Cos(2f * Mathf.PI * frecuencia * t));
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        Hundir(0f);
    }

    // fraccion: parte del largo del resorte que se comprime (0 = suelto).
    private void Hundir(float fraccion)
    {
        arriba.localPosition = posicionArriba + haciaAbajo * (largoResorte * fraccion);
        resorte.localScale = new Vector3(escalaResorte.x, escalaResorte.y, escalaResorte.z * (1f - fraccion));
    }
}
