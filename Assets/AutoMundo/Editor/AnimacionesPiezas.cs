using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Crea las animaciones de los modelos como clips (.anim) y Animator Controllers en
// Assets/AutoMundo/Animaciones, igual que la plantilla de la app AR:
// cada controlador tiene un estado Quieto y un estado Accion que vuelve solo al terminar.
// Los scripts del juego solo disparan los parámetros (SetTrigger / SetBool).
public static class AnimacionesPiezas
{
    private const string carpeta = "Assets/AutoMundo/Animaciones/";
    private static readonly System.Type tipoTransform = typeof(Transform);

    // ---------- Modelo de la cámara: girar, saltar y despegar ----------

    public static AnimatorController CrearAnimadorModelo(Transform raiz, Transform giro, Transform salto)
    {
        CrearCarpeta();
        AnimationClip giroQuieto = NuevoClip("GiroQuieto", false);
        Vector3Fijo(giroQuieto, raiz, giro, "localEulerAnglesRaw", Vector3.zero);
        AnimationClip girar = NuevoClip("Girar", true);
        Eje(girar, raiz, giro, "localEulerAnglesRaw", 1, Vector3.zero, new Keyframe(0f, 0f, 45f, 45f), new Keyframe(8f, 360f, 45f, 45f));

        AnimationClip saltoQuieto = NuevoClip("SaltoQuieto", false);
        Vector3Fijo(saltoQuieto, raiz, salto, "m_LocalPosition", Vector3.zero);
        Vector3Fijo(saltoQuieto, raiz, salto, "localEulerAnglesRaw", Vector3.zero);
        AnimationClip saltar = NuevoClip("Saltar", false);
        Eje(saltar, raiz, salto, "m_LocalPosition", 1, Vector3.zero, new Keyframe(0f, 0f, 0f, 0.21f), new Keyframe(0.225f, 0.03f), new Keyframe(0.45f, 0f, -0.21f, 0f));
        // Easter egg del claxon: el auto despega, da dos vueltas en el aire y aterriza.
        AnimationClip despegar = NuevoClip("Despegar", false);
        Eje(despegar, raiz, salto, "m_LocalPosition", 1, Vector3.zero, new Keyframe(0f, 0f, 0f, 0.29f), new Keyframe(1.2f, 0.22f), new Keyframe(2.4f, 0f, -0.29f, 0f));
        Eje(despegar, raiz, salto, "localEulerAnglesRaw", 1, Vector3.zero, new Keyframe(0f, 0f), new Keyframe(2.4f, 720f));
        Curva(despegar, raiz, salto, tipoTransform, "localEulerAnglesRaw.x", new Keyframe(0f, 0f), new Keyframe(1.2f, 25f), new Keyframe(2.4f, 0f));

        var controlador = AnimatorController.CreateAnimatorControllerAtPath(carpeta + "ModeloAnimador.controller");
        controlador.AddParameter("Girando", AnimatorControllerParameterType.Bool);
        controlador.AddParameter("Saltar", AnimatorControllerParameterType.Trigger);
        controlador.AddParameter("Despegar", AnimatorControllerParameterType.Trigger);

        // Capa Giro: Quieto <-> Girar mientras Girando esté prendido.
        AnimatorStateMachine capaGiro = Capa(controlador, "Giro");
        AnimatorState quietoGiro = Estado(capaGiro, "Quieto", giroQuieto, 0);
        AnimatorState estadoGirar = Estado(capaGiro, "Girar", girar, 1);
        Transicion(quietoGiro, estadoGirar, 0.2f, "Girando");
        Transicion(estadoGirar, quietoGiro, 0.3f, "!Girando");

        // Capa Salto: Quieto -> Saltar o Despegar -> Quieto al terminar.
        AnimatorStateMachine capaSalto = Capa(controlador, "Salto");
        AnimatorState quietoSalto = Estado(capaSalto, "Quieto", saltoQuieto, 0);
        AnimatorState estadoSaltar = Estado(capaSalto, "Saltar", saltar, 1);
        AnimatorState estadoDespegar = Estado(capaSalto, "Despegar", despegar, 2);
        Transicion(quietoSalto, estadoSaltar, 0f, "Saltar");
        Transicion(quietoSalto, estadoDespegar, 0f, "Despegar");
        AlTerminar(estadoSaltar, quietoSalto);
        AlTerminar(estadoDespegar, quietoSalto);
        return controlador;
    }

