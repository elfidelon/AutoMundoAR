using TMPro;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

// Ventanas de Global: Configuración (engrane), diálogo de sí o no y fundido entre escenas.
public static partial class ConstructorAutoMundo
{
    // ---------- Configuración ----------

    private static PanelAjustes ConstruirAjustes(Transform lienzo)
    {
        const float alto = 1460f;
        RectTransform rect = Nuevo("Configuracion", lienzo);
        Estirar(rect);
        rect.gameObject.AddComponent<CanvasGroup>();
        var panel = rect.gameObject.AddComponent<PanelAjustes>();

        RectTransform velo = Nuevo("Velo", rect);
        Estirar(velo);
        Button tocarFuera = Boton(velo, Plano(velo, Alfa(nocturno, 0.6f)));
        Object.DestroyImmediate(velo.GetComponent<BotonVivo>());

        RectTransform tarjeta = Nuevo("Tarjeta", rect);
        Centro(tarjeta, 0f, 0f, 1080f - 2f * 40f, alto);
        Imagen(tarjeta, "ui_r40", Color.white).raycastTarget = true;

        RectTransform icono = Nuevo("Icono", tarjeta);
        Arriba(icono, margen, 56f, 84f, 84f);
        Imagen(icono, Clave("ic_configuracion", "ic_reiniciar"), azul);
        RectTransform titulo = Nuevo("Titulo", tarjeta);
        FranjaArriba(titulo, margen + 108f, 160f, 44f, 108f);
        Texto(titulo, "CONFIGURACIÓN", titular, 84f, marino);
        RectTransform cerrar = Nuevo("Cerrar", tarjeta);
        ArribaDerecha(cerrar, 28f, 40f, 112f, 112f);
        Button botonCerrar = Boton(cerrar, Plano(cerrar, Color.clear));
        RectTransform iconoCerrar = Nuevo("Icono", cerrar);
        Centro(iconoCerrar, 0f, 0f, 64f, 64f);
        Imagen(iconoCerrar, "ic_cerrar", marino);

        // Perfil.
        RectTransform etiquetaNombre = Nuevo("EtiquetaPerfil", tarjeta);
        FranjaArriba(etiquetaNombre, margen, margen, 184f, 48f);
        Texto(etiquetaNombre, "TU PERFIL", fuerte, 34f, gris);
        TMP_InputField campo = CampoTexto(tarjeta, "CampoNombre", "Escribe tu nombre", hielo);
        FranjaArriba((RectTransform)campo.transform, margen, margen, 240f, 140f);
        RectTransform ayuda = Nuevo("Ayuda", tarjeta);
        FranjaArriba(ayuda, margen, margen, 392f, 48f);
        var textoAyuda = Texto(ayuda, "Así te saludamos en la app.", regular, 34f, gris);

        Regla(tarjeta, 470f);

        // Música: interruptor y volumen.
        Icono(Franja(tarjeta, "FilaMusica", 510f, 96f), Clave("ic_musica", "ic_sonido"), marino, margen, 64f);
        RectTransform nombreMusica = Nuevo("NombreMusica", tarjeta);
        FranjaArriba(nombreMusica, margen + 92f, 300f, 506f, 60f);
        Texto(nombreMusica, "Música", fuerte, 48f, marino);
        RectTransform estado = Nuevo("EstadoMusica", tarjeta);
        FranjaArriba(estado, margen + 92f, 300f, 562f, 44f);
        var textoEstado = Texto(estado, "Encendida", regular, 34f, gris);
        RectTransform interruptor = Nuevo("Interruptor", tarjeta);
        ArribaDerecha(interruptor, margen, 516f, 176f, 88f);
        Image fondoInterruptor = Imagen(interruptor, "ui_pildora", verde);
        Button botonInterruptor = Boton(interruptor, fondoInterruptor);
        RectTransform perilla = Nuevo("Perilla", interruptor);
        Centro(perilla, 44f, 0f, 72f, 72f);
        Imagen(perilla, "ui_circulo", Color.white);

        RectTransform filaMusica = Nuevo("VolumenMusica", tarjeta);
        FranjaArriba(filaMusica, margen, margen, 640f, 110f);
        var grupoMusica = filaMusica.gameObject.AddComponent<CanvasGroup>();
        Slider deslizadorMusica = Deslizador(filaMusica, "Volumen de la música", out TMP_Text valorMusica);

        Regla(tarjeta, 790f);

        // Efectos.
        Icono(Franja(tarjeta, "FilaEfectos", 830f, 96f), Clave("ic_efectos", "ic_sonido"), marino, margen, 64f);
        RectTransform nombreEfectos = Nuevo("NombreEfectos", tarjeta);
        FranjaArriba(nombreEfectos, margen + 92f, margen, 826f, 60f);
        Texto(nombreEfectos, "Efectos de sonido", fuerte, 48f, marino);
        RectTransform notaEfectos = Nuevo("NotaEfectos", tarjeta);
        FranjaArriba(notaEfectos, margen + 92f, margen, 882f, 44f);
        Texto(notaEfectos, "Botones, logros, claxon y motor.", regular, 34f, gris);
        RectTransform filaEfectos = Nuevo("VolumenEfectos", tarjeta);
        FranjaArriba(filaEfectos, margen, margen, 960f, 110f);
        Slider deslizadorEfectos = Deslizador(filaEfectos, "Volumen de los efectos", out TMP_Text valorEfectos);

        Button listo = BotonGrande(tarjeta, "Listo", "Listo", "ic_check", Estilo.Principal);
        FranjaAbajo((RectTransform)listo.transform, margen, margen, 132f, 160f);
        RectTransform version = Nuevo("Version", tarjeta);
        FranjaAbajo(version, margen, margen, 48f, 50f);
        var textoVersion = Texto(version, "AutoMundo AR", regular, 32f, gris, TextAlignmentOptions.Center);

        UnityEventTools.AddPersistentListener(tocarFuera.onClick, panel.Cerrar);
        UnityEventTools.AddPersistentListener(botonCerrar.onClick, panel.Cerrar);
        UnityEventTools.AddPersistentListener(listo.onClick, panel.Cerrar);
        UnityEventTools.AddPersistentListener(botonInterruptor.onClick, panel.AlternarMusica);
        UnityEventTools.AddPersistentListener(deslizadorMusica.onValueChanged, panel.CambiarVolumenMusica);
        UnityEventTools.AddPersistentListener(deslizadorEfectos.onValueChanged, panel.CambiarVolumenEfectos);
        UnityEventTools.AddPersistentListener(campo.onEndEdit, panel.GuardarNombre);

        Asignar(panel, "tarjeta", tarjeta);
        Asignar(panel, "campoNombre", campo);
        Asignar(panel, "ayudaNombre", textoAyuda);
        Asignar(panel, "deslizadorMusica", deslizadorMusica);
        Asignar(panel, "deslizadorEfectos", deslizadorEfectos);
        Asignar(panel, "valorMusica", valorMusica);
        Asignar(panel, "valorEfectos", valorEfectos);
        Asignar(panel, "fondoInterruptor", fondoInterruptor);
        Asignar(panel, "perilla", perilla);
        Asignar(panel, "estadoMusica", textoEstado);
        Asignar(panel, "filaVolumenMusica", grupoMusica);
        Asignar(panel, "version", textoVersion);
        rect.gameObject.SetActive(false);
        return panel;
    }

