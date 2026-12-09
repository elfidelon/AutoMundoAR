#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using Image = UnityEngine.UI.Image;

// Solo existe en el editor (no entra al build del iPhone).
// Recorre la app sola tocando sus botones de verdad (invoca el onClick de cada Button, como un dedo),
// guarda un cuadro por frame para el video demostrativo, fotos para la documentación de Gamificación
// y el resultado de las comprobaciones de logros, progreso, examen y PlayerPrefs.
// Lo lanza GrabarDemostracion (Tools > AutoMundo AR > 6. Grabar demostración).
[DefaultExecutionOrder(10000)]
public class Demostracion : MonoBehaviour
{
    public const string Clave = "AutoMundoDemo";
    public const string ClaveCarpeta = "AutoMundoDemoCarpeta";
    public const string ClaveFase = "AutoMundoDemoFase";

    private const int ancho = 1080;
    private const int alto = 2340;
    private const int fps = 30;

    private string carpeta;
    private string carpetaCuadros;
    private string carpetaFotos;
    private int fase;

    private Texture2D lectura;
    private Texture2D lecturaUI;
    private RenderTexture render3D;
    private RenderTexture renderUI;
    private Camera camaraUI;
    private bool abortado;
    private bool grabando;
    private int cuadro;
    private string fotoPendiente;
    private readonly List<string> eventos = new List<string>();
    private readonly List<string> pruebas = new List<string>();
    private readonly StringBuilder registro = new StringBuilder();

    private Canvas lienzoToque;
    private RectTransform toque;
    private CanvasGroup grupoToque;
    private int vidaToque = -1;
    private CanvasGroup grupoAviso;
    private float alfaAvisoAnterior;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Arrancar()
    {
        if (!SessionState.GetBool(Clave, false))
        {
            return;
        }
        PantallaCamara.SinCamaraEnEditor = true;
        var objeto = new GameObject("Demostracion");
        DontDestroyOnLoad(objeto);
        objeto.AddComponent<Demostracion>();
    }

    private IEnumerator Start()
    {
        carpeta = SessionState.GetString(ClaveCarpeta, Path.GetFullPath("Docs/Video"));
        fase = SessionState.GetInt(ClaveFase, 1);
        carpetaCuadros = Path.Combine(carpeta, "cuadros");
        carpetaFotos = Path.Combine(carpeta, "fotos");
        Directory.CreateDirectory(carpetaCuadros);
        Directory.CreateDirectory(carpetaFotos);
        Time.captureFramerate = fps;
        render3D = new RenderTexture(ancho, alto, 24, RenderTextureFormat.ARGB32);
        renderUI = new RenderTexture(ancho, alto, 24, RenderTextureFormat.ARGB32);
        render3D.Create();
        renderUI.Create();
        lectura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        lecturaUI = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        CrearCamaraUI();
        CrearToque();

        IEnumerator recorrido = fase == 1 ? Recorrido() : Reapertura();
        float limite = Time.realtimeSinceStartup + 1500f;
        while (true)
        {
            bool sigue;
            try
            {
                sigue = recorrido.MoveNext();
            }
            catch (Exception error)
            {
                Log("ERROR " + error);
                break;
            }
            if (!sigue)
            {
                break;
            }
            if (Time.realtimeSinceStartup > limite)
            {
                Log("ERROR: se acabó el tiempo");
                break;
            }
            yield return recorrido.Current;
        }
        Terminar();
    }

    // ------------------------------------------------------------------
    // Fase 1: la experiencia completa desde cero.
    // ------------------------------------------------------------------