    // ---------- Piezas de la revista: una animación «Accion» por pieza ----------

    public static void Crear(GameObject pieza, string id)
    {
        CrearCarpeta();
        Transform raiz = pieza.transform;
        AnimationClip accion = NuevoClip(id + "_Accion", false);
        switch (id)
        {
            case "deportivo": Puertas(accion, raiz); break;
            case "electrico": Bateria(accion, raiz); break;
            case "f1": F1(accion, raiz); break;
            case "v8": Motor(accion, raiz); break;
            case "llantas": Girar(accion, raiz, raiz.Find("Gira"), 0f, 1080f, 0f, 2.4f); break;
            case "frenos": Frenos(accion, raiz); break;
            case "suspension": Suspension(accion, raiz); break;
            case "transmision": Transmision(accion, raiz); break;
            case "turbo": Turbo(accion, raiz); break;
            case "copa": Copa(accion, raiz); break;
            default: return;
        }

        // Quieto deja cada parte como empieza la acción (su primer cuadro).
        AnimationClip quieto = NuevoClip(id + "_Quieto", false);
        foreach (EditorCurveBinding enlace in AnimationUtility.GetCurveBindings(accion))
        {
            float inicio = AnimationUtility.GetEditorCurve(accion, enlace).keys[0].value;
            AnimationUtility.SetEditorCurve(quieto, enlace, new AnimationCurve(new Keyframe(0f, inicio)));
        }

        var controlador = AnimatorController.CreateAnimatorControllerAtPath(carpeta + id + ".controller");
        controlador.AddParameter("Accion", AnimatorControllerParameterType.Trigger);
        AnimatorStateMachine capa = Capa(controlador, "Accion");
        AnimatorState estadoQuieto = Estado(capa, "Quieto", quieto, 0);
        AnimatorState estadoAccion = Estado(capa, "Accion", accion, 1);
        Transicion(estadoQuieto, estadoAccion, 0f, "Accion");
        AlTerminar(estadoAccion, estadoQuieto);

        var animador = pieza.AddComponent<Animator>();
        animador.runtimeAnimatorController = controlador;
        animador.applyRootMotion = false;
    }

    // Abrir puertas: cada puerta gira 62° hacia su lado y se vuelve a cerrar.
    private static void Puertas(AnimationClip clip, Transform raiz)
    {
        Vector3 adelante = raiz.Find("Adelante").localPosition.normalized;
        Vector3 lado = Vector3.Cross(Vector3.up, adelante);
        foreach (string nombre in new[] { "Pieza/PuertaIzq", "Pieza/PuertaDer" })
        {
            Transform puerta = raiz.Find(nombre);
            float abierta = 62f * SentidoHaciaAfuera(raiz, puerta, lado);
            GiroEnZ(clip, raiz, puerta, new Keyframe(0f, 0f), new Keyframe(0.7f, abierta), new Keyframe(2.5f, abierta), new Keyframe(3.2f, 0f));
        }
    }

    // Se prueba un giro pequeño y se elige el sentido que aleja la puerta del auto.
    private static float SentidoHaciaAfuera(Transform raiz, Transform puerta, Vector3 lado)
    {
        Quaternion giro = puerta.localRotation;
        Vector3 antes = CentroDe(raiz, puerta);
        float costado = Mathf.Sign(Vector3.Dot(antes, lado));
        puerta.localRotation = giro * Quaternion.AngleAxis(10f, Vector3.forward);
        Vector3 despues = CentroDe(raiz, puerta);
        puerta.localRotation = giro;
        return Vector3.Dot(despues - antes, lado * costado) > 0f ? 1f : -1f;
    }

    private static Vector3 CentroDe(Transform raiz, Transform parte)
    {
        Renderer malla = parte.GetComponentInChildren<Renderer>(true);
        return raiz.InverseTransformPoint(malla.transform.TransformPoint(malla.localBounds.center));
    }

    // Ver batería: la carrocería sube y aparece la batería de abajo.
    private static void Bateria(AnimationClip clip, Transform raiz)
    {
        Transform carroceria = raiz.Find("Carroceria");
        Mover(clip, raiz, carroceria, raiz.Find("Arriba").localPosition, 0.8f, 3.6f, 4.4f);
        Mostrar(clip, raiz, raiz.Find("Bateria"), 4.4f);
    }

