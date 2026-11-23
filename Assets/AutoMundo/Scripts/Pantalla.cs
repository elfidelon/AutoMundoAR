using UnityEngine;

// Base de cada pantalla. El Navegador la muestra y le avisa cuándo entra y sale.
[RequireComponent(typeof(CanvasGroup))]
public class Pantalla : MonoBehaviour
{
    public virtual void AlEntrar()
    {
    }

    public virtual void AlSalir()
    {
    }

    // Devuelve true si la pantalla resolvió el regreso (por ejemplo, cerrar una hoja abierta).
    public virtual bool AlRegresar()
    {
        return false;
    }
}