    // Deslizador de volumen de 0 a 1 con su porcentaje a la derecha.
    private static Slider Deslizador(RectTransform fila, string nombre, out TMP_Text valor)
    {
        RectTransform rectDeslizador = Nuevo("Deslizador", fila);
        Estirar(rectDeslizador, 0f, 170f, 0f, 0f);
        Slider deslizador = CrearDeslizador(rectDeslizador, 0f, 1f, 0.6f);
        deslizador.name = nombre;
        RectTransform porcentaje = Nuevo("Valor", fila);
        AbajoDerecha(porcentaje, 0f, 0f, 150f, 110f);
        valor = Texto(porcentaje, "60 %", fuerte, 44f, marino, TextAlignmentOptions.Right);
        return deslizador;
    }

    private static RectTransform Franja(RectTransform padre, string nombre, float y, float alto)
    {
        RectTransform rect = Nuevo(nombre, padre);
        FranjaArriba(rect, 0f, 0f, y, alto);
        return rect;
    }

    private static void Regla(RectTransform padre, float y)
    {
        RectTransform regla = Nuevo("Regla", padre);
        FranjaArriba(regla, margen, margen, y, 2f);
        Plano(regla, linea);
    }

    // ---------- Diálogo de sí o no ----------

    private static Dialogo ConstruirDialogo(Transform lienzo)
    {
        RectTransform rect = Nuevo("Dialogo", lienzo);
        Estirar(rect);
        rect.gameObject.AddComponent<CanvasGroup>();
        var dialogo = rect.gameObject.AddComponent<Dialogo>();

        RectTransform velo = Nuevo("Velo", rect);
        Estirar(velo);
        Button tocarFuera = Boton(velo, Plano(velo, Alfa(nocturno, 0.6f)));
        Object.DestroyImmediate(velo.GetComponent<BotonVivo>());

        RectTransform tarjeta = Nuevo("Tarjeta", rect);
        Centro(tarjeta, 0f, 0f, 1080f - 2f * 40f, 800f);
        Imagen(tarjeta, "ui_r40", Color.white).raycastTarget = true;
        RectTransform cortes = Nuevo("Cortes", tarjeta);
        ArribaDerecha(cortes, margen, 56f, 150f, 80f);
        Imagen(cortes, "ui_cortes", ambar);

        RectTransform titulo = Nuevo("Titulo", tarjeta);
        FranjaArriba(titulo, margen, 220f, 48f, 110f);
        var textoTitulo = Ajustar(Texto(titulo, "¿EMPEZAR DE CERO?", titular, 80f, marino), 52f);
        RectTransform texto = Nuevo("Texto", tarjeta);
        FranjaArriba(texto, margen, margen, 176f, 220f);
        var textoCuerpo = Texto(texto, "Se borrará todo lo guardado.", regular, 42f, tinta, TextAlignmentOptions.TopLeft);

        Button aceptar = BotonGrande(tarjeta, "Aceptar", "Sí, empezar", "ic_check", Estilo.Principal);
        FranjaAbajo((RectTransform)aceptar.transform, margen, margen, 216f, 160f);
        Button cancelar = BotonGrande(tarjeta, "Cancelar", "Cancelar", "ic_cerrar", Estilo.Contorno);
        FranjaAbajo((RectTransform)cancelar.transform, margen, margen, 40f, 152f);

        UnityEventTools.AddPersistentListener(tocarFuera.onClick, dialogo.Cancelar);
        UnityEventTools.AddPersistentListener(aceptar.onClick, dialogo.Aceptar);
        UnityEventTools.AddPersistentListener(cancelar.onClick, dialogo.Cancelar);
        Asignar(dialogo, "tarjeta", tarjeta);
        Asignar(dialogo, "titulo", textoTitulo);
        Asignar(dialogo, "texto", textoCuerpo);
        Asignar(dialogo, "etiquetaAceptar", aceptar.transform.Find("Etiqueta").GetComponent<TMP_Text>());
        Asignar(dialogo, "etiquetaCancelar", cancelar.transform.Find("Etiqueta").GetComponent<TMP_Text>());
        rect.gameObject.SetActive(false);
        return dialogo;
    }

