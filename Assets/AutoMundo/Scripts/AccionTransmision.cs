using System.Collections;
using UnityEngine;

// "Cambiar marcha": tren planetario como el de las cajas automáticas. La corona está fija;
// el portador gira y arrastra a los planetas, que ruedan dentro de la corona y mueven al sol.
// Con dientes 100 (corona), 40 (planeta) y 20 (sol): planeta -2.5 y sol +5 respecto al portador.
public class AccionTransmision : AccionPieza
{
    private const float relacionPlaneta = -100f / 40f;
    private const float relacionSol = 100f / 20f;
    private const float duracion = 3f;
    private const float giroPortador = 60f;

    private Transform portador;
    private Transform sol;
    private Transform[] planetas;
    private Quaternion inicioPortador;
    private Quaternion inicioSol;
    private Quaternion[] inicioPlanetas;

    protected override void Buscar()
    {
        portador = Parte("Portador");
        sol = Parte("Portador/Sol");
        planetas = new[] { Parte("Portador/Planeta1"), Parte("Portador/Planeta2"), Parte("Portador/Planeta3") };
        inicioPortador = portador.localRotation;
        inicioSol = sol.localRotation;
        inicioPlanetas = new Quaternion[planetas.Length];
        for (int i = 0; i < planetas.Length; i++)
        {
            inicioPlanetas[i] = planetas[i].localRotation;
        }
    }

    protected override IEnumerator Animar()
    {
        float angulo = 0f;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            angulo += giroPortador * Envolvente(t, duracion, 0.5f, 0.8f) * Time.deltaTime;
            Colocar(angulo);
            yield return null;
        }
    }

    protected override void Reiniciar()
    {
        Colocar(0f);
    }

    private void Colocar(float angulo)
    {
        portador.localRotation = inicioPortador * Quaternion.AngleAxis(angulo, Vector3.forward);
        sol.localRotation = inicioSol * Quaternion.AngleAxis(angulo * relacionSol, Vector3.forward);
        for (int i = 0; i < planetas.Length; i++)
        {
            planetas[i].localRotation = inicioPlanetas[i] * Quaternion.AngleAxis(angulo * relacionPlaneta, Vector3.forward);
        }
    }
}