    private IEnumerator Recorrido()
    {
        grabando = true;
        Titulo("Inicio de la aplicación");
        yield return Esperar(1.0f);
        Foto("01_inicio");
        yield return Esperar(1.6f);
        Foto("02_bienvenida");
        yield return Esperar(0.8f);
        yield return Escribir("Fidel");
        yield return Esperar(0.5f);
        Foto("03_bienvenida_nombre");
        yield return Tocar("Arrancar", 0.5f);
        Foto("04_saludo_con_nombre");
        Comprobar("PlayerPrefs", "El nombre se guarda al tocar Arrancar", Usuario.NombreGuardado == "Fidel", "nombre = «" + Usuario.NombreGuardado + "»");
        yield return Esperar(1.4f);

        Titulo("Menú principal");
        Foto("05_menu_principal");
        yield return Esperar(1.2f);

        Titulo("Logros al empezar: todos bloqueados");
        yield return Tocar("BotonLogros", 1.0f);
        Foto("06_logros_bloqueados");
        Comprobar("Logros", "Al empezar no hay logros ni puntos", Logros.Ganados == 0 && Progreso.Puntos == 0, "logros = " + Logros.Ganados + ", puntos = " + Progreso.Puntos);
        yield return Esperar(1.2f);
        yield return Tocar("Regresar", 0.6f);

        Titulo("Configuración (engrane en todas las pantallas)");
        yield return Tocar("BotonConfiguracion", 0.8f);
        Foto("07_configuracion");
        PanelAjustes ajustes = Global.Ajustes;
        yield return Deslizar(Campo<Slider>(ajustes, "deslizadorMusica"), 0.35f, 1.0f);
        yield return Deslizar(Campo<Slider>(ajustes, "deslizadorEfectos"), 0.75f, 0.8f);
        yield return Tocar("Interruptor", 0.9f);
        Foto("08_configuracion_musica_apagada");
        Comprobar("Configuración", "Apagar la música se guarda", !Usuario.MusicaActiva, "musica_activa = " + PlayerPrefs.GetInt("musica_activa", 1));
        yield return Tocar("Interruptor", 0.6f);
        yield return Tocar("Listo", 0.6f);
        Comprobar("Configuración", "Los volúmenes quedan guardados al cerrar", Mathf.Abs(Usuario.VolumenMusica - 0.35f) < 0.01f && Mathf.Abs(Usuario.VolumenEfectos - 0.75f) < 0.01f,
            "música = " + Usuario.VolumenMusica.ToString("0.00") + ", efectos = " + Usuario.VolumenEfectos.ToString("0.00"));

        Titulo("Iniciar nueva experiencia pide confirmación");
        yield return Tocar("BotonNuevaExperiencia", 0.9f);
        Foto("09_dialogo_nueva_experiencia");
        yield return Tocar("Cancelar", 0.6f);
        Comprobar("PlayerPrefs", "Cancelar el diálogo no borra nada", Usuario.NombreGuardado == "Fidel", "nombre = «" + Usuario.NombreGuardado + "»");

        Titulo("Continuar: la revista en la app");
        yield return Tocar("BotonContinuar", 1.4f);
        Foto("10_portada_revista");
        yield return Esperar(1.0f);

        Titulo("Realidad aumentada: escanear la revista");
        yield return Tocar("BotonEscanear", 1.2f);
        LimpiarMensajeCamara();
        Foto("11_camara_buscando");
        yield return Esperar(1.0f);
        yield return Tocar("Simular", 1.2f, "encontrado");
        Foto("12_modelo_deportivo");
        Comprobar("Progreso", "Primera página: +20 pts y logro Primera vuelta", Progreso.Descubiertos == 1 && Progreso.Puntos == 20 && Logros.Tiene(Logros.Primera),
            "páginas = " + Progreso.Descubiertos + ", puntos = " + Progreso.Puntos);
        yield return Esperar(1.4f);

        Titulo("Interacciones con botones: rotar, zoom, color, sonido, ficha y acción");
        yield return Tocar("ControlR", 2.4f);
        Foto("13_rotando");
        yield return Tocar("ControlR", 0.4f);
        Comprobar("Progreso", "Una interacción nueva suma +10 pts (una sola vez)", Progreso.Puntos == 30, "puntos = " + Progreso.Puntos);
        yield return Tocar("ControlR", 0.4f);
        yield return Tocar("ControlR", 0.4f);
        Comprobar("Progreso", "Repetir la misma interacción ya no suma", Progreso.Puntos == 30, "puntos = " + Progreso.Puntos);
        PantallaCamara camara = FindAnyObjectByType<PantallaCamara>();
        ControlesModelo controles = Campo<ControlesModelo>(camara, "controles");
        yield return Tocar("ControlZ", 0.4f);
        yield return Deslizar(Campo<Slider>(controles, "deslizadorZoom"), 1.45f, 1.0f);
        Foto("14_zoom");
        yield return Tocar("ControlZ", 0.4f);
        yield return Tocar("ControlC", 0.7f);
        Foto("15_panel_color_con_candado");
        yield return Tocar("Muestra2", 1.0f);
        yield return Tocar("Muestra6", 0.5f, "error");
        Foto("16_oro_bloqueado");
        Comprobar("Easter egg", "El color dorado sigue con candado antes del 15/15", !Logros.Tiene(Logros.Oro), "logro oro = " + Logros.Tiene(Logros.Oro));
        yield return Esperar(1.0f);
        yield return Tocar("ControlC", 0.4f);
        yield return Tocar("ControlS", 1.2f);
        yield return Tocar("ControlS", 0.4f);
        yield return Tocar("Info", 1.0f);
        Foto("17_ficha");
        yield return Esperar(0.8f);
        yield return Tocar("Cerrar", 0.5f);
        yield return Tocar("Accion", 1.2f);
        Foto("18_abrir_puertas");
        float apertura = GiroDePuerta(PiezaAnimando("deportivo"));
        Comprobar("Acciones", "«Abrir puertas» abre las dos puertas del deportivo (clip de animación)", apertura > 55f,
            "puerta abierta = " + apertura.ToString("0") + "°");
        yield return Esperar(1.0f);

        Titulo("Easter egg 1: cinco toques al claxon del clásico");
        yield return Tocar("Simular", 1.2f, "encontrado");
        yield return Tocar("Info", 0.8f);
        yield return Tocar("Cerrar", 0.4f);
        for (int i = 0; i < 4; i++)
        {
            yield return Tocar("Accion", 0.35f, "claxon");
        }
        Comprobar("Easter egg", "Con 4 toques al claxon todavía no aparece", !Logros.Tiene(Logros.Claxon), "logro claxon = " + Logros.Tiene(Logros.Claxon));
        yield return Tocar("Accion", 0.9f, "claxon");
        Foto("19_claxon_despega");
        Comprobar("Easter egg", "El 5.º toque seguido desbloquea Claxon secreto", Logros.Tiene(Logros.Claxon), "logro claxon = " + Logros.Tiene(Logros.Claxon));
        yield return Esperar(2.6f);

        Titulo("Diez páginas, diez modelos con su acción");
        string[] fotosAccion = { null, null, "20_f1_arranca", "21_electrico_bateria", "22_v8_desarmado", "23_llanta_gira", "24_frenos", "25_suspension", "26_transmision", "27_turbo" };
        for (int modelo = 2; modelo < Revista.TotalTargets; modelo++)
        {
            yield return Tocar("Simular", 1.0f, "encontrado");
            yield return Tocar("Info", 0.7f);
            yield return Tocar("Cerrar", 0.35f);
            if (modelo == 8)
            {
                Comprobar("Logros", "Con 9 páginas todavía no hay Coleccionista", !Logros.Tiene(Logros.Coleccionista), "páginas = " + Progreso.Descubiertos);
            }
            yield return Tocar("Accion", 1.2f);
            Foto(fotosAccion[modelo]);
            if (modelo == 3)
            {
                Transform electrico = PiezaAnimando("electrico");
                bool bateriaVisible = electrico != null && electrico.Find("Bateria").gameObject.activeSelf;
                Comprobar("Acciones", "«Ver batería» levanta la carrocería y muestra la batería (clip de animación)", bateriaVisible,
                    "batería visible = " + bateriaVisible);
            }
            yield return Esperar(modelo == 4 || modelo == 2 ? 1.6f : 0.8f);
        }
        Comprobar("Logros", "El motor V8 desarmado da el logro Mecánico", Logros.Tiene(Logros.Mecanico), "logro mecánico = " + Logros.Tiene(Logros.Mecanico));
        Comprobar("Logros", "Las 10 páginas dan el logro Coleccionista", Progreso.Descubiertos == 10 && Logros.Tiene(Logros.Coleccionista), "páginas = " + Progreso.Descubiertos);
        Comprobar("Logros", "Las 10 fichas leídas dan el logro Curioso", Logros.FichasLeidas == 10 && Logros.Tiene(Logros.Curioso), "fichas = " + Logros.FichasLeidas);

        Titulo("Easter egg 2: la contraportada también es un marcador");
        MostrarCopa(camara);
        yield return Esperar(1.2f);
        Foto("28_copa_encontrada");
        Comprobar("Easter egg", "La contraportada da el logro Copa escondida y no cuenta como página", Logros.Tiene(Logros.Copa) && Progreso.Descubiertos == 10,
            "logro copa = " + Logros.Tiene(Logros.Copa) + ", páginas = " + Progreso.Descubiertos);
        yield return Esperar(0.8f);
        yield return Tocar("Accion", 1.3f);
        Foto("29_copa_levantada");
        yield return Esperar(1.8f);
        yield return Tocar("Regresar", 0.8f);

        Titulo("Barra de progreso en la portada de la revista");
        Foto("30_portada_10_de_10");
        yield return Esperar(1.0f);

        Titulo("Galería 3D: solo los modelos ya escaneados");
        yield return Tocar("BotonGaleria", 1.0f);
        Foto("31_galeria");
        yield return Esperar(0.8f);
        yield return Tocar("Tarjeta_motor_v8", 1.0f);
        yield return Tocar("ControlR", 2.0f);
        Foto("32_visor_v8");
        yield return Tocar("ControlR", 0.3f);
        yield return Tocar("Regresar", 0.6f);
        yield return Tocar("Regresar", 0.6f);

        Titulo("Tabla de logros a mitad del recorrido");
        yield return Tocar("BotonLogros", 1.4f);
        Foto("33_logros_parcial");
        yield return Desplazar(0f, 1.6f);
        Foto("34_logros_parcial_abajo");
        yield return Esperar(0.6f);
        yield return Tocar("Regresar", 0.6f);
        yield return Tocar("BotonContinuar", 1.4f);

        Titulo("Examen de 15 preguntas · primer intento");
        yield return Tocar("BotonExamen", 1.4f);
        Foto("35_examen_pregunta");
        int[] fallar = { 1, 4, 8, 11 };
        for (int i = 0; i < Revista.Preguntas.Length; i++)
        {
            Revista.Pregunta pregunta = Revista.Preguntas[i];
            bool mal = Array.IndexOf(fallar, i) >= 0;
            int opcion = mal ? (pregunta.correcta + 1) % pregunta.opciones.Length : pregunta.correcta;
            if (i == 3)
            {
                grabando = false;
            }
            yield return Esperar(i < 3 ? 1.0f : 0.1f);
            yield return Tocar("Opcion" + "ABC"[opcion], i < 3 ? 1.4f : 0.2f, mal ? "error" : "encontrado");
            if (i == 0)
            {
                Foto("36_examen_correcta");
            }
            if (i == 1)
            {
                Foto("37_examen_incorrecta");
            }
            yield return Tocar("Siguiente", i < 3 ? 0.6f : 0.4f);
        }
        grabando = true;
        yield return Esperar(0.6f);
        Foto("38_resultado_11_de_15");
        Comprobar("Examen", "11 de 15: 11 correctas, 4 incorrectas, 73 %", Progreso.ExamenCorrectas == 11 && Progreso.ExamenIncorrectas == 4 && Progreso.ExamenPorcentaje == 73,
            Progreso.ExamenCorrectas + " / " + Progreso.ExamenIncorrectas + " / " + Progreso.ExamenPorcentaje + " %");
        Comprobar("Examen", "Con 11 de 15 no se gana Piloto (se aprueba con 12)", !Logros.Tiene(Logros.Piloto), "logro piloto = " + Logros.Tiene(Logros.Piloto));
        yield return Esperar(2.0f);

        Titulo("Segundo intento: 15 de 15");
        yield return Tocar("Repetir examen", 0.8f);
        for (int i = 0; i < Revista.Preguntas.Length; i++)
        {
            if (i == 1)
            {
                grabando = false;
            }
            yield return Esperar(i < 1 ? 0.8f : 0.1f);
            yield return Tocar("Opcion" + "ABC"[Revista.Preguntas[i].correcta], i < 1 ? 1.0f : 0.2f, "encontrado");
            yield return Tocar("Siguiente", i < 1 ? 0.5f : 0.4f);
        }
        grabando = true;
        yield return Esperar(1.0f);
        Foto("39_resultado_perfecto");
        Comprobar("Examen", "15 de 15: 100 %, mejor 100 % y 2 intentos guardados", Progreso.ExamenCorrectas == 15 && Progreso.ExamenPorcentaje == 100 && Progreso.ExamenMejor == 100 && Progreso.ExamenIntentos == 2,
            Progreso.ExamenCorrectas + " correctas, " + Progreso.ExamenPorcentaje + " %, mejor " + Progreso.ExamenMejor + " %, intentos " + Progreso.ExamenIntentos);
        Comprobar("Logros", "Aprobar da Piloto y +50 pts una sola vez", Logros.Tiene(Logros.Piloto), "logro piloto = " + Logros.Tiene(Logros.Piloto) + ", puntos = " + Progreso.Puntos);
        Comprobar("Easter egg", "15 de 15 desbloquea Pintura de oro", Logros.Tiene(Logros.Oro), "logro oro = " + Logros.Tiene(Logros.Oro));
        yield return Esperar(3.6f);
        Foto("40_avisos_oro");
        yield return Esperar(1.0f);

        Titulo("Easter egg 3: la pintura de oro ya está abierta");
        yield return Tocar("VolverRevista", 1.4f);
        yield return Tocar("BotonEscanear", 1.0f);
        LimpiarMensajeCamara();
        yield return Tocar("Simular", 1.2f, "encontrado");
        yield return Tocar("ControlC", 0.7f);
        Foto("41_color_sin_candado");
        yield return Tocar("Muestra6", 1.2f);
        Foto("42_deportivo_dorado");
        yield return Tocar("ControlC", 0.3f);
        yield return Tocar("ControlR", 2.6f);
        yield return Tocar("ControlR", 0.3f);
        yield return Tocar("Regresar", 0.6f);

        Titulo("Tabla de logros completa: 8 de 8");
        yield return Tocar("BotonLogros", 1.4f);
        Foto("43_logros_completos");
        Comprobar("Logros", "Al final están los 8 logros", Logros.Ganados == 8, "logros = " + Logros.Ganados + "/" + Logros.Todos.Length);
        yield return Desplazar(0f, 1.8f);
        Foto("44_logros_completos_abajo");
        yield return Esperar(0.8f);
        yield return Tocar("Regresar", 0.6f);
        Foto("45_menu_final");

        Titulo("Créditos");
        yield return Tocar("BotonCreditos", 1.0f);
        Foto("46_creditos");
        yield return Desplazar(0f, 4.0f);
        Foto("47_creditos_abajo");
        yield return Esperar(0.8f);
        yield return Tocar("Regresar", 0.6f);

        Titulo("Salir");
        yield return Tocar("BotonSalir", 0.9f);
        Foto("48_dialogo_salir");
        yield return Tocar("Quedarme", 1.0f);
        Log("PUNTOS FINALES " + Progreso.Puntos);
    }

