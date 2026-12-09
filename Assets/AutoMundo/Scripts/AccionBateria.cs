using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// "Ver batería" del eléctrico: la carrocería se levanta y deja ver lo que lleva en el piso, el paquete
// de baterías con un motor en cada eje (modelado en Blender). Mientras está arriba, los módulos y los
// cables se iluminan como si pasara la corriente; después la carrocería baja y la batería se oculta.
// ImportarPiezas deja la carrocería en "Carroceria", la batería en "Bateria" (apagada) y en "Arriba"
// cuánto sube la carrocería, en coordenadas de la raíz.
public class AccionBateria : AccionPieza
{
    private const float duracion = 4.4f;
    private const float latidos = 7f;

    private static readonly Color brilloModulo = new Color32(0x7F, 0xDF, 0xFF, 0xFF);
    private static readonly Color brilloCable = new Color32(0xFF, 0xD2, 0x5A, 0xFF);

    // La batería está a la vista mientras la carrocería está levantada; la demo lo usa para comprobar la acción.
    public bool BateriaVisible => bateria != null && bateria.activeSelf;

    private Transform carroceria;
    private Vector3 posicionInicial;
    private Vector3 subida;
    private GameObject bateria;
    private readonly List<(Renderer malla, int indice, Color color, Color brillo)> luces =
        new List<(Renderer, int, Color, Color)>();
    private MaterialPropertyBlock bloque;

    protected override void Buscar()
    {
        carroceria = Parte("Carroceria");
        posicionInicial = carroceria.localPosition;
        subida = Parte("Arriba").localPosition;
        bateria = Parte("Bateria").gameObject;
        bloque = new MaterialPropertyBlock();
        foreach (Renderer malla in bateria.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materiales = malla.sharedMaterials;
            for (int i = 0; i < materiales.Length; i++)
            {
                string nombre = materiales[i] != null ? materiales[i].name : "";
                if (nombre.StartsWith("bateria_Modulo"))
                {
                    luces.Add((malla, i, materiales[i].GetColor("_BaseColor"), brilloModulo));
                }
                else if (nombre.StartsWith("bateria_Cable"))
                {
                    luces.Add((malla, i, materiales[i].GetColor("_BaseColor"), brilloCable));
                }
            }
        }
    }

    protected override IEnumerator Animar()
    {
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            float alto = Envolvente(t, duracion, 0.8f, 0.8f);
            float corriente = alto * (0.55f + 0.45f * Mathf.Sin(t * latidos));
            Colocar(alto, corriente);
            yield return null;
        }
        Reiniciar();
    }

    // alto: 0 = carrocería abajo, 1 = arriba. corriente: cuánto brillan módulos y cables.
    private void Colocar(float alto, float corriente)
    {
        bateria.SetActive(alto > 0.001f);
        carroceria.localPosition = posicionInicial + subida * alto;
        foreach (var luz in luces)
        {
            bloque.Clear();
            bloque.SetColor("_BaseColor", Color.Lerp(luz.color, luz.brillo, corriente));
            luz.malla.SetPropertyBlock(bloque, luz.indice);
        }
    }

    protected override void Reiniciar()
    {
        Colocar(0f, 0f);
    }
}
