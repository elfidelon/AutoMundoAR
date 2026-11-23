// Contenido de la revista: las 10 páginas con target, su modelo y las 15 preguntas del examen.
public static class Revista
{
    public const int TotalTargets = 10;
    public const int MinimoAprobar = 12;
    public const int PuntosTarget = 20;
    public const int PuntosInteraccion = 10;
    public const int PuntosAprobar = 50;
    public const int SinPista = -1;

    // Los prefabs de Blendkit se comparten entre cámara, simulación y galería.
    // Los contenidos que aún no tienen recurso conservan su aviso provisional.
    public static bool ModeloProvisional(int modelo)
    {
        return modelo != 0 && (modelo < 0 || modelo >= Modelos.Length ||
            UnityEngine.Resources.Load<UnityEngine.GameObject>("Modelos/" + Modelos[modelo].id) == null);
    }

    public class Dato
    {
        public string valor;
        public string etiqueta;

        public Dato(string valor, string etiqueta)
        {
            this.valor = valor;
            this.etiqueta = etiqueta;
        }
    }

    public class Modelo
    {
        public string id;
        public string nombre;
        public string pagina;
        public string datoCorto;
        public string accion;
        public string texto;
        public Dato[] datos;
    }

    public class Pregunta
    {
        public string tipo;
        public string texto;
        public string explicacion;
        public string[] opciones;
        public int correcta;
        public int modelo;
    }

    public static readonly Modelo[] Modelos =
    {
        new Modelo
        {
            id = "deportivo", nombre = "Auto deportivo", pagina = "Deportivos", datoCorto = "450 hp", accion = "Abrir puertas",
            texto = "Motor potente y carrocería baja para pegarse al piso.",
            datos = new[] { new Dato("450", "hp"), new Dato("3.8 s", "0 a 100"), new Dato("310", "km/h") }
        },
        new Modelo
        {
            id = "clasico", nombre = "Auto clásico", pagina = "Clásicos", datoCorto = "Años 60", accion = "Tocar claxon",
            texto = "Cromo, faros redondos y líneas largas: así eran las calles en los años 60.",
            datos = new[] { new Dato("180", "hp"), new Dato("9.5 s", "0 a 100"), new Dato("190", "km/h") }
        },
        new Modelo
        {
            id = "f1", nombre = "Fórmula 1", pagina = "Carreras", datoCorto = "1000 hp", accion = "Arrancar",
            texto = "Alerones y piso lo empujan contra la pista: a más velocidad, más agarre.",
            datos = new[] { new Dato("1000", "hp"), new Dato("2.6 s", "0 a 100"), new Dato("350", "km/h") }
        },
        new Modelo
        {
            id = "electrico", nombre = "Auto eléctrico", pagina = "El futuro", datoCorto = "500 km", accion = "Ver batería",
            texto = "No usa gasolina: una batería en el piso alimenta sus motores.",
            datos = new[] { new Dato("300", "hp"), new Dato("5.0 s", "0 a 100"), new Dato("500", "km") }
        },
        new Modelo
        {
            id = "v8", nombre = "Motor V8", pagina = "Bajo el cofre", datoCorto = "8 cilindros", accion = "Desarmar",
            texto = "Ocho cilindros en V empujan el cigüeñal. Desármalo y toca cada pieza.",
            datos = new[] { new Dato("8", "cilindros"), new Dato("5.0 L", "cilindrada"), new Dato("450", "hp") }
        },
        new Modelo
        {
            id = "llantas", nombre = "Llanta y rin", pagina = "Llantas", datoCorto = "225/45 R18", accion = "Girar llanta",
            texto = "La banda toca el piso, el costado se deforma y el rin sostiene todo el conjunto.",
            datos = new[] { new Dato("18", "pulgadas"), new Dato("225", "mm de ancho"), new Dato("45", "perfil") }
        },
        new Modelo
        {
            id = "frenos", nombre = "Freno de disco", pagina = "Frenos", datoCorto = "Disco ventilado", accion = "Ver el frenado",
            texto = "La pinza aprieta las pastillas contra el disco: el movimiento se vuelve calor.",
            datos = new[] { new Dato("Disco", "ventilado"), new Dato("Pinza", "y pastillas"), new Dato("ABS", "antibloqueo") }
        },
        new Modelo
        {
            id = "suspension", nombre = "Suspensión", pagina = "Suspensión", datoCorto = "Resorte y amortiguador", accion = "Comprimir resorte",
            texto = "El resorte carga el peso y el amortiguador frena el rebote para que la llanta no despegue.",
            datos = new[] { new Dato("4", "esquinas"), new Dato("150", "mm de recorrido"), new Dato("2", "piezas clave") }
        },
        new Modelo
        {
            id = "transmision", nombre = "Caja de cambios", pagina = "Transmisión", datoCorto = "3 marchas", accion = "Cambiar marcha",
            texto = "Cada par de engranes cambia la relación: más fuerza en primera, más velocidad en tercera.",
            datos = new[] { new Dato("3", "marchas"), new Dato("2.1:1", "primera"), new Dato("0.8:1", "tercera") }
        },
        new Modelo
        {
            id = "turbo", nombre = "Turbocompresor", pagina = "Turbo", datoCorto = "Más aire", accion = "Seguir el aire",
            texto = "Los gases de escape giran la turbina y, por el mismo eje, el compresor mete más aire al motor.",
            datos = new[] { new Dato("2", "circuitos"), new Dato("1.0", "bar de presión"), new Dato("150k", "rpm del eje") }
        },
    };