    // ------------------------------------------------------------------
    // Fase 2: se cerró la app (salió del Play Mode) y se vuelve a abrir.
    // ------------------------------------------------------------------

    private IEnumerator Reapertura()
    {
        grabando = false;
        float limite = Time.realtimeSinceStartup + 15f;
        while (BuscarBoton("BotonLogros") == null && Time.realtimeSinceStartup < limite)
        {
            yield return null;
        }
        yield return Esperar(0.8f);
        Foto("49_reabrir_menu");
        Comprobar("PlayerPrefs", "Al volver a abrir: saluda por nombre y va directo al menú", Usuario.NombreGuardado == "Fidel", "nombre = «" + Usuario.NombreGuardado + "»");
        Comprobar("PlayerPrefs", "Al volver a abrir: 10 páginas, 8 logros y examen guardados", Progreso.Descubiertos == 10 && Logros.Ganados == 8 && Progreso.ExamenMejor == 100,
            "páginas = " + Progreso.Descubiertos + ", logros = " + Logros.Ganados + ", mejor examen = " + Progreso.ExamenMejor + " %");
        Comprobar("PlayerPrefs", "Al volver a abrir: el volumen de la música sigue en 35 %", Mathf.Abs(Usuario.VolumenMusica - 0.35f) < 0.01f, "música = " + Usuario.VolumenMusica.ToString("0.00"));
        yield return Tocar("BotonLogros", 1.0f);
        Foto("50_reabrir_logros");
        yield return Tocar("Regresar", 0.6f);
        yield return Tocar("BotonNuevaExperiencia", 0.9f);
        yield return Tocar("Sí, empezar", 1.0f);
        Foto("51_nueva_experiencia_bienvenida");
        Comprobar("PlayerPrefs", "Iniciar nueva experiencia borra todo", !Usuario.TieneNombre && Progreso.Descubiertos == 0 && Logros.Ganados == 0 && !Progreso.TieneExamen && Progreso.Puntos == 0,
            "nombre = «" + Usuario.NombreGuardado + "», páginas = " + Progreso.Descubiertos + ", logros = " + Logros.Ganados + ", puntos = " + Progreso.Puntos);
        yield return Esperar(0.5f);
    }

