using TMPro;
using UnityEngine;

// Galería 3D: solo abre los modelos que ya se escanearon.
public class PantallaGaleria : Pantalla
{
    [SerializeField] private TMP_Text contador;
    [SerializeField] private Barra barra;
    [SerializeField] private TarjetaModelo[] tarjetas;
    [SerializeField] private PantallaVisor visor;

    public override void AlEntrar()
    {
        int descubiertos = Progreso.Descubiertos;
        contador.text = descubiertos + "/" + Revista.TotalTargets;
        barra.Fijar((float)descubiertos / Revista.TotalTargets);
        foreach (TarjetaModelo tarjeta in tarjetas)
        {
            tarjeta.Refrescar();
        }
    }

    public void Abrir(int modelo)
    {
        visor.Preparar(modelo);
        Navegador.Instancia.Ir(visor);
    }
}
