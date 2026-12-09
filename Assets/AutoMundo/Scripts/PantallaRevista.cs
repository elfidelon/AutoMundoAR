using TMPro;
using UnityEngine;

public class PantallaRevista : Pantalla
{
    [SerializeField] private TMP_Text contador;
    [SerializeField] private Barra barra;
    [SerializeField] private TMP_Text examen;

    public override void AlEntrar()
    {
        int descubiertos = Progreso.Descubiertos;
        contador.text = descubiertos + "/" + Revista.TotalTargets;
        barra.Fijar((float)descubiertos / Revista.TotalTargets);
        examen.text = Progreso.ResumenExamen();
    }
}
