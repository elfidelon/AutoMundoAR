using UnityEngine;

public class IrAEscena : MonoBehaviour
{
    [SerializeField] private string escena;
    [SerializeField] private string pantalla;

    public void Ir()
    {
        Escenas.Cargar(escena, string.IsNullOrEmpty(pantalla) ? null : pantalla);
    }
}
