using TMPro;
using UnityEngine;

// Menú principal: los cuatro destinos se conectan en el OnClick de cada botón.
public class PantallaMenu : Pantalla
{
    [SerializeField] private TMP_Text contador;
    [SerializeField] private Barra barra;

    public override void AlEntrar()
    {
        int descubiertos = Progreso.Descubiertos;
        contador.text = descubiertos + "/" + Revista.TotalTargets;
        barra.Fijar((float)descubiertos / Revista.TotalTargets);
    }
}
