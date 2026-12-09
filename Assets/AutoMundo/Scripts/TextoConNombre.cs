using TMPro;
using UnityEngine;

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
