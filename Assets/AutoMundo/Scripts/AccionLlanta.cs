using System.Collections;
using UnityEngine;

// "Girar llanta": la llanta (neumático, rin y disco) da tres vueltas; la pinza se queda quieta.
// El importador deja las partes que giran dentro de "Gira", con su eje en Z local.
public class AccionLlanta : AccionPieza
{
    private const float duracion = 2.4f;
    private const float vueltas = 3f;

    private Transform giro;
    private Quaternion inicio;

    protected override void Buscar()
    {
        giro = Parte("Gira");
        inicio = giro.localRotation;
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            float angulo = 360f * vueltas * Mathf.SmoothStep(0f, 1f, t / duracion);
            giro.localRotation = inicio * Quaternion.AngleAxis(angulo, Vector3.forward);
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        giro.localRotation = inicio;
    }
}
