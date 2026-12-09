using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Importa los modelos hechos o preparados en Blender: el deportivo con puertas que abren (pág. 4), el F1 (pág. 6),
// el eléctrico con su batería (pág. 7), el motor V8 (pág. 8), las piezas de las páginas 9 a 13 (llanta, freno,
// suspensión, caja planetaria y turbo) y la copa secreta de la contraportada.
// Las piezas vienen de BlenderKit (gratis); el turbo, el F1, el V8 y la copa se modelaron en Blender; los convierte
// Docs/../work/blendkit/convertir_piezas.py (y autos_con_partes_blender.py para los dos autos) a FBX + materials.json
// en Modelo/Piezas/<pieza>/.
// Cada objeto trae en su nombre su papel en la animación (Gira_, Arriba_, Resorte_, Portador_, ...):
// aquí se agrupan en nodos que las acciones de la app mueven (AccionLlanta, AccionFrenos, ...).
public static class ImportarPiezas
{
    private const string fuente = "Assets/AutoMundo/Modelo/Piezas/";
    private const string prefabs = "Assets/AutoMundo/Resources/Modelos/";
    private const float largo = 0.16f;

    private static readonly string[] piezas =
    {
        "deportivo", "f1", "electrico", "v8", "llantas", "frenos", "suspension", "transmision", "turbo", "copa",
    };

    // Cómo se orienta cada pieza frente al celular (la cámara mira hacia +Z): la dirección que va
    // del centro de la primera parte al centro de la segunda se gira en Y hasta quedar como la tercera.
    private static readonly Dictionary<string, (string desde, string hacia, Vector3 deseado)> orientaciones =
        new Dictionary<string, (string, string, Vector3)>
        {
            // El tapón del rin mira hacia el celular, un poco de lado.
            { "llantas", ("Gira_Neumatico", "Gira_Tuerca", Quaternion.Euler(0f, 35f, 0f) * Vector3.back) },
            // La pinza queda atrás para que se vea el disco.
            { "frenos", ("Gira_Disco", "Fijo_Plane_008", Quaternion.Euler(0f, 30f, 0f) * Vector3.forward) },
            // La boca del compresor mira de lado y un poco hacia el celular.
            { "turbo", ("Fijo_Cuerpo", "Fijo_BocaCompresor", Quaternion.Euler(0f, -55f, 0f) * Vector3.back) },
            // La nariz del F1 apunta hacia el celular, de tres cuartos.
            { "f1", ("Fijo_Cola", "Fijo_Nariz", Quaternion.Euler(0f, -50f, 0f) * Vector3.back) },
            // Los dos autos igual que el F1: de tres cuartos, con el frente hacia el celular (de las ruedas traseras a las delanteras).
            { "deportivo", ("Gira_Rueda3", "Gira_Rueda1", Quaternion.Euler(0f, -50f, 0f) * Vector3.back) },
            { "electrico", ("Fijo_RuedaTraIzq", "Fijo_RuedaDelIzq", Quaternion.Euler(0f, -50f, 0f) * Vector3.back) },
            // El frente del V8 (polea) mira al celular para que se vea la V.
            { "v8", ("Volante", "Polea", Quaternion.Euler(0f, 35f, 0f) * Vector3.back) },
            // La placa «AUTOMUNDO» de la copa secreta mira al celular.
            { "copa", ("Fijo_Base", "Fijo_Placa", Vector3.back) },
        };

    // Colores que el modelo original arma con nodos y que no pasan bien a URP.
    private static readonly Dictionary<string, Color> colores = new Dictionary<string, Color>
    {
        { "frenos_metal", new Color(0.13f, 0.13f, 0.14f) },
    };

    // El hule es mate: sin esto el neumático refleja el cielo y se ve gris claro.
    private static readonly Dictionary<string, float> lisuras = new Dictionary<string, float>
    {
        { "llantas_Pneus_ecriture_001", 0.12f },
    };

