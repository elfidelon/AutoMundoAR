using TMPro;
using UnityEngine;

// Portada de la revista en la app (escena Revista): escanear, galería 3D, examen, cómo usar y logros.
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