    private const string opcionMultiple = "Opción múltiple";
    private const string tocaPieza = "Toca la pieza";
    private const string escaneaPagina = "Escanea la página";

    // Se mezclan los tres tipos y los modelos para que el examen recorra toda la revista.
    public static readonly Pregunta[] Preguntas =
    {
        new Pregunta { tipo = opcionMultiple, modelo = 1, correcta = 1, texto = "¿En qué década salió este auto?", explicacion = "Este clásico es de los años 60.",
            opciones = new[] { "Años 40", "Años 60", "Años 80" } },
        new Pregunta { tipo = escaneaPagina, modelo = SinPista, correcta = 1, texto = "Escanea el auto que no usa gasolina", explicacion = "El eléctrico funciona con batería.",
            opciones = new[] { "Deportivo", "Eléctrico", "Clásico" } },
        new Pregunta { tipo = tocaPieza, modelo = 4, correcta = 1, texto = "Toca el pistón del motor", explicacion = "El pistón sube y baja en el cilindro.",
            opciones = new[] { "Biela", "Pistón", "Válvula" } },
        new Pregunta { tipo = opcionMultiple, modelo = 0, correcta = 0, texto = "¿En cuánto tiempo acelera este auto de 0 a 100 km/h?", explicacion = "El deportivo llega de 0 a 100 km/h en 3.8 s.",
            opciones = new[] { "3.8 s", "9.5 s", "15 s" } },
        new Pregunta { tipo = tocaPieza, modelo = 4, correcta = 0, texto = "Toca la pieza que une el pistón con el cigüeñal", explicacion = "La biela une el pistón con el cigüeñal.",
            opciones = new[] { "Biela", "Bujía", "Válvula" } },
        new Pregunta { tipo = opcionMultiple, modelo = 2, correcta = 0, texto = "¿Para qué sirve el alerón de este auto?", explicacion = "El alerón lo empuja contra la pista.",
            opciones = new[] { "Empujarlo contra la pista", "Enfriar el motor", "Frenar las llantas" } },
        new Pregunta { tipo = escaneaPagina, modelo = SinPista, correcta = 2, texto = "Escanea el auto de faros redondos y mucho cromo", explicacion = "El clásico de los años 60 lleva cromo y faros redondos.",
            opciones = new[] { "Eléctrico", "Fórmula 1", "Clásico" } },
        new Pregunta { tipo = escaneaPagina, modelo = SinPista, correcta = 2, texto = "Escanea el auto más rápido de la revista", explicacion = "El Fórmula 1 llega a 350 km/h.",
            opciones = new[] { "Clásico", "Deportivo", "Fórmula 1" } },
        new Pregunta { tipo = tocaPieza, modelo = 4, correcta = 0, texto = "Toca la pieza que da la chispa al motor", explicacion = "La bujía da la chispa que enciende la mezcla.",
            opciones = new[] { "Bujía", "Cárter", "Biela" } },
        new Pregunta { tipo = opcionMultiple, modelo = 4, correcta = 1, texto = "¿Cuántos cilindros tiene un motor V8?", explicacion = "V8 significa ocho cilindros en V.",
            opciones = new[] { "6", "8", "12" } },
        new Pregunta { tipo = opcionMultiple, modelo = 3, correcta = 1, texto = "¿Cuántos kilómetros recorre este auto con una carga?", explicacion = "El eléctrico recorre 500 km con la batería llena.",
            opciones = new[] { "50 km", "500 km", "5000 km" } },
        new Pregunta { tipo = tocaPieza, modelo = 4, correcta = 2, texto = "Toca la pieza que guarda el aceite del motor", explicacion = "El cárter va abajo y guarda el aceite.",
            opciones = new[] { "Válvula", "Pistón", "Cárter" } },
        new Pregunta { tipo = opcionMultiple, modelo = 3, correcta = 0, texto = "¿Dónde va la batería de este auto?", explicacion = "La batería va en el piso del auto.",
            opciones = new[] { "En el piso", "En el cofre", "En el techo" } },
        new Pregunta { tipo = opcionMultiple, modelo = 2, correcta = 1, texto = "¿Cuántos caballos de fuerza tiene este auto?", explicacion = "El Fórmula 1 de la revista tiene 1000 hp.",
            opciones = new[] { "180 hp", "1000 hp", "450 hp" } },
        new Pregunta { tipo = opcionMultiple, modelo = 5, correcta = 2, texto = "¿Cuál es la única parte del auto que toca el piso?", explicacion = "La llanta es el único punto de contacto con el piso.",
            opciones = new[] { "El alerón", "El cofre", "La llanta" } },
    };
}
