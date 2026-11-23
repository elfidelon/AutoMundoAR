using TMPro;
using UnityEngine;

// Texto que lleva el nombre del lector. En la plantilla, {nombre} o {NOMBRE} se cambian por el nombre guardado.
[RequireComponent(typeof(TMP_Text))]
public class TextoConNombre : MonoBehaviour
{
    [SerializeField] private string plantilla;

    private void OnEnable()
    {
        Usuario.AlCambiar += Actualizar;
        Actualizar();
    }

    private void OnDisable()
    {
        Usuario.AlCambiar -= Actualizar;
    }

    private void Actualizar()
    {
        GetComponent<TMP_Text>().text = Usuario.Rellenar(plantilla);
    }
}
