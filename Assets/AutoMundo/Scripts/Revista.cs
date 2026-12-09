public static class Revista
{
    public const int TotalTargets = 10;
    public const int ModeloSecreto = TotalTargets;
    public const int MinimoAprobar = 12;
    public const int PuntosTarget = 20;
    public const int PuntosInteraccion = 10;
    public const int PuntosAprobar = 50;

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

    public class Logro
    {
        public string id;
        public string nombre;
        public string condicion;
        public bool secreto;
        public string pista;
    }

    public static readonly Logro[] Logros =
    {
        new Logro { id = "primera", nombre = "Primera vuelta", condicion = "Escanea tu primera página." },
        new Logro { id = "coleccionista", nombre = "Coleccionista", condicion = "Escanea las " + TotalTargets + " páginas de la revista." },
        new Logro { id = "curioso", nombre = "Curioso", condicion = "Lee la ficha de los " + TotalTargets + " modelos." },
        new Logro { id = "mecanico", nombre = "Mecánico", condicion = "Desarma el motor V8." },
        new Logro { id = "piloto", nombre = "Piloto", condicion = "Aprueba el Examen AR con " + MinimoAprobar + "/15." },
        new Logro
        {
            id = "claxon", nombre = "Claxon secreto", secreto = true,
            condicion = "Tocaste 5 veces seguidas el claxon del clásico.",
            pista = "Hay un secreto escondido en los clásicos.",
        },
        new Logro
        {
            id = "copa", nombre = "Copa escondida", secreto = true,
            condicion = "Escaneaste la contraportada: era un marcador secreto.",
            pista = "La última página también se mira de cerca.",
        },
        new Logro
        {
            id = "oro", nombre = "Pintura de oro", secreto = true,
            condicion = "15 de 15 en el examen: ya tienes el color dorado.",
            pista = "Una vuelta sin errores brilla en dorado.",
        },
    };

    public static Logro BuscarLogro(string id)
    {
        return System.Array.Find(Logros, logro => logro.id == id);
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
        new Modelo
        {
            id = "copa", nombre = "Copa AutoMundo", pagina = "Contraportada (secreta)", datoCorto = "Secreto", accion = "Levantar la copa",
            texto = "¡La encontraste! La contraportada también era un marcador. Esta copa es para quien mira la revista más de cerca.",
            datos = new[] { new Dato("18", "página"), new Dato("3", "secretos en total"), new Dato("16", "cm de alto") }
        },
    };

    private const string opcionMultiple = "Opción múltiple";

    public static readonly Pregunta[] Preguntas =
    {
        new Pregunta { tipo = opcionMultiple, modelo = 1, correcta = 1, texto = "¿En qué década salió este auto?", explicacion = "Este clásico es de los años 60.",
            opciones = new[] { "Años 40", "Años 60", "Años 80" } },
        new Pregunta { tipo = opcionMultiple, modelo = 3, correcta = 1, texto = "¿Qué usa este auto en lugar de gasolina?", explicacion = "El eléctrico funciona con la energía de su batería.",
            opciones = new[] { "Diésel", "Electricidad", "Gas" } },
        new Pregunta { tipo = opcionMultiple, modelo = 4, correcta = 1, texto = "¿Qué pieza sube y baja dentro del cilindro?", explicacion = "El pistón sube y baja dentro del cilindro.",
            opciones = new[] { "Biela", "Pistón", "Válvula" } },
        new Pregunta { tipo = opcionMultiple, modelo = 0, correcta = 0, texto = "¿En cuánto tiempo acelera este auto de 0 a 100 km/h?", explicacion = "El deportivo llega de 0 a 100 km/h en 3.8 s.",
            opciones = new[] { "3.8 s", "9.5 s", "15 s" } },
        new Pregunta { tipo = opcionMultiple, modelo = 6, correcta = 0, texto = "¿En qué convierte el freno el movimiento del auto?", explicacion = "La pinza aprieta las pastillas contra el disco y el movimiento se vuelve calor.",
            opciones = new[] { "En calor", "En gasolina", "En aire" } },
        new Pregunta { tipo = opcionMultiple, modelo = 2, correcta = 0, texto = "¿Para qué sirve el alerón de este auto?", explicacion = "El alerón lo empuja contra la pista: a más velocidad, más agarre.",
            opciones = new[] { "Empujarlo contra la pista", "Enfriar el motor", "Frenar las llantas" } },
        new Pregunta { tipo = opcionMultiple, modelo = 7, correcta = 1, texto = "¿Qué pieza frena el rebote del resorte?", explicacion = "El amortiguador frena el rebote para que la llanta no despegue del piso.",
            opciones = new[] { "El rin", "El amortiguador", "El turbo" } },
        new Pregunta { tipo = opcionMultiple, modelo = 1, correcta = 0, texto = "¿Qué brilla en las defensas de este clásico?", explicacion = "El clásico de los años 60 lleva cromo y faros redondos.",
            opciones = new[] { "Cromo", "Fibra de carbono", "Plástico" } },
        new Pregunta { tipo = opcionMultiple, modelo = 4, correcta = 0, texto = "¿Qué pieza da la chispa al motor?", explicacion = "La bujía da la chispa que enciende la mezcla.",
            opciones = new[] { "Bujía", "Cárter", "Biela" } },
        new Pregunta { tipo = opcionMultiple, modelo = 8, correcta = 0, texto = "¿En qué marcha tiene más fuerza el auto?", explicacion = "Primera da más fuerza; tercera, más velocidad.",
            opciones = new[] { "Primera", "Segunda", "Tercera" } },
        new Pregunta { tipo = opcionMultiple, modelo = 2, correcta = 2, texto = "¿A qué velocidad máxima llega este auto?", explicacion = "El Fórmula 1 llega a 350 km/h.",
            opciones = new[] { "120 km/h", "200 km/h", "350 km/h" } },
        new Pregunta { tipo = opcionMultiple, modelo = 4, correcta = 1, texto = "¿Cuántos cilindros tiene un motor V8?", explicacion = "V8 significa ocho cilindros acomodados en V.",
            opciones = new[] { "6", "8", "12" } },
        new Pregunta { tipo = opcionMultiple, modelo = 9, correcta = 0, texto = "¿Qué hace girar la turbina del turbo?", explicacion = "Los gases de escape giran la turbina y el compresor mete más aire al motor.",
            opciones = new[] { "Los gases de escape", "La batería", "El volante" } },
        new Pregunta { tipo = opcionMultiple, modelo = 3, correcta = 0, texto = "¿Dónde va la batería de este auto?", explicacion = "La batería va en el piso del auto.",
            opciones = new[] { "En el piso", "En el cofre", "En el techo" } },
        new Pregunta { tipo = opcionMultiple, modelo = 5, correcta = 2, texto = "¿Cuál es la única parte del auto que toca el piso?", explicacion = "La llanta es el único punto de contacto con el piso.",
            opciones = new[] { "El alerón", "El cofre", "La llanta" } },
    };

    public struct Retroalimentacion
    {
        public string titular;
        public string mensaje;
    }

    public static Retroalimentacion Calificar(int aciertos)
    {
        int total = Preguntas.Length;
        if (aciertos >= total)
        {
            return new Retroalimentacion { titular = "¡VUELTA PERFECTA!", mensaje = "no fallaste ni una. Conoces la revista de pe a pa." };
        }
        if (aciertos >= MinimoAprobar)
        {
            return new Retroalimentacion { titular = "¡A TODA MÁQUINA!", mensaje = "aprobaste. Ya sabes lo que mueve a un auto." };
        }
        if (aciertos >= 9)
        {
            return new Retroalimentacion { titular = "TE FALTÓ POCO", mensaje = "repasa las explicaciones y vuelve a intentarlo." };
        }
        if (aciertos >= 5)
        {
            return new Retroalimentacion { titular = "SIGUE PRACTICANDO", mensaje = "escanea las páginas y lee las fichas antes del siguiente intento." };
        }
        return new Retroalimentacion { titular = "VUELVE A LA REVISTA", mensaje = "lee las secciones con calma y prueba cada modelo en AR." };
    }
}
