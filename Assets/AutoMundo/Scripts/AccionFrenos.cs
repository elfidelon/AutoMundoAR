using System.Collections;
using System.Linq;
using UnityEngine;

// "Ver el frenado": el disco gira, la pinza lo aprieta, el disco se pone al rojo y se detiene.
public class AccionFrenos : AccionPieza
{
    private const float giroMaximo = 900f;
    private const float arranque = 0.8f;
    private const float frenado = 1.4f;
    private const float enfriado = 1.4f;

    private static readonly Color caliente = new Color(1f, 0.42f, 0.16f);

    private Transform disco;
    private Quaternion inicio;
    private Renderer[] caras;
    private Color colorDisco;
    private MaterialPropertyBlock bloque;

    protected override void Buscar()
    {
        disco = Parte("Gira");
        inicio = disco.localRotation;
        caras = disco.GetComponentsInChildren<Renderer>(true)
            .Where(parte => parte.sharedMaterials.Any(m => m != null && m.name.Contains("Disco"))).ToArray();
        colorDisco = caras.Length > 0 ? caras[0].sharedMaterial.GetColor("_BaseColor") : Color.gray;
        bloque = new MaterialPropertyBlock();
    }

    protected override IEnumerator Animar()
    {
        float angulo = 0f;
        for (float t = 0f; t < arranque; t += Time.deltaTime)
        {
            angulo += giroMaximo * Mathf.SmoothStep(0f, 1f, t / arranque) * Time.deltaTime;
            Girar(angulo);
            yield return null;
        }
        for (float t = 0f; t < frenado; t += Time.deltaTime)
        {
            float avance = t / frenado;
            angulo += giroMaximo * (1f - avance) * Time.deltaTime;
            Girar(angulo);
            Calentar(avance);
            yield return null;
        }
        for (float t = 0f; t < enfriado; t += Time.deltaTime)
        {
            Calentar(1f - t / enfriado);
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        Girar(0f);
        foreach (Renderer cara in caras)
        {
            cara.SetPropertyBlock(null);
        }
    }

    private void Girar(float angulo)
    {
        disco.localRotation = inicio * Quaternion.AngleAxis(angulo, Vector3.forward);
    }

    private void Calentar(float cuanto)
    {
        bloque.SetColor("_BaseColor", Color.Lerp(colorDisco, caliente, cuanto));
        foreach (Renderer cara in caras)
        {
            cara.SetPropertyBlock(bloque);
        }
    }
}
