using System.Collections;
using UnityEngine;

// "Arrancar": las cuatro llantas aceleran, el auto se lanza un poco hacia adelante, se abre el DRS
// del alerón trasero y luego todo vuelve a su lugar. ImportarPiezas deja las llantas en Rueda1..Rueda4
// (eje de giro en Z local), la aleta en "DRS" y la dirección de la nariz en "Adelante".
public class AccionF1 : AccionPieza
{
    private const float duracion = 2.6f;
    private const float giroMaximo = 1800f;
    private const float aperturaDrs = 28f;
    private const float avance = 0.035f;

    private Transform[] ruedas;
    private Quaternion[] giros;
    private Transform drs;
    private Quaternion drsInicial;
    private Transform cuerpo;
    private Vector3 posicionInicial;
    private Vector3 adelante;

    protected override void Buscar()
    {
        ruedas = new Transform[4];
        giros = new Quaternion[4];
        for (int i = 0; i < 4; i++)
        {
            ruedas[i] = Parte("Pieza/Rueda" + (i + 1));
            giros[i] = ruedas[i].localRotation;
        }
        drs = Parte("Pieza/DRS");
        drsInicial = drs.localRotation;
        cuerpo = Parte("Pieza");
        posicionInicial = cuerpo.localPosition;
        adelante = Parte("Adelante").localPosition.normalized;
    }

    protected override IEnumerator Animar()
    {
        float angulo = 0f;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            float fuerza = Envolvente(t, duracion, 0.5f, 0.9f);
            angulo += giroMaximo * fuerza * Time.deltaTime;
            for (int i = 0; i < ruedas.Length; i++)
            {
                ruedas[i].localRotation = giros[i] * Quaternion.AngleAxis(angulo, Vector3.forward);
            }
            drs.localRotation = drsInicial * Quaternion.AngleAxis(aperturaDrs * fuerza, Vector3.forward);
            // Se lanza al arrancar y regresa suave a su lugar sobre la página.
            float empuje = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / duracion));
            cuerpo.localPosition = posicionInicial + adelante * avance * empuje;
            yield return null;
        }
        Reiniciar();
    }

    protected override void Reiniciar()
    {
        for (int i = 0; i < ruedas.Length; i++)
        {
            ruedas[i].localRotation = giros[i];
        }
        drs.localRotation = drsInicial;
        cuerpo.localPosition = posicionInicial;
    }
}