    // ------------------------------------------------------------------
    // Acciones
    // ------------------------------------------------------------------

    // Espera en cuadros del video. Si no se graba, los cuadros pasan muy rápido y las transiciones de la app
    // (que usan tiempo real) no alcanzan a terminar: entonces también espera ese tiempo real.
    private IEnumerator Esperar(float segundos)
    {
        int cuadros = Mathf.Max(1, Mathf.RoundToInt(segundos * fps));
        float fin = Time.realtimeSinceStartup + (grabando ? 0f : segundos);
        for (int i = 0; i < cuadros || Time.realtimeSinceStartup < fin; i++)
        {
            yield return null;
        }
    }

    // Busca el botón por nombre, por el nombre de su grupo o por su texto, muestra el toque y llama a su onClick.
    private IEnumerator Tocar(string clave, float despues, string sonido = "clic")
    {
        Button boton = null;
        float limite = Time.realtimeSinceStartup + 4f;
        for (int intento = 0; boton == null && (intento < 20 || Time.realtimeSinceStartup < limite); intento++)
        {
            boton = BuscarBoton(clave);
            if (boton == null)
            {
                yield return null;
            }
        }
        if (boton == null)
        {
            Log("FALTA el botón «" + clave + "»");
            yield break;
        }
        MostrarToque((RectTransform)boton.transform);
        yield return Esperar(0.2f);
        Sonido("clic");
        if (sonido != "clic")
        {
            Sonido(sonido);
        }
        boton.onClick.Invoke();
        Log("toque " + clave);
        yield return Esperar(despues);
    }

