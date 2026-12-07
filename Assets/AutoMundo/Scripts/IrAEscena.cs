using UnityEngine;

// Botón que lleva a otra escena (y, si se indica, a una pantalla de esa escena).
public class IrAEscena : MonoBehaviour
{
    [SerializeField] private string escena;
    [SerializeField] private string pantalla;

    public void Ir()
    {
        Escenas.Cargar(escena, string.IsNullOrEmpty(pantalla) ? null : pantalla);
    }
}