    // F1: las ruedas aceleran, el alerón (DRS) se abre y el auto avanza un poco.
    private static void F1(AnimationClip clip, Transform raiz)
    {
        for (int i = 1; i <= 4; i++)
        {
            Girar(clip, raiz, raiz.Find("Pieza/Rueda" + i), 0.5f, 3600f, 1800f, 2.6f);
        }
        Transform drs = raiz.Find("Pieza/DRS");
        GiroEnZ(clip, raiz, drs, new Keyframe(0f, 0f), new Keyframe(0.5f, 28f), new Keyframe(1.7f, 28f), new Keyframe(2.6f, 0f));
        Transform cuerpo = raiz.Find("Pieza");
        Vector3 avance = raiz.Find("Adelante").localPosition.normalized * 0.035f;
        Vector3 inicio = cuerpo.localPosition;
        Posicion(clip, raiz, cuerpo, new[] { 0f, 1.3f, 2.6f }, new[] { inicio, inicio + avance, inicio });
    }

    // Motor V8: el motor sube y sus grupos se separan (desarme), se quedan un momento y regresan.
    private static readonly Dictionary<string, float> distancias = new Dictionary<string, float>
    {
        { "Multiple", 0.2f }, { "CabezaIzq", 0.18f }, { "CabezaDer", 0.18f },
        { "BujiasIzq", 0.3f }, { "BujiasDer", 0.3f }, { "EscapeIzq", 0.27f }, { "EscapeDer", 0.27f },
        { "PistonesIzq", 0.11f }, { "PistonesDer", 0.11f }, { "Ciguenal", 0.11f }, { "Carter", 0.2f },
        { "Polea", 0.18f }, { "Volante", 0.18f },
    };

    private static void Motor(AnimationClip clip, Transform raiz)
    {
        Transform desarme = raiz.Find("Desarme");
        Vector3 centro = desarme.Find("Centro").localPosition;
        float largo = desarme.GetComponent<LargoPieza>().largo;
        Mover(clip, raiz, raiz, Vector3.up * 0.2f * largo * raiz.localScale.y, 1.1f, 4.3f, 5.3f);
        foreach (Transform grupo in desarme)
        {
            if (!distancias.TryGetValue(grupo.name, out float fraccion))
            {
                continue;
            }
            Vector3 direccion = grupo.localPosition - centro;
            if (grupo.name == "Carter" || grupo.name == "Ciguenal")
            {
                direccion = Vector3.down;
            }
            else if (grupo.name == "Multiple")
            {
                direccion = Vector3.up;
            }
            Mover(clip, raiz, grupo, direccion.normalized * fraccion * largo, 1.1f, 4.3f, 5.3f);
        }
    }