    // ---------- Fundido entre escenas ----------

    private static CanvasGroup ConstruirFundido(Transform lienzo)
    {
        RectTransform rect = Nuevo("Fundido", lienzo);
        Estirar(rect);
        Plano(rect, nocturno).raycastTarget = true;
        RectTransform logo = Nuevo("Logo", rect);
        Centro(logo, 0f, 0f, 620f, AltoDe("logo_blanco", 620f));
        Imagen(logo, "logo_blanco", Color.white);
        var grupo = rect.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = false;
        return grupo;
    }

    // ---------- Engrane ----------

    // Botón redondo de la Configuración, arriba a la derecha de cada pantalla.
    private static void BotonAjustes(Transform padre, bool oscuro)
    {
        RectTransform rect = Nuevo("Configuracion", padre);
        ArribaDerecha(rect, margen, 10f, 104f, 104f);
        Button boton = Boton(rect, Imagen(rect, "ui_circulo", oscuro ? marino : hielo));
        RectTransform icono = Nuevo("Icono", rect);
        Centro(icono, 0f, 0f, 64f, 64f);
        Imagen(icono, Clave("ic_configuracion", "ic_reiniciar"), oscuro ? Color.white : marino);
        var abrir = rect.gameObject.AddComponent<AbrirAjustes>();
        UnityEventTools.AddPersistentListener(boton.onClick, abrir.Abrir);
    }
}
