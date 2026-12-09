using UnityEngine;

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
