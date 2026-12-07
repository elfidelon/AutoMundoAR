using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

// Piezas para armar la interfaz. Todas las medidas son del lienzo de 1080 de ancho.
// Barra superior de cada pantalla: regresar, título, puntos y el engrane de la Configuración.
public static partial class ConstructorAutoMundo
{
    private static readonly Color marino = ColorHex("0B2A5E");
    private static readonly Color nocturno = ColorHex("071B3F");
    private static readonly Color azul = ColorHex("1F4E9C");
    private static readonly Color azulClaro = ColorHex("3B6DB8");
    private static readonly Color hielo = ColorHex("E8EEF8");
    private static readonly Color ambar = ColorHex("F5C211");
    private static readonly Color oro = ColorHex("D9A21B");
    private static readonly Color rojo = ColorHex("D8352A");
    private static readonly Color verde = ColorHex("1FA971");
    private static readonly Color tinta = ColorHex("10203F");
    private static readonly Color gris = ColorHex("5B6B88");
    private static readonly Color ventana = ColorHex("A6B5C6");
    private static readonly Color linea = ColorHex("DCE4F0");

    private const float margen = 56f;

    private enum Estilo { Principal, Contorno, Claro }

    private static Navegador navegador;
    private static TMP_FontAsset titular;
    private static TMP_FontAsset regular;
    private static TMP_FontAsset media;
    private static TMP_FontAsset fuerte;
    private static Dictionary<string, Sprite> sprites;

    private static void CargarRecursos()
    {
        titular = Cargar<TMP_FontAsset>("Fuentes/BarlowCondensed-BoldItalic SDF.asset");
        regular = Cargar<TMP_FontAsset>("Fuentes/Barlow-Regular SDF.asset");
        media = Cargar<TMP_FontAsset>("Fuentes/Barlow-Medium SDF.asset");
        fuerte = Cargar<TMP_FontAsset>("Fuentes/Barlow-SemiBold SDF.asset");
        sprites = AssetDatabase.FindAssets("t:Sprite", new[] { raiz + "Sprites" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<Sprite>)
            .Where(sprite => sprite != null)
            .ToDictionary(sprite => sprite.name);
    }

    // ---------- Posición ----------

    private static RectTransform Nuevo(string nombre, Transform padre)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        return rect;
    }

    private static void Colocar(RectTransform rect, Vector2 ancla, Vector2 posicion, Vector2 tamano)
    {
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.pivot = ancla;
        rect.sizeDelta = tamano;
        rect.anchoredPosition = posicion;
    }

    // y se mide hacia abajo desde el borde superior del padre.
    private static void Arriba(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Colocar(rect, new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(ancho, alto));
    }

    private static void ArribaDerecha(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Colocar(rect, new Vector2(1f, 1f), new Vector2(-x, -y), new Vector2(ancho, alto));
    }

    private static void Abajo(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Colocar(rect, new Vector2(0f, 0f), new Vector2(x, y), new Vector2(ancho, alto));
    }

    private static void AbajoDerecha(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Colocar(rect, new Vector2(1f, 0f), new Vector2(-x, y), new Vector2(ancho, alto));
    }

    private static void Centro(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Colocar(rect, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(ancho, alto));
    }