    [MenuItem("Tools/AutoMundo AR/3. Importar piezas de Blender")]
    public static void Importar()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach (string pieza in piezas)
        {
            ImportarPieza(pieza);
        }
        AssetDatabase.SaveAssets();
    }

    // Unity -batchmode -projectPath . -executeMethod ImportarPiezas.ImportarYConstruir
    public static void ImportarYConstruir()
    {
        int codigo = 0;
        try
        {
            Importar();
            ConstructorAutoMundo.Preparar();
            ConstructorAutoMundo.Construir();
            Vistas(Path.GetFullPath("Logs/VistasPiezas"));
            // Las fotos se toman en una escena vacía; Unity recordaría esa al abrir el proyecto.
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ConstructorAutoMundo.RutaMenu);
        }
        catch (System.Exception error)
        {
            Debug.LogException(error);
            codigo = 1;
        }
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(codigo);
        }
    }

    private static void ImportarPieza(string pieza)
    {
        string carpeta = fuente + pieza + "/";
        string ruta = carpeta + pieza + ".fbx";
        var importador = (ModelImporter)AssetImporter.GetAtPath(ruta);
        importador.globalScale = 1f;
        importador.importAnimation = false;
        importador.importCameras = false;
        importador.importLights = false;
        importador.isReadable = false;
        importador.importTangents = ModelImporterTangents.CalculateMikk;
        importador.SaveAndReimport();

        Dictionary<string, Material> materiales = CrearMateriales(carpeta);
        var raiz = new GameObject(pieza);
        var nodo = new GameObject("Pieza").transform;
        nodo.SetParent(raiz.transform, false);
        var geometria = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ruta), nodo);
        geometria.name = "Geometria";
        // Sin logotipos de marcas.
        foreach (Renderer logo in raiz.GetComponentsInChildren<Renderer>(true).Where(r => r.name.ToLowerInvariant().Contains("logo")))
        {
            Object.DestroyImmediate(logo.gameObject);
        }
        Renderer[] partes = raiz.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer parte in partes)
        {
            parte.sharedMaterials = parte.sharedMaterials.Select(m => MaterialDe(materiales, m, pieza)).ToArray();
            parte.shadowCastingMode = ShadowCastingMode.On;
        }

        if (orientaciones.TryGetValue(pieza, out var orientacion))
        {
            Vector3 actual = Centro(partes, orientacion.hacia) - Centro(partes, orientacion.desde);
            actual.y = 0f;
            nodo.rotation = Quaternion.FromToRotation(actual.normalized, orientacion.deseado.normalized) * nodo.rotation;
        }

        // 16 cm en su lado más largo, centrada y apoyada en la página.
        Bounds limites = Limites(partes);
        raiz.transform.localScale = Vector3.one * (largo / Mathf.Max(limites.size.x, limites.size.y, limites.size.z));
        limites = Limites(partes);
        nodo.position -= new Vector3(limites.center.x, limites.min.y, limites.center.z);

        switch (pieza)
        {
            case "deportivo":
                ArmarDeportivo(raiz.transform, nodo, partes);
                raiz.AddComponent<AccionPuertas>();
                break;
            case "electrico":
                ArmarElectrico(raiz.transform, partes);
                raiz.AddComponent<AccionBateria>();
                break;
            case "f1":
                ArmarF1(raiz.transform, nodo, partes);
                raiz.AddComponent<AccionF1>();
                break;
            case "v8":
                ArmarMotor(raiz.transform, partes);
                raiz.AddComponent<AccionMotor>();
                break;
            case "llantas":
                Agrupar(raiz.transform, "Gira", Nombres(partes, "Gira"));
                raiz.AddComponent<AccionLlanta>();
                break;
            case "frenos":
                Agrupar(raiz.transform, "Gira", Nombres(partes, "Gira"));
                raiz.AddComponent<AccionFrenos>();
                break;
            case "suspension":
                ArmarSuspension(raiz.transform, partes);
                raiz.AddComponent<AccionSuspension>();
                break;
            case "transmision":
                ArmarPlanetario(raiz.transform, partes);
                raiz.AddComponent<AccionTransmision>();
                break;
            case "turbo":
                Agrupar(raiz.transform, "Gira", Nombres(partes, "Gira"));
                ArmarRutas(raiz.transform, carpeta);
                raiz.AddComponent<AccionTurbo>();
                break;
            case "copa":
                ArmarCopa(raiz.transform, partes);
                raiz.AddComponent<AccionCopa>();
                break;
        }

        if (partes.Any(p => p.sharedMaterials.Any(m => m == null || m.shader.name != "Universal Render Pipeline/Lit")))
        {
            throw new System.Exception("Material sin adaptar a URP en " + pieza);
        }
        if (!partes.Any(p => p.sharedMaterials.Any(m => m.name.StartsWith("Carroceria"))))
        {
            throw new System.Exception("Sin material de pintura en " + pieza);
        }
        Debug.Log("PIEZA IMPORTADA " + pieza + " · " + partes.Sum(p => p.GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3) + " triángulos");
        PrefabUtility.SaveAsPrefabAsset(raiz, prefabs + pieza + ".prefab");
        Object.DestroyImmediate(raiz);
    }

    // ---------- Partes que se mueven ----------

    private static Vector3 Centro(Renderer[] partes, string nombre)
    {
        return partes.First(p => p.name.StartsWith(nombre)).bounds.center;
    }

    private static Renderer[] Nombres(Renderer[] partes, string prefijo)
    {
        return partes.Where(p => p.name.StartsWith(prefijo)).ToArray();
    }

    // Nodo con pivote en el centro de la parte de referencia y su eje de giro en Z local.
    private static Transform Agrupar(Transform padre, string nombre, Renderer[] partes, Renderer referencia = null, bool ejeLargo = false)
    {
        if (partes.Length == 0)
        {
            throw new System.Exception("No hay partes para " + nombre);
        }
        if (referencia == null)
        {
            Renderer eje = partes.FirstOrDefault(p => p.name.Contains("Eje"));
            ejeLargo |= eje != null;
            referencia = eje != null ? eje : partes.OrderByDescending(p => Volumen(p.bounds)).First();
        }
        Eje(referencia, ejeLargo, out Vector3 centro, out Vector3 direccion, out _);
        Transform grupo = Nodo(nombre, padre, centro, direccion);
        foreach (Renderer parte in partes)
        {
            parte.transform.SetParent(grupo, true);
        }
        return grupo;
    }

    // Cada llanta en su nodo (gira en Z local), la aleta del DRS en otro y la dirección de la nariz.
    // Todo queda dentro de "Pieza" para que AccionF1 lo lance hacia adelante junto.
    private static void ArmarF1(Transform raiz, Transform pieza, Renderer[] partes)
    {
        string[] ruedas = { "DI", "DD", "TI", "TD" };
        for (int i = 0; i < ruedas.Length; i++)
        {
            Agrupar(pieza, "Rueda" + (i + 1), Nombres(partes, "Gira_Rueda" + ruedas[i]));
        }
        Agrupar(pieza, "DRS", Nombres(partes, "Aleta"), null, true);
        Vector3 adelante = raiz.InverseTransformDirection(Centro(partes, "Fijo_Nariz") - Centro(partes, "Fijo_Cola"));
        adelante.y = 0f;
        var nodoAdelante = new GameObject("Adelante").transform;
        nodoAdelante.SetParent(raiz, false);
        nodoAdelante.localPosition = adelante.normalized;
    }

    // Deportivo: cada rueda en su nodo y cada puerta en una bisagra vertical sobre su borde delantero
    // (las puertas se separaron de la carrocería en Blender). "Adelante" guarda hacia dónde mira la nariz.
    private static void ArmarDeportivo(Transform raiz, Transform pieza, Renderer[] partes)
    {
        for (int i = 1; i <= 4; i++)
        {
            Agrupar(pieza, "Rueda" + i, Nombres(partes, "Gira_Rueda" + i));
        }
        Vector3 adelante = Centro(partes, "Gira_Rueda1") - Centro(partes, "Gira_Rueda3");
        adelante.y = 0f;
        adelante.Normalize();
        foreach (string lado in new[] { "Izq", "Der" })
        {
            Renderer[] puerta = Nombres(partes, "Puerta_" + lado);
            if (puerta.Length != 1)
            {
                throw new System.Exception("El deportivo no tiene la puerta " + lado);
            }
            // La bisagra es el promedio de los vértices del borde delantero de la puerta (el 8 % más adelantado).
            Vector3[] puntos = puerta[0].GetComponent<MeshFilter>().sharedMesh.vertices
                .Select(v => puerta[0].transform.TransformPoint(v)).ToArray();
            float frente = puntos.Max(p => Vector3.Dot(p, adelante));
            float atras = puntos.Min(p => Vector3.Dot(p, adelante));
            Vector3[] borde = puntos.Where(p => Vector3.Dot(p, adelante) >= frente - (frente - atras) * 0.08f).ToArray();
            Vector3 bisagra = borde.Aggregate(Vector3.zero, (suma, p) => suma + p) / borde.Length;
            Transform nodoPuerta = Nodo("Puerta" + lado, pieza, bisagra, Vector3.up);
            puerta[0].transform.SetParent(nodoPuerta, true);
        }
        Vector3 nariz = raiz.InverseTransformDirection(adelante);
        nariz.y = 0f;
        var nodoAdelante = new GameObject("Adelante").transform;
        nodoAdelante.SetParent(raiz, false);
        nodoAdelante.localPosition = nariz.normalized;
    }

    // Eléctrico: la carrocería (Sube_*) va en "Carroceria" con el pivote en su base; la batería y los dos
    // motores (Bateria_*, modelados en Blender) van en "Bateria", apagada hasta que se pide.
    // "Arriba" guarda cuánto sube la carrocería para que se vea todo el piso, en coordenadas de la raíz.
    private static void ArmarElectrico(Transform raiz, Renderer[] partes)
    {
        Renderer[] carroceria = Nombres(partes, "Sube_");
        Renderer[] bateria = Nombres(partes, "Bateria_");
        if (carroceria.Length == 0 || bateria.Length == 0)
        {
            throw new System.Exception("El eléctrico no tiene carrocería o batería separadas");
        }
        Bounds cuerpo = Limites(carroceria);
        Bounds paquete = Limites(bateria);
        Transform nodoCarroceria = Nodo("Carroceria", raiz, new Vector3(cuerpo.center.x, cuerpo.min.y, cuerpo.center.z), Vector3.forward);
        foreach (Renderer parte in carroceria)
        {
            parte.transform.SetParent(nodoCarroceria, true);
        }
        Transform nodoBateria = Nodo("Bateria", raiz, paquete.center, Vector3.forward);
        foreach (Renderer parte in bateria)
        {
            parte.transform.SetParent(nodoBateria, true);
        }
        nodoBateria.gameObject.SetActive(false);
        var arriba = new GameObject("Arriba").transform;
        arriba.SetParent(raiz, false);
        float subida = paquete.max.y - cuerpo.min.y + cuerpo.size.y * 0.45f;
        arriba.localPosition = raiz.InverseTransformVector(Vector3.up * subida);
    }

    // Vista explotada del V8: un nodo por grupo dentro de "Desarme" y el centro del bloque como referencia.
    private static void ArmarMotor(Transform raiz, Renderer[] partes)
    {
        string[] grupos =
        {
            "Multiple", "CabezaIzq", "CabezaDer", "BujiasIzq", "BujiasDer", "EscapeIzq", "EscapeDer",
            "PistonesIzq", "PistonesDer", "Ciguenal", "Carter", "Polea", "Volante",
        };
        Transform desarme = Nodo("Desarme", raiz, raiz.position, Vector3.forward);
        var centro = new GameObject("Centro").transform;
        centro.SetParent(desarme, false);
        centro.position = Limites(partes.Where(p => p.name.StartsWith("Fijo_")).ToArray()).center;
        Bounds total = Limites(partes);
        foreach (string grupo in grupos)
        {
            Renderer[] miembros = Nombres(partes, grupo + "_");
            if (miembros.Length == 0)
            {
                throw new System.Exception("El V8 no tiene el grupo " + grupo);
            }
            Transform nodoGrupo = Nodo(grupo, desarme, Limites(miembros).center, Vector3.forward);
            foreach (Renderer miembro in miembros)
            {
                miembro.transform.SetParent(nodoGrupo, true);
            }
        }
        desarme.gameObject.AddComponent<LargoPieza>().largo =
            Mathf.Max(total.size.x, total.size.y, total.size.z) / raiz.lossyScale.x;
    }

    // Copa secreta: todo lo que se levanta (Sube_*) va en "Copa", con el pivote en su pie;
    // "Arriba" guarda cuánto sube (un tercio de su altura) en coordenadas de la raíz.
    private static void ArmarCopa(Transform raiz, Renderer[] partes)
    {
        Renderer[] copa = partes.Where(p => p.name.Contains("Sube_")).ToArray();
        if (copa.Length == 0)
        {
            throw new System.Exception("La copa no tiene partes Sube_");
        }
        Bounds limites = Limites(copa);
        Transform nodo = Nodo("Copa", raiz, new Vector3(limites.center.x, limites.min.y, limites.center.z), Vector3.forward);
        foreach (Renderer parte in copa)
        {
            parte.transform.SetParent(nodo, true);
        }
        var arriba = new GameObject("Arriba").transform;
        arriba.SetParent(raiz, false);
        arriba.localPosition = raiz.InverseTransformVector(Vector3.up * limites.size.y * 0.33f);
    }

    private static void ArmarSuspension(Transform raiz, Renderer[] partes)
    {
        Renderer espiras = Nombres(partes, "Resorte").First();
        Eje(espiras, true, out Vector3 centro, out Vector3 direccion, out float alto);
        if (Vector3.Dot(direccion, Vector3.up) < 0f)
        {
            direccion = -direccion;
        }
        Transform resorte = Nodo("Resorte", raiz, centro - direccion * (alto / 2f), direccion);
        espiras.transform.SetParent(resorte, true);
        resorte.gameObject.AddComponent<LargoPieza>().largo = alto / raiz.lossyScale.x;
        Transform arriba = Nodo("Arriba", raiz, raiz.position, Vector3.forward);
        foreach (Renderer parte in Nombres(partes, "Arriba"))
        {
            parte.transform.SetParent(arriba, true);
        }
    }

    // La corona queda fija; el portador gira en su centro y lleva a los planetas y al sol.
    private static void ArmarPlanetario(Transform raiz, Renderer[] partes)
    {
        Renderer corona = partes.First(p => p.name.StartsWith("Fijo_Corona"));
        Eje(corona, false, out Vector3 centro, out Vector3 direccion, out _);
        Transform portador = Nodo("Portador", raiz, centro, direccion);
        foreach (Renderer parte in Nombres(partes, "Portador"))
        {
            parte.transform.SetParent(portador, true);
        }
        Transform sol = Nodo("Sol", portador, centro, direccion);
        foreach (Renderer parte in Nombres(partes, "Sol"))
        {
            parte.transform.SetParent(sol, true);
        }
        for (int i = 1; i <= 3; i++)
        {
            Renderer[] engranes = Nombres(partes, "Planeta" + i);
            Vector3 centroPlaneta = engranes[0].bounds.center;
            centroPlaneta -= direccion * Vector3.Dot(centroPlaneta - centro, direccion);
            Transform planeta = Nodo("Planeta" + i, portador, centroPlaneta, direccion);
            foreach (Renderer parte in engranes)
            {
                parte.transform.SetParent(planeta, true);
            }
        }
    }

    // Los vacíos RutaAire_n / RutaGases_n de Blender se ordenan bajo un nodo por ruta,
    // y se agregan las partículas (apagadas) que AccionTurbo mueve por ellas.
    private static void ArmarRutas(Transform raiz, string carpeta)
    {
        Material aire = MaterialSimple(carpeta + "turbo_AireFrio.mat", new Color32(0x8E, 0xC5, 0xFF, 0xFF));
        Material gases = MaterialSimple(carpeta + "turbo_Gases.mat", new Color32(0xFF, 0x7A, 0x2F, 0xFF));
        foreach (string nombre in new[] { "RutaAire", "RutaGases" })
        {
            Transform ruta = Nodo(nombre, raiz, raiz.position, Vector3.forward);
            Transform[] puntos = raiz.GetComponentsInChildren<Transform>(true)
                .Where(t => t.name.StartsWith(nombre + "_"))
                .OrderBy(t => int.Parse(t.name.Substring(nombre.Length + 1).Split('.')[0]))
                .ToArray();
            if (puntos.Length < 2)
            {
                throw new System.Exception("Ruta incompleta: " + nombre);
            }
            foreach (Transform punto in puntos)
            {
                punto.SetParent(ruta, true);
            }
            Transform grupo = Nodo(nombre == "RutaAire" ? "Aire" : "Gases", raiz, raiz.position, Vector3.forward);
            for (int i = 0; i < 7; i++)
            {
                GameObject particula = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.DestroyImmediate(particula.GetComponent<Collider>());
                particula.name = "Particula";
                particula.transform.SetParent(grupo, false);
                particula.transform.localPosition = puntos[0].localPosition;
                particula.transform.localScale = Vector3.one * 0.008f;
                particula.GetComponent<Renderer>().sharedMaterial = nombre == "RutaAire" ? aire : gases;
                particula.SetActive(false);
            }
        }
    }

    // ---------- Geometría ----------

    // Centro y eje de una parte a partir de su malla: el eje es su lado más corto (discos, engranes)
    // o el más largo (ejes, resortes).
    private static void Eje(Renderer parte, bool largoMayor, out Vector3 centro, out Vector3 direccion, out float tamano)
    {
        Mesh malla = parte.GetComponent<MeshFilter>().sharedMesh;
        Vector3 medida = malla.bounds.size;
        Vector3[] ejes = { Vector3.right, Vector3.up, Vector3.forward };
        float[] valores = { Escalado(parte, Vector3.right, medida.x), Escalado(parte, Vector3.up, medida.y), Escalado(parte, Vector3.forward, medida.z) };
        int indice = 0;
        for (int i = 1; i < 3; i++)
        {
            if (largoMayor ? valores[i] > valores[indice] : valores[i] < valores[indice])
            {
                indice = i;
            }
        }
        centro = parte.transform.TransformPoint(malla.bounds.center);
        direccion = parte.transform.TransformDirection(ejes[indice]).normalized;
        tamano = valores[indice];
    }

    private static float Escalado(Renderer parte, Vector3 eje, float medida)
    {
        return parte.transform.TransformVector(eje * medida).magnitude;
    }

    private static Transform Nodo(string nombre, Transform padre, Vector3 posicion, Vector3 eje)
    {
        var nodo = new GameObject(nombre).transform;
        nodo.SetParent(padre, false);
        nodo.position = posicion;
        Vector3 arriba = Mathf.Abs(Vector3.Dot(eje, Vector3.up)) > 0.9f ? Vector3.forward : Vector3.up;
        nodo.rotation = Quaternion.LookRotation(eje, arriba);
        return nodo;
    }

    private static Bounds Limites(Renderer[] partes)
    {
        Bounds limites = partes[0].bounds;
        foreach (Renderer parte in partes)
        {
            limites.Encapsulate(parte.bounds);
        }
        return limites;
    }

    private static float Volumen(Bounds limites)
    {
        return limites.size.x * limites.size.y * limites.size.z;
    }

    // ---------- Materiales ----------

    // Blender agrega ".001" cuando un nombre ya existe en el archivo; se compara sin ese sufijo.
    private static Material MaterialDe(Dictionary<string, Material> materiales, Material original, string pieza)
    {
        string nombre = original == null ? "" : System.Text.RegularExpressions.Regex.Replace(original.name, @"\.\d{3}$", "");
        if (!materiales.TryGetValue(nombre, out Material material))
        {
            throw new System.Exception("Material sin convertir en " + pieza + ": " + (original == null ? "(vacío)" : original.name));
        }
        return material;
    }

    // URP/Lit a partir de materials.json. El metal se limita porque en AR no hay reflejos que lo iluminen.
    private static Dictionary<string, Material> CrearMateriales(string carpeta)
    {
        var resultado = new Dictionary<string, Material>();
        JObject datos = JObject.Parse(File.ReadAllText(carpeta + "materials.json"));
        foreach (JObject registro in datos["materials"])
        {
            string nombre = (string)registro["name"];
            string ruta = carpeta + nombre + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, ruta);
            }
            JArray valores = (JArray)registro["color"];
            Color color = new Color((float)valores[0], (float)valores[1], (float)valores[2], 1f).gamma;
            JObject texturas = (JObject)registro["textures"];
            string colorBase = (string)texturas["baseColor"];
            string normal = (string)texturas["normal"];
            // Una misma imagen en color y relieve es una máscara (p. ej. letras del neumático), no su color.
            if (colorBase != null && colorBase == normal)
            {
                colorBase = null;
            }
            if (colores.TryGetValue(nombre, out Color corregido))
            {
                color = corregido;
            }
            material.SetColor("_BaseColor", colorBase == null ? color : Color.white);
            material.SetFloat("_Metallic", Mathf.Min(0.5f, (float)registro["metallic"]));
            material.SetFloat("_Smoothness", lisuras.TryGetValue(nombre, out float lisura) ? lisura : Mathf.Clamp(1f - (float)registro["roughness"], 0.1f, 0.8f));
            material.SetTexture("_BaseMap", colorBase == null ? null : Textura(carpeta + colorBase, false));
            // Sólo mapas de normales de verdad (algunos modelos usan imágenes de relieve en ese canal).
            bool esNormal = normal != null && normal != colorBase && normal.ToLowerInvariant().Contains("normal");
            material.SetTexture("_BumpMap", esNormal ? Textura(carpeta + normal, true) : null);
            if (esNormal)
            {
                material.EnableKeyword("_NORMALMAP");
            }
            else
            {
                material.DisableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(material);
            resultado[nombre] = material;
        }
        return resultado;
    }

    private static Texture2D Textura(string ruta, bool normal)
    {
        var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
        importador.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importador.sRGBTexture = !normal;
        importador.maxTextureSize = 1024;
        importador.mipmapEnabled = true;
        importador.textureCompression = TextureImporterCompression.CompressedHQ;
        importador.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
    }

    private static Material MaterialSimple(string ruta, Color color)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.6f);
        EditorUtility.SetDirty(material);
        return material;
    }

    // ---------- Vistas de revisión ----------

    // Fotos de cada pieza desde donde la vería el celular, para revisar tamaño y orientación.
    public static void Vistas(string salida)
    {
        Directory.CreateDirectory(salida);
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.72f);
        RenderSettings.skybox = null;
        var luz = new GameObject("Luz").AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.intensity = 1.3f;
        luz.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        var camara = new GameObject("Camara").AddComponent<Camera>();
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = new Color(0.91f, 0.935f, 0.97f);
        camara.fieldOfView = 40f;
        camara.nearClipPlane = 0.01f;
        camara.transform.position = new Vector3(0f, 0.22f, -0.3f);
        camara.transform.LookAt(new Vector3(0f, 0.04f, 0f));
        camara.gameObject.AddComponent<UniversalAdditionalCameraData>();
        var pagina = GameObject.CreatePrimitive(PrimitiveType.Quad);
        pagina.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        pagina.transform.localScale = new Vector3(0.18f, 0.12f, 1f);
        foreach (string pieza in piezas)
        {
            var modelo = (GameObject)Object.Instantiate(Resources.Load<GameObject>("Modelos/" + pieza));
            Foto(camara, Path.Combine(salida, pieza + ".png"));
            // Segunda foto a media acción, para revisar pivotes y ejes sin entrar a Play.
            var accion = modelo.GetComponent<AccionPieza>();
            if (accion != null)
            {
                Invocar(accion, "Buscar");
                switch (accion)
                {
                    case AccionTransmision _: Invocar(accion, "Colocar", 30f); break;
                    case AccionPuertas _: Invocar(accion, "Colocar", 1f); break;
                    case AccionBateria _: Invocar(accion, "Colocar", 1f, 1f); break;
                    case AccionMotor _: Invocar(accion, "Colocar", 1f); break;
                    case AccionF1 _: modelo.transform.Find("Pieza/DRS").Rotate(0f, 0f, 28f, Space.Self); break;
                    case AccionCopa _:
                        modelo.transform.Find("Copa").localPosition += modelo.transform.Find("Arriba").localPosition;
                        modelo.transform.Find("Copa").Rotate(0f, 40f, 0f, Space.Self);
                        break;
                    case AccionSuspension _: Invocar(accion, "Hundir", 0.22f); break;
                    case AccionTurbo _:
                        Invocar(accion, "Mostrar", true);
                        foreach (string ruta in new[] { "aire", "gases" })
                        {
                            var campo = typeof(AccionTurbo).GetField(ruta, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            var puntos = typeof(AccionTurbo).GetField(ruta == "aire" ? "rutaAire" : "rutaGases", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            typeof(AccionTurbo).GetMethod("Mover", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                                .Invoke(null, new[] { campo.GetValue(accion), puntos.GetValue(accion), (object)0.5f });
                        }
                        modelo.transform.Find("Gira").Rotate(0f, 0f, 60f, Space.Self);
                        break;
                    default: modelo.transform.Find("Gira").Rotate(0f, 0f, 60f, Space.Self); break;
                }
                Foto(camara, Path.Combine(salida, pieza + "_accion.png"));
            }
            Object.DestroyImmediate(modelo);
        }
    }

    private static void Invocar(Object objeto, string metodo, params object[] argumentos)
    {
        objeto.GetType().GetMethod(metodo, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .Invoke(objeto, argumentos);
    }

    private static void Foto(Camera camara, string archivo)
    {
        {
            var destino = new RenderTexture(1200, 900, 24, RenderTextureFormat.ARGB32);
            destino.Create();
            camara.targetTexture = destino;
            camara.Render();
            RenderTexture.active = destino;
            var imagen = new Texture2D(1200, 900, TextureFormat.RGB24, false);
            imagen.ReadPixels(new Rect(0, 0, 1200, 900), 0, 0);
            imagen.Apply();
            File.WriteAllBytes(archivo, imagen.EncodeToPNG());
            RenderTexture.active = null;
            camara.targetTexture = null;
            destino.Release();
            Object.DestroyImmediate(destino);
            Object.DestroyImmediate(imagen);
        }
    }
}
