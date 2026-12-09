using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class Pantalla : MonoBehaviour
{
    public virtual void AlEntrar()
    {
    }

    public virtual void AlSalir()
    {
    }

    public virtual bool AlRegresar()
    {
        return false;
    }
}
