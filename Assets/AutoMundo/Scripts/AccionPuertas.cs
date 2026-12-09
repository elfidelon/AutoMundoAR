using System.Collections;
using UnityEngine;

// "Abrir puertas" del deportivo: las dos puertas giran sobre su borde delantero, como en un auto real,
// se quedan abiertas un momento y se vuelven a cerrar. Las puertas se separaron de la carrocería en
// Blender; ImportarPiezas deja cada una en su nodo (Pieza/PuertaIzq y Pieza/PuertaDer) con la bisagra
// en el origen y el giro en Z local (eje vertical), y la dirección de la nariz en "Adelante".
public class AccionPuertas : AccionPieza
{
    private const float duracion = 3.2f;
    private const float apertura = 62f;

    // Qué tan abiertas están (0 cerradas, 1 abiertas); la demo lo usa para comprobar la acción.
    public float Abierto { get; private set; }

    private Transform[] puertas;
    private Quaternion[] giros;
    private float[] sentidos;

    protected override void Buscar()
    {
        puertas = new[] { Parte("Pieza/PuertaIzq"), Parte("Pieza/PuertaDer") };
        giros = new Quaternion[puertas.Length];
        sentidos = new float[puertas.Length];
        Vector3 adelante = Parte("Adelante").localPosition.normalized;
        Vector3 lado = Vector3.Cross(Vector3.up, adelante);
        for (int i = 0; i < puertas.Length; i++)
        {
            giros[i] = puertas[i].localRotation;
            sentidos[i] = SentidoHaciaAfuera(puertas[i], giros[i], lado);
        }
    }

    // Cada puerta abre hacia su lado: se prueba un giro pequeño y se elige el sentido que la aleja del auto.
    private float SentidoHaciaAfuera(Transform puerta, Quaternion giro, Vector3 lado)
    {
        Vector3 antes = CentroDePuerta(puerta);
        float costado = Mathf.Sign(Vector3.Dot(antes, lado));
        puerta.localRotation = giro * Quaternion.AngleAxis(10f, Vector3.forward);
        Vector3 despues = CentroDePuerta(puerta);
        puerta.localRotation = giro;
        return Vector3.Dot(despues - antes, lado * costado) > 0f ? 1f : -1f;
    }

    // Centro de la puerta en coordenadas de la raíz del modelo.
    private Vector3 CentroDePuerta(Transform puerta)
    {
        Renderer malla = puerta.GetComponentInChildren<Renderer>(true);
        Vector3 centro = malla.transform.TransformPoint(malla.localBounds.center);
        return transform.InverseTransformPoint(centro);
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            Colocar(Envolvente(t, duracion, 0.7f, 0.7f));
            yield return null;
        }
        Reiniciar();
    }

    // 0 = cerradas, 1 = abiertas por completo.
    private void Colocar(float abierto)
    {
        Abierto = abierto;
        for (int i = 0; i < puertas.Length; i++)
        {
            puertas[i].localRotation = giros[i] * Quaternion.AngleAxis(apertura * abierto * sentidos[i], Vector3.forward);
        }
    }

    protected override void Reiniciar()
    {
        Colocar(0f);
    }
}