    // Franja a todo lo ancho, medida desde arriba.
    private static void FranjaArriba(RectTransform rect, float izquierda, float derecha, float y, float alto)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(izquierda, -y - alto);
        rect.offsetMax = new Vector2(-derecha, -y);
    }

    // Franja a todo lo ancho, medida desde abajo.
    private static void FranjaAbajo(RectTransform rect, float izquierda, float derecha, float y, float alto)
    {
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(izquierda, y);
        rect.offsetMax = new Vector2(-derecha, y + alto);
    }

    private static void Estirar(RectTransform rect, float izquierda = 0f, float derecha = 0f, float abajo = 0f, float arriba = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(izquierda, abajo);
        rect.offsetMax = new Vector2(-derecha, -arriba);
    }

    // ---------- Piezas ----------

    private static Image Imagen(RectTransform rect, string sprite, Color color)
    {
        var imagen = rect.gameObject.AddComponent<Image>();
        imagen.sprite = sprites[sprite];
        imagen.color = color;
        imagen.raycastTarget = false;
        imagen.type = sprite.StartsWith("ui_") && sprites[sprite].border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
        imagen.preserveAspect = imagen.type == Image.Type.Simple;
        return imagen;
    }

    private static Image Plano(RectTransform rect, Color color)
    {
        var imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        return imagen;
    }

    private static Image Icono(Transform padre, string sprite, Color color, float x, float tamano)
    {
        RectTransform rect = Nuevo(sprite, padre);
        Colocar(rect, new Vector2(0f, 0.5f), new Vector2(x, 0f), Vector2.one * tamano);
        rect.pivot = new Vector2(0f, 0.5f);
        return Imagen(rect, sprite, color);
    }

    private static TextMeshProUGUI Texto(RectTransform rect, string contenido, TMP_FontAsset fuente, float tamano, Color color,
        TextAlignmentOptions alineacion = TextAlignmentOptions.Left)
    {
        var texto = rect.gameObject.AddComponent<TextMeshProUGUI>();
        texto.text = contenido;
        texto.font = fuente;
        texto.fontSize = tamano;
        texto.color = color;
        texto.alignment = alineacion;
        texto.textWrappingMode = TextWrappingModes.Normal;
        texto.overflowMode = TextOverflowModes.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    private static Button Boton(RectTransform rect, Image fondo)
    {
        fondo.raycastTarget = true;
        var boton = rect.gameObject.AddComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.None;
        var navegacion = boton.navigation;
        navegacion.mode = Navigation.Mode.None;
        boton.navigation = navegacion;
        rect.gameObject.AddComponent<BotonVivo>();
        return boton;
    }

    private static Button BotonGrande(Transform padre, string nombre, string etiqueta, string icono, Estilo estilo)
    {
        RectTransform rect = Nuevo(nombre, padre);
        Color fondo = estilo == Estilo.Principal ? azul : estilo == Estilo.Contorno ? hielo : Color.white;
        Color tintaBoton = estilo == Estilo.Principal ? Color.white : marino;
        Button boton = Boton(rect, Imagen(rect, "ui_r40", fondo));
        if (estilo == Estilo.Contorno)
        {
            RectTransform contorno = Nuevo("Contorno", rect);
            Estirar(contorno);
            Imagen(contorno, "ui_r40_contorno", azul);
        }
        Icono(rect, icono, tintaBoton, 40f, 64f);
        RectTransform texto = Nuevo("Etiqueta", rect);
        Estirar(texto, 136f, 100f);
        Texto(texto, etiqueta, fuerte, 46f, tintaBoton);
        if (estilo != Estilo.Principal)
        {
            RectTransform flecha = Nuevo("Flecha", rect);
            Colocar(flecha, new Vector2(1f, 0.5f), new Vector2(-40f, 0f), Vector2.one * 54f);
            Imagen(flecha, "ic_flecha", tintaBoton);
        }
        return boton;
    }

    private static Barra CrearBarra(RectTransform rect, Color relleno, Color fondo)
    {
        Imagen(rect, "ui_pildora", fondo);
        RectTransform barra = Nuevo("Relleno", rect);
        barra.anchorMin = Vector2.zero;
        barra.anchorMax = new Vector2(0.6f, 1f);
        barra.offsetMin = Vector2.zero;
        barra.offsetMax = Vector2.zero;
        Imagen(barra, "ui_pildora", relleno);
        var componente = rect.gameObject.AddComponent<Barra>();
        Asignar(componente, "relleno", barra);
        return componente;
    }

    // A la izquierda del engrane: x es la distancia desde el borde derecho.
    private static void PastillaPuntos(Transform padre, float x)
    {
        RectTransform rect = Nuevo("Puntos", padre);
        ArribaDerecha(rect, x, 20f, 224f, 84f);
        Imagen(rect, "ui_pildora", ambar);
        Icono(rect, "ic_estrella", marino, 18f, 44f);
        RectTransform etiqueta = Nuevo("Etiqueta", rect);
        Estirar(etiqueta, 66f, 22f);
        var contador = rect.gameObject.AddComponent<ContadorPuntos>();
        Asignar(contador, "etiqueta", Texto(etiqueta, "0 pts", fuerte, 34f, nocturno, TextAlignmentOptions.Right));
    }

    private static void BarraSuperior(Transform padre, string titulo, bool oscuro)
    {
        Color tintaBarra = oscuro ? Color.white : marino;
        RectTransform regresar = Nuevo("Regresar", padre);
        Arriba(regresar, margen, 10f, 104f, 104f);
        Button boton = Boton(regresar, Imagen(regresar, "ui_circulo", oscuro ? marino : hielo));
        RectTransform flecha = Nuevo("Flecha", regresar);
        Centro(flecha, 0f, 0f, 64f, 64f);
        Imagen(flecha, "ic_regresar", tintaBarra);
        UnityEventTools.AddPersistentListener(boton.onClick, navegador.Regresar);

        RectTransform etiqueta = Nuevo("Titulo", padre);
        FranjaArriba(etiqueta, 192f, 420f, 10f, 104f);
        Ajustar(Texto(etiqueta, titulo, titular, 64f, tintaBarra), 40f);
        BotonAjustes(padre, oscuro);
        PastillaPuntos(padre, margen + 124f);
    }

    private static RectTransform Area(Transform padre)
    {
        RectTransform area = Nuevo("AreaSegura", padre);
        Estirar(area);
        area.gameObject.AddComponent<AreaSegura>();
        return area;
    }

    private static T NuevaPantalla<T>(string nombre, Transform padre) where T : Pantalla
    {
        RectTransform rect = Nuevo(nombre, padre);
        Estirar(rect);
        rect.gameObject.AddComponent<CanvasGroup>();
        return rect.gameObject.AddComponent<T>();
    }

    // ---------- Datos ----------

    private static void Asignar(Object objeto, string campo, Object valor)
    {
        var serializado = new SerializedObject(objeto);
        serializado.FindProperty(campo).objectReferenceValue = valor;
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarEntero(Object objeto, string campo, int valor)
    {
        var serializado = new SerializedObject(objeto);
        serializado.FindProperty(campo).intValue = valor;
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarColor(Object objeto, string campo, Color valor)
    {
        var serializado = new SerializedObject(objeto);
        serializado.FindProperty(campo).colorValue = valor;
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarLista(Object objeto, string campo, IList<Object> valores)
    {
        var serializado = new SerializedObject(objeto);
        SerializedProperty lista = serializado.FindProperty(campo);
        lista.arraySize = valores.Count;
        for (int i = 0; i < valores.Count; i++)
        {
            lista.GetArrayElementAtIndex(i).objectReferenceValue = valores[i];
        }
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AsignarColores(Object objeto, string campo, Color[] valores)
    {
        var serializado = new SerializedObject(objeto);
        SerializedProperty lista = serializado.FindProperty(campo);
        lista.arraySize = valores.Length;
        for (int i = 0; i < valores.Length; i++)
        {
            lista.GetArrayElementAtIndex(i).colorValue = valores[i];
        }
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T Cargar<T>(string ruta) where T : Object
    {
        var recurso = AssetDatabase.LoadAssetAtPath<T>(raiz + ruta);
        if (recurso == null)
        {
            throw new System.IO.FileNotFoundException("No existe " + raiz + ruta);
        }
        return recurso;
    }

    private static Color ColorHex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }
}
