using System.Collections;
using UnityEngine;

// Acción propia de una pieza mecánica (botón grande de la Cámara AR).
// Los prefabs los arma ConstructorAutoMundo.Piezas; cada acción busca sus partes por nombre.
public abstract class AccionPieza : MonoBehaviour
{
    private Coroutine animacion;
    private bool lista;

    public void Reproducir()
    {
        Preparar();
        if (animacion != null)
        {
            StopCoroutine(animacion);
        }
        animacion = StartCoroutine(Animar());
    }

    public void Detener()
    {
        Preparar();
        if (animacion != null)
        {
            StopCoroutine(animacion);
            animacion = null;
        }
        Reiniciar();
    }

    protected abstract void Buscar();
    protected abstract IEnumerator Animar();
    protected abstract void Reiniciar();

    protected Transform Parte(string ruta)
    {
        Transform parte = transform.Find(ruta);
        if (parte == null)
        {
            Debug.LogWarning("Falta la parte " + ruta + " en " + name, this);
        }
        return parte;
    }

    // Arranca suave, sostiene y frena suave: 0 → 1 → 0 durante la animación.
    protected static float Envolvente(float t, float duracion, float subida, float bajada)
    {
        float arranque = Mathf.SmoothStep(0f, 1f, t / subida);
        float frenado = Mathf.SmoothStep(0f, 1f, (duracion - t) / bajada);
        return Mathf.Min(arranque, frenado);
    }

    private void Preparar()
    {
        if (!lista)
        {
            Buscar();
            lista = true;
        }
    }
}
