using TMPro;
using UnityEngine;

// Visor del modelo: escenario 3D propio, sin cámara AR, con los mismos controles.
public class PantallaVisor : Pantalla
{
    [SerializeField] private GameObject escenario;
    [SerializeField] private ControladorModelo modelo;
    [SerializeField] private ControlesModelo controles;
    [SerializeField] private Ficha ficha;
    [SerializeField] private TMP_Text pagina;
    [SerializeField] private TMP_Text nombre;
    [SerializeField] private TMP_Text dato;
    [SerializeField] private GameObject avisoProvisional;

    private int indice;

    public void Preparar(int modeloElegido)
    {
        indice = modeloElegido;
    }

    public override void AlEntrar()
    {
        Revista.Modelo datos = Revista.Modelos[indice];
        pagina.text = datos.pagina.ToUpperInvariant() + " / " + (indice + 1).ToString("00");
        nombre.text = datos.nombre.ToUpperInvariant();
        dato.text = datos.datoCorto;
        avisoProvisional.SetActive(Revista.ModeloProvisional(indice));
        escenario.SetActive(true);
        controles.Conectar(modelo, indice);
    }

    public override void AlSalir()
    {
        controles.Soltar();
        ficha.gameObject.SetActive(false);
        escenario.SetActive(false);
    }

    public override bool AlRegresar()
    {
        if (ficha.Abierta)
        {
            ficha.Cerrar();
            return true;
        }
        return false;
    }

    public void AbrirFicha()
    {
        ficha.Abrir(indice);
    }
}
