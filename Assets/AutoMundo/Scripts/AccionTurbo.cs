using System.Collections;
using UnityEngine;

// "Seguir el aire": los gases de escape (naranja) mueven la turbina; por el mismo eje,
// el compresor mete aire fresco (azul) hacia el motor. Los dos circuitos no se mezclan.
// Las rutas son los vacíos RutaAire_n y RutaGases_n que se pusieron en Blender.
public class AccionTurbo : AccionPieza
{
    private const float duracion = 3.2f;
    private const float giroMaximo = 1800f;
    private const float vueltasPorSegundo = 0.7f;

    private Transform eje;
    private Quaternion inicio;
    private Transform[] aire;
    private Transform[] gases;
    private Vector3[] rutaAire;
    private Vector3[] rutaGases;

    protected override void Buscar()
    {
        eje = Parte("Gira");
        inicio = eje.localRotation;
        aire = Hijos(Parte("Aire"));
        gases = Hijos(Parte("Gases"));
        rutaAire = Puntos(Parte("RutaAire"));
        rutaGases = Puntos(Parte("RutaGases"));
    }

    protected override IEnumerator Animar()
    {
        Mostrar(true);
        float angulo = 0f;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            angulo += giroMaximo * Envolvente(t, duracion, 0.6f, 0.8f) * Time.deltaTime;
            eje.localRotation = inicio * Quaternion.AngleAxis(angulo, Vector3.forward);
            Mover(aire, rutaAire, t);
            Mover(gases, rutaGases, t);
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        eje.localRotation = inicio;
        Mostrar(false);
    }

    private void Mostrar(bool visible)
    {
        foreach (Transform particula in aire)
        {
            particula.gameObject.SetActive(visible);
        }
        foreach (Transform particula in gases)
        {
            particula.gameObject.SetActive(visible);
        }
    }

    private static void Mover(Transform[] particulas, Vector3[] ruta, float t)
    {
        for (int i = 0; i < particulas.Length; i++)
        {
            float avance = Mathf.Repeat(t * vueltasPorSegundo + (float)i / particulas.Length, 1f);
            particulas[i].localPosition = Punto(ruta, avance);
        }
    }

    // Punto de la ruta según la fracción recorrida de su largo total.
    private static Vector3 Punto(Vector3[] ruta, float avance)
    {
        float total = 0f;
        for (int i = 1; i < ruta.Length; i++)
        {
            total += Vector3.Distance(ruta[i - 1], ruta[i]);
        }
        float falta = avance * total;
        for (int i = 1; i < ruta.Length; i++)
        {
            float tramo = Vector3.Distance(ruta[i - 1], ruta[i]);
            if (falta <= tramo)
            {
                return Vector3.Lerp(ruta[i - 1], ruta[i], falta / tramo);
            }
            falta -= tramo;
        }
        return ruta[ruta.Length - 1];
    }

    // Las partículas y los puntos de la ruta comparten padre (la raíz de la pieza).
    private static Vector3[] Puntos(Transform ruta)
    {
        var puntos = new Vector3[ruta.childCount];
        for (int i = 0; i < puntos.Length; i++)
        {
            puntos[i] = ruta.localPosition + ruta.localRotation * Vector3.Scale(ruta.localScale, ruta.GetChild(i).localPosition);
        }
        return puntos;
    }

    private static Transform[] Hijos(Transform padre)
    {
        var hijos = new Transform[padre.childCount];
        for (int i = 0; i < hijos.Length; i++)
        {
            hijos[i] = padre.GetChild(i);
        }
        return hijos;
    }
}
