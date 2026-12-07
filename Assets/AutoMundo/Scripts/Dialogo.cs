using System;
using TMPro;
using UnityEngine;

// Pregunta de sí o no antes de algo que no se puede deshacer (borrar todo, salir).
public class Dialogo : Ventana
{
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text texto;
    [SerializeField] private TMP_Text etiquetaAceptar;
    [SerializeField] private TMP_Text etiquetaCancelar;

    private Action alAceptar;

    public void Preguntar(string tituloPregunta, string explicacion, string aceptar, string cancelar, Action accion)
    {
        titulo.text = tituloPregunta;
        texto.text = explicacion;
        etiquetaAceptar.text = aceptar;
        etiquetaCancelar.text = cancelar;
        alAceptar = accion;
        Mostrar();
    }

    public void Aceptar()
    {
        Action accion = alAceptar;
        alAceptar = null;
        Ocultar();
        accion?.Invoke();
    }

    public void Cancelar()
    {
        alAceptar = null;
        Ocultar();
    }
}
