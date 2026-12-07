using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// "Desarmar": el V8 se abre en vista explotada para ver cada componente y luego se vuelve a armar.
// ImportarPiezas deja cada grupo (Multiple, CabezaIzq, PistonesDer, Carter, ...) como hijo de "Desarme",
// y un nodo "Centro" en el centro del bloque. Cada grupo se aleja del centro; el cárter y el cigüeñal bajan
// y el múltiple sube. Mientras se desarma, todo el motor sube para que nada atraviese la página.
public class AccionMotor : AccionPieza
{
    private const float abrir = 1.1f;
    private const float pausa = 3.2f;
    private const float cerrar = 1.0f;
    private const float subida = 0.2f;

    // Cuánto se aleja cada grupo, en fracción del largo del motor.
    private static readonly Dictionary<string, float> distancias = new Dictionary<string, float>
    {
        { "Multiple", 0.2f }, { "CabezaIzq", 0.18f }, { "CabezaDer", 0.18f },
        { "BujiasIzq", 0.3f }, { "BujiasDer", 0.3f }, { "EscapeIzq", 0.27f }, { "EscapeDer", 0.27f },
        { "PistonesIzq", 0.11f }, { "PistonesDer", 0.11f }, { "Ciguenal", 0.11f }, { "Carter", 0.2f },
        { "Polea", 0.18f }, { "Volante", 0.18f },
    };

    private readonly List<Transform> grupos = new List<Transform>();
    private readonly List<Vector3> inicios = new List<Vector3>();
    private readonly List<Vector3> destinos = new List<Vector3>();
    private Vector3 posicionMotor;
    private Vector3 alzado;

    protected override void Buscar()
    {
        Transform desarme = Parte("Desarme");
        Vector3 centro = desarme.Find("Centro").localPosition;
        float largo = desarme.GetComponent<LargoPieza>().largo;
        posicionMotor = transform.localPosition;
        alzado = Vector3.up * subida * largo * transform.localScale.y;
        foreach (Transform grupo in desarme)
        {
            if (!distancias.TryGetValue(grupo.name, out float fraccion))
            {
                continue;
            }
            Vector3 direccion = grupo.localPosition - centro;
            if (grupo.name == "Carter" || grupo.name == "Ciguenal")
            {
                direccion = Vector3.down;
            }
            else if (grupo.name == "Multiple")
            {
                direccion = Vector3.up;
            }
            grupos.Add(grupo);
            inicios.Add(grupo.localPosition);
            destinos.Add(grupo.localPosition + direccion.normalized * fraccion * largo);
        }
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < abrir; t += Time.deltaTime)
        {
            Colocar(Mathf.SmoothStep(0f, 1f, t / abrir));
            yield return null;
        }
        Colocar(1f);
        yield return new WaitForSeconds(pausa);
        for (float t = 0f; t < cerrar; t += Time.deltaTime)
        {
            Colocar(1f - Mathf.SmoothStep(0f, 1f, t / cerrar));
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        Colocar(0f);
    }

    private void Colocar(float avance)
    {
        transform.localPosition = posicionMotor + alzado * avance;
        for (int i = 0; i < grupos.Count; i++)
        {
            grupos[i].localPosition = Vector3.Lerp(inicios[i], destinos[i], avance);
        }
    }
}