    // Frenos: el disco acelera, frena y se pone al rojo; luego se enfría.
    private static void Frenos(AnimationClip clip, Transform raiz)
    {
        Transform disco = raiz.Find("Gira");
        GiroEnZ(clip, raiz, disco, new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.8f, 360f, 900f, 900f), new Keyframe(2.2f, 1080f, 0f, 0f), new Keyframe(3.6f, 1080f));
        Color caliente = new Color(1f, 0.42f, 0.16f);
        foreach (Renderer cara in disco.GetComponentsInChildren<Renderer>(true))
        {
            Material material = System.Array.Find(cara.sharedMaterials, m => m != null && m.name.Contains("Disco"));
            if (material == null)
            {
                continue;
            }
            Color frio = material.GetColor("_BaseColor");
            for (int canal = 0; canal < 3; canal++)
            {
                Curva(clip, raiz, cara.transform, cara.GetType(), "material._BaseColor." + "rgb"[canal],
                    new Keyframe(0f, frio[canal]), new Keyframe(0.8f, frio[canal]), new Keyframe(2.2f, caliente[canal]), new Keyframe(3.6f, frio[canal]));
            }
        }
    }

    // Suspensión: se hunde y rebota hasta quedar quieta (el resorte se encoge y se estira).
    private static void Suspension(AnimationClip clip, Transform raiz)
    {
        Transform arriba = raiz.Find("Arriba");
        Transform resorte = raiz.Find("Resorte");
        Vector3 abajo = arriba.parent.InverseTransformDirection(-resorte.forward).normalized;
        float largo = resorte.GetComponent<LargoPieza>().largo;
        float[] tiempos = { 0f, 0.35f, 0.71f, 1.06f, 1.42f, 1.75f };
        float[] hundido = { 0f, 0.22f, -0.07f, 0.023f, -0.007f, 0f };
        var posiciones = new Vector3[tiempos.Length];
        var escalas = new Keyframe[tiempos.Length];
        for (int i = 0; i < tiempos.Length; i++)
        {
            posiciones[i] = arriba.localPosition + abajo * largo * hundido[i];
            escalas[i] = new Keyframe(tiempos[i], resorte.localScale.z * (1f - hundido[i]));
        }
        Posicion(clip, raiz, arriba, tiempos, posiciones);
        Eje(clip, raiz, resorte, "m_LocalScale", 2, resorte.localScale, escalas);
    }

    // Transmisión planetaria: el portador da un tercio de vuelta, el sol 5 veces más y los planetas al revés.
    // Las vueltas terminan donde empezaron para que el regreso a Quieto no se note.
    private static void Transmision(AnimationClip clip, Transform raiz)
    {
        Transform portador = raiz.Find("Portador");
        Girar(clip, raiz, portador, 0.5f, 120f, 60f, 3f);
        Girar(clip, raiz, portador.Find("Sol"), 0.5f, 600f, 300f, 3f);
        for (int i = 1; i <= 3; i++)
        {
            Girar(clip, raiz, portador.Find("Planeta" + i), 0.5f, -300f, -150f, 3f);
        }
    }

    // Turbo: la turbina gira y el aire (azul) y los gases (naranja) recorren su camino.
    private static void Turbo(AnimationClip clip, Transform raiz)
    {
        Girar(clip, raiz, raiz.Find("Gira"), 0.6f, 4320f, 1800f, 3.2f);
        Recorrido(clip, raiz, raiz.Find("Aire"), raiz.Find("RutaAire"), 3.2f);
        Recorrido(clip, raiz, raiz.Find("Gases"), raiz.Find("RutaGases"), 3.2f);
    }

    // Cada partícula pasa por los puntos de la ruta (0.7 vueltas por segundo) y al final regresa al inicio.
    private static void Recorrido(AnimationClip clip, Transform raiz, Transform particulas, Transform ruta, float duracion)
    {
        var puntos = new Vector3[ruta.childCount];
        var tramos = new float[ruta.childCount];
        for (int i = 0; i < puntos.Length; i++)
        {
            puntos[i] = ruta.localPosition + ruta.localRotation * Vector3.Scale(ruta.localScale, ruta.GetChild(i).localPosition);
            tramos[i] = i == 0 ? 0f : tramos[i - 1] + Vector3.Distance(puntos[i - 1], puntos[i]);
        }
        const float vuelta = 1f / 0.7f;
        for (int p = 0; p < particulas.childCount; p++)
        {
            Transform particula = particulas.GetChild(p);
            float salida = -vuelta * p / particulas.childCount;
            var tiempos = new List<float> { 0f };
            var posiciones = new List<Vector3> { PuntoEn(puntos, tramos, (float)p / particulas.childCount) };
            for (float inicio = salida; inicio < duracion; inicio += vuelta)
            {
                for (int i = 0; i < puntos.Length; i++)
                {
                    // Al empezar otra vuelta salta del último punto al primero.
                    float t = inicio + vuelta * tramos[i] / tramos[puntos.Length - 1] + (i == 0 ? 0.001f : 0f);
                    if (t > 0f && t < duracion)
                    {
                        tiempos.Add(t);
                        posiciones.Add(puntos[i]);
                    }
                }
            }
            tiempos.Add(duracion);
            posiciones.Add(PuntoEn(puntos, tramos, Mathf.Repeat(duracion / vuelta + (float)p / particulas.childCount, 1f)));
            Posicion(clip, raiz, particula, tiempos.ToArray(), posiciones.ToArray(), true);
            Mostrar(clip, raiz, particula, duracion);
        }
    }

    private static Vector3 PuntoEn(Vector3[] puntos, float[] tramos, float avance)
    {
        float falta = avance * tramos[puntos.Length - 1];
        for (int i = 1; i < puntos.Length; i++)
        {
            if (falta <= tramos[i])
            {
                return Vector3.Lerp(puntos[i - 1], puntos[i], (falta - tramos[i - 1]) / (tramos[i] - tramos[i - 1]));
            }
        }
        return puntos[puntos.Length - 1];
    }

    // Copa (easter egg): sube, da dos vueltas y regresa a la página.
    private static void Copa(AnimationClip clip, Transform raiz)
    {
        Transform copa = raiz.Find("Copa");
        Mover(clip, raiz, copa, raiz.Find("Arriba").localPosition, 0.6f, 2.1f, 2.8f);
        Eje(clip, raiz, copa, "localEulerAnglesRaw", 1, copa.localEulerAngles, Desde(copa.localEulerAngles.y, new Keyframe(0f, 0f), new Keyframe(2.8f, 720f)));
    }

    // ---------- Clips: llaves de cada movimiento ----------

    // Gira en su eje Z: arranca suave hasta «velocidad», la mantiene y frena hasta sumar «grados».
    private static void Girar(AnimationClip clip, Transform raiz, Transform parte, float arranque, float grados, float velocidad, float duracion)
    {
        if (arranque <= 0f)
        {
            GiroEnZ(clip, raiz, parte, new Keyframe(0f, 0f), new Keyframe(duracion, grados));
            return;
        }
        float frenado = 2f * duracion - arranque - 2f * grados / velocidad;
        GiroEnZ(clip, raiz, parte,
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(arranque, velocidad * arranque / 2f, velocidad, velocidad),
            new Keyframe(duracion - frenado, grados - velocidad * frenado / 2f, velocidad, velocidad),
            new Keyframe(duracion, grados, 0f, 0f));
    }

    // Giro en Z local sumado a su rotación inicial (los ejes X y Y se quedan fijos).
    private static void GiroEnZ(AnimationClip clip, Transform raiz, Transform parte, params Keyframe[] llaves)
    {
        Eje(clip, raiz, parte, "localEulerAnglesRaw", 2, parte.localEulerAngles, Desde(parte.localEulerAngles.z, llaves));
    }

    // Se desplaza, se queda ahí un momento y regresa a donde empezó.
    private static void Mover(AnimationClip clip, Transform raiz, Transform parte, Vector3 desplazamiento, float llega, float espera, float regresa)
    {
        Vector3 inicio = parte.localPosition;
        Posicion(clip, raiz, parte, new[] { 0f, llega, espera, regresa }, new[] { inicio, inicio + desplazamiento, inicio + desplazamiento, inicio });
    }

    // Visible solo mientras dura la acción.
    private static void Mostrar(AnimationClip clip, Transform raiz, Transform parte, float duracion)
    {
        var curva = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.02f, 1f), new Keyframe(duracion - 0.02f, 1f), new Keyframe(duracion, 0f));
        for (int i = 0; i < curva.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curva, i, AnimationUtility.TangentMode.Constant);
            AnimationUtility.SetKeyRightTangentMode(curva, i, AnimationUtility.TangentMode.Constant);
        }
        Poner(clip, raiz, parte, typeof(GameObject), "m_IsActive", curva);
    }

    private static void Posicion(AnimationClip clip, Transform raiz, Transform parte, float[] tiempos, Vector3[] posiciones, bool lineal = false)
    {
        for (int eje = 0; eje < 3; eje++)
        {
            var curva = new AnimationCurve();
            for (int i = 0; i < tiempos.Length; i++)
            {
                curva.AddKey(new Keyframe(tiempos[i], posiciones[i][eje]));
            }
            for (int i = 0; lineal && i < curva.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curva, i, AnimationUtility.TangentMode.Linear);
                AnimationUtility.SetKeyRightTangentMode(curva, i, AnimationUtility.TangentMode.Linear);
            }
            Poner(clip, raiz, parte, tipoTransform, "m_LocalPosition." + "xyz"[eje], curva);
        }
    }

    // Anima un eje («eje» 0, 1 o 2) y deja los otros dos fijos en «resto».
    private static void Eje(AnimationClip clip, Transform raiz, Transform parte, string propiedad, int eje, Vector3 resto, params Keyframe[] llaves)
    {
        for (int i = 0; i < 3; i++)
        {
            string nombre = propiedad + "." + "xyz"[i];
            if (i == eje)
            {
                Curva(clip, raiz, parte, tipoTransform, nombre, llaves);
            }
            else
            {
                Curva(clip, raiz, parte, tipoTransform, nombre, new Keyframe(0f, resto[i]));
            }
        }
    }

    // Suma el ángulo inicial a cada llave (las llaves se escriben desde 0).
    private static Keyframe[] Desde(float inicio, params Keyframe[] llaves)
    {
        for (int i = 0; i < llaves.Length; i++)
        {
            llaves[i].value += inicio;
        }
        return llaves;
    }

    private static AnimationClip NuevoClip(string nombre, bool repetir)
    {
        var clip = new AnimationClip { name = nombre };
        AnimationClipSettings ajustes = AnimationUtility.GetAnimationClipSettings(clip);
        ajustes.loopTime = repetir;
        AnimationUtility.SetAnimationClipSettings(clip, ajustes);
        AssetDatabase.DeleteAsset(carpeta + nombre + ".anim");
        AssetDatabase.CreateAsset(clip, carpeta + nombre + ".anim");
        return clip;
    }

    private static void Curva(AnimationClip clip, Transform raiz, Transform objeto, System.Type tipo, string propiedad, params Keyframe[] llaves)
    {
        Poner(clip, raiz, objeto, tipo, propiedad, new AnimationCurve(llaves));
    }

    private static void Poner(AnimationClip clip, Transform raiz, Transform objeto, System.Type tipo, string propiedad, AnimationCurve curva)
    {
        string ruta = AnimationUtility.CalculateTransformPath(objeto, raiz);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(ruta, tipo, propiedad), curva);
    }

    private static void Vector3Fijo(AnimationClip clip, Transform raiz, Transform objeto, string propiedad, Vector3 valor)
    {
        Curva(clip, raiz, objeto, tipoTransform, propiedad + ".x", new Keyframe(0f, valor.x));
        Curva(clip, raiz, objeto, tipoTransform, propiedad + ".y", new Keyframe(0f, valor.y));
        Curva(clip, raiz, objeto, tipoTransform, propiedad + ".z", new Keyframe(0f, valor.z));
    }

    // ---------- Animator Controller: capas, estados y transiciones ----------

    // La primera capa reutiliza la "Base Layer"; las demás se agregan con peso 1.
    private static AnimatorStateMachine Capa(AnimatorController controlador, string nombre)
    {
        AnimatorControllerLayer[] capas = controlador.layers;
        if (capas.Length == 1 && capas[0].stateMachine.states.Length == 0)
        {
            capas[0].name = nombre;
            controlador.layers = capas;
            return capas[0].stateMachine;
        }
        controlador.AddLayer(nombre);
        capas = controlador.layers;
        capas[capas.Length - 1].defaultWeight = 1f;
        controlador.layers = capas;
        return capas[capas.Length - 1].stateMachine;
    }

    private static AnimatorState Estado(AnimatorStateMachine maquina, string nombre, Motion clip, int columna)
    {
        AnimatorState estado = maquina.AddState(nombre, new Vector3(260f + columna * 260f, 120f + (columna % 2) * 90f, 0f));
        estado.motion = clip;
        estado.writeDefaultValues = false;
        return estado;
    }

    // Condiciones separadas por espacio: "Girando" o "!Girando".
    private static void Transicion(AnimatorState desde, AnimatorState hacia, float duracion, string condiciones)
    {
        AnimatorStateTransition transicion = desde.AddTransition(hacia);
        transicion.hasExitTime = false;
        transicion.hasFixedDuration = true;
        transicion.duration = duracion;
        foreach (string condicion in condiciones.Split(' '))
        {
            bool negada = condicion.StartsWith("!");
            transicion.AddCondition(negada ? AnimatorConditionMode.IfNot : AnimatorConditionMode.If, 0f, condicion.TrimStart('!'));
        }
    }

    private static void AlTerminar(AnimatorState desde, AnimatorState hacia)
    {
        AnimatorStateTransition transicion = desde.AddTransition(hacia);
        transicion.hasExitTime = true;
        transicion.exitTime = 1f;
        transicion.hasFixedDuration = true;
        transicion.duration = 0f;
    }

    private static void CrearCarpeta()
    {
        if (!AssetDatabase.IsValidFolder("Assets/AutoMundo/Animaciones"))
        {
            AssetDatabase.CreateFolder("Assets/AutoMundo", "Animaciones");
        }
    }
}
