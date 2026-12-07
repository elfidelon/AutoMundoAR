using UnityEngine;

// Botón del engrane: abre la Configuración desde cualquier pantalla de cualquier escena.
public class AbrirAjustes : MonoBehaviour
{
    public void Abrir()
    {
        if (Global.Ajustes != null)
        {
            Global.Ajustes.Abrir();
        }
    }
}