    private IEnumerator Escribir(string texto)
    {
        TMP_InputField campo = FindObjectsByType<TMP_InputField>().FirstOrDefault(c => c.isActiveAndEnabled);
        if (campo == null)
        {
            Log("FALTA el campo de texto");
            yield break;
        }
        MostrarToque((RectTransform)campo.transform);
        yield return Esperar(0.3f);
        foreach (char letra in texto)
        {
            campo.text += letra;
            Sonido("clic");
            yield return Esperar(0.16f);
        }
    }

    private IEnumerator Deslizar(Slider deslizador, float hasta, float segundos)
    {
        if (deslizador == null)
        {
            Log("FALTA el deslizador");
            yield break;
        }
        MostrarToque(deslizador.handleRect != null ? deslizador.handleRect : (RectTransform)deslizador.transform);
        float desde = deslizador.value;
        int cuadros = Mathf.Max(1, Mathf.RoundToInt(segundos * fps));
        for (int i = 1; i <= cuadros; i++)
        {
            deslizador.value = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, (float)i / cuadros));
            yield return null;
        }
        yield return Esperar(0.3f);
    }

    // Recorre la lista de la pantalla visible (logros, créditos) como si se arrastrara con el dedo.
    private IEnumerator Desplazar(float hasta, float segundos)
    {
        ScrollRect lista = FindObjectsByType<ScrollRect>().FirstOrDefault(s => s.isActiveAndEnabled);
        if (lista == null)
        {
            Log("FALTA la lista para desplazar");
            yield break;
        }
        float desde = lista.verticalNormalizedPosition;
        int cuadros = Mathf.Max(1, Mathf.RoundToInt(segundos * fps));
        for (int i = 1; i <= cuadros; i++)
        {
            lista.verticalNormalizedPosition = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, (float)i / cuadros));
            yield return null;
        }
    }

    // La contraportada no está en el ciclo de «Simular página»: se muestra igual que si la cámara la viera.
    private void MostrarCopa(PantallaCamara camara)
    {
        var simulado = Campo<ControladorModelo>(camara, "modeloSimulado");
        Campo<ControlesModelo>(camara, "controles").Soltar();
        simulado.gameObject.SetActive(true);
        typeof(PantallaCamara).GetMethod("Mostrar", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(camara, new object[] { Revista.ModeloSecreto, simulado });
        Sonido("encontrado");
        Log("contraportada mostrada");
    }

    // En el editor no hay cámara (Vuforia se arranca sin webcam a propósito): se deja el texto que ve el lector.
    private void LimpiarMensajeCamara()
    {
        PantallaCamara camara = FindAnyObjectByType<PantallaCamara>();
        if (camara != null)
        {
            Campo<TMP_Text>(camara, "mensaje").text = "Apunta a una página\nde la revista";
        }
    }

    private Button BuscarBoton(string clave)
    {
        Transform raiz = null;
        if (Global.Dialogo != null && Global.Dialogo.Abierto)
        {
            raiz = Global.Dialogo.transform;
        }
        else if (Global.Ajustes != null && Global.Ajustes.Abierto)
        {
            raiz = Global.Ajustes.transform;
        }
        List<Button> botones = FindObjectsByType<Button>()
            .Where(b => b.isActiveAndEnabled && b.interactable && (raiz == null || b.transform.IsChildOf(raiz)) && Visible(b.transform))
            .ToList();
        return botones.FirstOrDefault(b => b.name == clave)
            ?? botones.FirstOrDefault(b => b.transform.parent != null && b.transform.parent.name == clave)
            ?? botones.FirstOrDefault(b => b.GetComponentsInChildren<TMP_Text>().Any(t => string.Equals(t.text.Trim(), clave, StringComparison.OrdinalIgnoreCase)))
            ?? botones.FirstOrDefault(b => b.GetComponentsInChildren<TMP_Text>().Any(t => t.text.Trim().StartsWith(clave, StringComparison.OrdinalIgnoreCase)));
    }

    private static bool Visible(Transform objeto)
    {
        foreach (CanvasGroup grupo in objeto.GetComponentsInParent<CanvasGroup>())
        {
            if (grupo.alpha < 0.5f)
            {
                return false;
            }
        }
        return true;
    }

    private static T Campo<T>(object dueno, string nombre) where T : class
    {
        if (dueno == null)
        {
            return null;
        }
        for (Type tipo = dueno.GetType(); tipo != null; tipo = tipo.BaseType)
        {
            FieldInfo campo = tipo.GetField(nombre, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (campo != null)
            {
                return campo.GetValue(dueno) as T;
            }
        }
        return null;
    }

    // ------------------------------------------------------------------
    // Registro
    // ------------------------------------------------------------------

    private void Titulo(string texto)
    {
        eventos.Add(cuadro + "\ttitulo\t" + texto);
        Log("== " + texto);
    }

    private void Sonido(string nombre)
    {
        if (grabando)
        {
            eventos.Add(cuadro + "\tsonido\t" + nombre);
        }
    }

    private void Foto(string nombre)
    {
        if (nombre != null)
        {
            fotoPendiente = nombre;
        }
    }

    // La pieza en pantalla que está reproduciendo su estado «Accion» del Animator.
    private static Transform PiezaAnimando(string id)
    {
        foreach (Animator animador in FindObjectsByType<Animator>())
        {
            if (animador.name.StartsWith(id) && animador.isActiveAndEnabled && animador.GetCurrentAnimatorStateInfo(0).IsName("Accion"))
            {
                return animador.transform;
            }
        }
        return null;
    }

    // Grados que giró la puerta izquierda respecto a como viene en el prefab.
    private static float GiroDePuerta(Transform deportivo)
    {
        if (deportivo == null)
        {
            return 0f;
        }
        Transform cerrada = Resources.Load<GameObject>("Modelos/deportivo").transform.Find("Pieza/PuertaIzq");
        return Quaternion.Angle(deportivo.Find("Pieza/PuertaIzq").localRotation, cerrada.localRotation);
    }

    private void Comprobar(string sistema, string prueba, bool ok, string obtenido)
    {
        pruebas.Add(sistema + "\t" + prueba + "\t" + (ok ? "OK" : "FALLA") + "\t" + obtenido);
        Log((ok ? "OK    " : "FALLA ") + prueba + " (" + obtenido + ")");
    }

    private void Log(string texto)
    {
        registro.AppendLine(texto);
        Debug.Log("[Demostracion] " + texto);
    }

    private void Terminar()
    {
        string sufijo = fase == 1 ? "" : "_reapertura";
        File.WriteAllText(Path.Combine(carpeta, "eventos" + sufijo + ".tsv"), string.Join("\n", eventos) + "\n");
        File.WriteAllText(Path.Combine(carpeta, "pruebas" + sufijo + ".tsv"), string.Join("\n", pruebas) + "\n");
        File.WriteAllText(Path.Combine(carpeta, "registro" + sufijo + ".txt"), registro.ToString());
        File.WriteAllText(Path.Combine(carpeta, "cuadros" + sufijo + ".txt"), cuadro + " cuadros a " + fps + " fps\n");
        Time.captureFramerate = 0;
        EditorApplication.isPlaying = false;
    }

    // ------------------------------------------------------------------
    // Captura: cada frame se dibuja la cámara activa con todos los lienzos en una textura de 1080×2340.
    // ------------------------------------------------------------------

    private void LateUpdate()
    {
        // Freno de seguridad: si Vuforia llegara a encenderse (y con él la webcam), se borra todo y se para.
        if (!abortado && VuforiaApplication.Instance != null && VuforiaApplication.Instance.IsInitialized)
        {
            Abortar();
            return;
        }
        Camera camara = PrepararLienzos();
        AnimarToque();
        VigilarAvisos();
        PantallaCamara pantallaCamara = FindAnyObjectByType<PantallaCamara>();
        if (pantallaCamara != null && Campo<TMP_Text>(pantallaCamara, "mensaje").text.StartsWith("No se pudo"))
        {
            LimpiarMensajeCamara();
        }
        if (abortado || camara == null || (!grabando && fotoPendiente == null))
        {
            return;
        }

        // Capa 3D (cámara de la escena) y capa de interfaz (cámara ortográfica propia, fondo transparente).
        Canvas.ForceUpdateCanvases();
        camara.Render();
        camaraUI.Render();
        Leer(render3D, lectura);
        Leer(renderUI, lecturaUI);
        var fondo = lectura.GetRawTextureData<Color32>();
        var frente = lecturaUI.GetRawTextureData<Color32>();
        for (int i = 0; i < fondo.Length; i++)
        {
            Color32 f = frente[i];
            if (f.a == 0)
            {
                continue;
            }
            Color32 b = fondo[i];
            int resto = 255 - f.a;
            fondo[i] = new Color32(
                (byte)Mathf.Min(255, f.r + b.r * resto / 255),
                (byte)Mathf.Min(255, f.g + b.g * resto / 255),
                (byte)Mathf.Min(255, f.b + b.b * resto / 255), 255);
        }
        if (grabando)
        {
            File.WriteAllBytes(Path.Combine(carpetaCuadros, "f_" + cuadro.ToString("D6") + ".jpg"), lectura.EncodeToJPG(90));
            cuadro++;
        }
        if (fotoPendiente != null)
        {
            File.WriteAllBytes(Path.Combine(carpetaFotos, fotoPendiente + ".png"), lectura.EncodeToPNG());
            fotoPendiente = null;
        }
    }

    private static void Leer(RenderTexture origen, Texture2D destino)
    {
        RenderTexture.active = origen;
        destino.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
        destino.Apply(false);
        RenderTexture.active = null;
    }

    private void Abortar()
    {
        abortado = true;
        grabando = false;
        fotoPendiente = null;
        Log("ERROR: Vuforia se encendió; se borran cuadros y fotos.");
        foreach (string sub in new[] { carpetaCuadros, carpetaFotos })
        {
            if (Directory.Exists(sub))
            {
                Directory.Delete(sub, true);
            }
        }
        File.WriteAllText(Path.Combine(carpeta, "registro_abortado.txt"), registro.ToString());
        EditorApplication.isPlaying = false;
    }

    private Camera PrepararLienzos()
    {
        Camera elegida = null;
        foreach (Camera c in Camera.allCameras)
        {
            if (c != camaraUI && (elegida == null || c.depth > elegida.depth))
            {
                elegida = c;
            }
        }
        if (elegida == null)
        {
            return null;
        }
        elegida.targetTexture = render3D;
        foreach (Canvas lienzo in FindObjectsByType<Canvas>())
        {
            if (!lienzo.isRootCanvas)
            {
                continue;
            }
            lienzo.renderMode = RenderMode.ScreenSpaceCamera;
            lienzo.worldCamera = camaraUI;
            lienzo.planeDistance = lienzo == lienzoToque ? 9f : lienzo.transform.root.name == "Global" ? 9.5f : 10f;
        }
        foreach (AreaSegura area in FindObjectsByType<AreaSegura>())
        {
            area.enabled = false;
            var rect = (RectTransform)area.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        return elegida;
    }

    private void VigilarAvisos()
    {
        if (AvisoPuntos.Instancia == null)
        {
            return;
        }
        if (grupoAviso == null || grupoAviso.gameObject != AvisoPuntos.Instancia.gameObject)
        {
            grupoAviso = AvisoPuntos.Instancia.GetComponent<CanvasGroup>();
            alfaAvisoAnterior = grupoAviso.alpha;
        }
        if (alfaAvisoAnterior < 0.01f && grupoAviso.alpha >= 0.01f)
        {
            Sonido("logro");
        }
        alfaAvisoAnterior = grupoAviso.alpha;
    }

    // ------------------------------------------------------------------
    // Círculo que marca dónde «toca el dedo» en el video.
    // ------------------------------------------------------------------

    // Cámara ortográfica lejos de la escena que solo ve los lienzos, con fondo transparente.
    private void CrearCamaraUI()
    {
        var objeto = new GameObject("CamaraUI");
        objeto.transform.SetParent(transform, false);
        objeto.transform.position = new Vector3(0f, 5000f, 0f);
        camaraUI = objeto.AddComponent<Camera>();
        camaraUI.orthographic = true;
        camaraUI.clearFlags = CameraClearFlags.SolidColor;
        camaraUI.backgroundColor = new Color(0f, 0f, 0f, 0f);
        camaraUI.nearClipPlane = 0.01f;
        camaraUI.farClipPlane = 100f;
        camaraUI.allowHDR = false;
        camaraUI.allowMSAA = false;
        camaraUI.depth = -100f;
        camaraUI.targetTexture = renderUI;
    }

    private void CrearToque()
    {
        var objeto = new GameObject("LienzoToque", typeof(RectTransform));
        DontDestroyOnLoad(objeto);
        objeto.transform.SetParent(transform, false);
        lienzoToque = objeto.AddComponent<Canvas>();
        lienzoToque.renderMode = RenderMode.ScreenSpaceCamera;
        lienzoToque.sortingOrder = 32000;
        var escalador = objeto.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(ancho, alto);
        escalador.matchWidthOrHeight = 0f;

        var circulo = new GameObject("Toque", typeof(RectTransform));
        circulo.transform.SetParent(objeto.transform, false);
        toque = (RectTransform)circulo.transform;
        toque.sizeDelta = new Vector2(150f, 150f);
        var imagen = circulo.AddComponent<Image>();
        imagen.sprite = Anillo();
        imagen.raycastTarget = false;
        grupoToque = circulo.AddComponent<CanvasGroup>();
        grupoToque.alpha = 0f;
    }

    private static Sprite Anillo()
    {
        const int lado = 128;
        var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(lado / 2f, lado / 2f)) / (lado / 2f);
                float relleno = Mathf.Clamp01((0.92f - d) * 30f) * 0.38f;
                float borde = Mathf.Clamp01(1f - Mathf.Abs(d - 0.88f) * 22f);
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Max(relleno, borde * 0.95f)));
            }
        }
        textura.Apply();
        return Sprite.Create(textura, new Rect(0, 0, lado, lado), new Vector2(0.5f, 0.5f));
    }

    private void MostrarToque(RectTransform objetivo)
    {
        Camera camara = lienzoToque.worldCamera;
        if (camara == null)
        {
            return;
        }
        Vector3 centro = objetivo.TransformPoint(objetivo.rect.center);
        Vector2 pantalla = RectTransformUtility.WorldToScreenPoint(camara, centro);
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)lienzoToque.transform, pantalla, camara, out Vector2 local);
        toque.anchoredPosition = local;
        vidaToque = 0;
    }

    private void AnimarToque()
    {
        if (vidaToque < 0)
        {
            return;
        }
        const int duracion = 16;
        float t = (float)vidaToque / duracion;
        grupoToque.alpha = t < 0.35f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.35f) / 0.65f);
        toque.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.15f, t);
        vidaToque++;
        if (vidaToque > duracion)
        {
            vidaToque = -1;
            grupoToque.alpha = 0f;
        }
    }
}
#endif
