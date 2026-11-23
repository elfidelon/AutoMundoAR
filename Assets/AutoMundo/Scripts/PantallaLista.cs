using UnityEngine;
using UnityEngine.UI;

// Pantalla de lectura con desplazamiento (Créditos, Cómo usar). Siempre abre desde arriba.
public class PantallaLista : Pantalla
{
    [SerializeField] private ScrollRect desplazable;

    public override void AlEntrar()
    {
        desplazable.verticalNormalizedPosition = 1f;
    }
}
