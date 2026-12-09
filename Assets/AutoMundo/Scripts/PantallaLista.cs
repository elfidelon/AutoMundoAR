using UnityEngine;
using UnityEngine.UI;

public class PantallaLista : Pantalla
{
    [SerializeField] private ScrollRect desplazable;

    public override void AlEntrar()
    {
        desplazable.verticalNormalizedPosition = 1f;
    }
}
