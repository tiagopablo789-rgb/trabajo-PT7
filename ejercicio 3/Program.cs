using System;

namespace PuertoAlquileres
{
    // =========================================================
    // 1. CLASE BASE: BARCO
    // =========================================================
    class Barco
    {
        protected string matricula;
        protected double eslora; // El largo del barco en metros
        protected int anioFabricacion;

        public Barco(string mat, double esl, int anio)
        {
            matricula = mat;
            eslora = esl;
            anioFabricacion = anio;
        }

        // Método virtual para que los hijos puedan sumarle sus cosas
        public virtual double CalcularModulo()
        {
            return eslora * 10;
        }

        public string GetMatricula() { return matricula; }
    }

    // =========================================================
    // 2. SUBCLASES DE BARCOS (HEREDAN DE BARCO)
    // =========================================================
    class Velero : Barco
    {
        private int numeroMastiles;

        public Velero(string mat, double esl, int anio, int mastiles) : base(mat, esl, anio)
        {
            numeroMastiles = mastiles;
        }

        public override double CalcularModulo()
        {
            // Módulo normal + número de mástiles
            return base.CalcularModulo() + numeroMastiles;
        }
    }

    class BarcoMotor : Barco
    {
        private double potenciaCV;

        public BarcoMotor(string mat, double esl, int anio, double potencia) : base(mat, esl, anio)
        {
            potenciaCV = potencia;
        }

        public override double CalcularModulo()
        {
            // Módulo normal + potencia en CV
            return base.CalcularModulo() + potenciaCV;
        }
    }

    class Yate : Barco
    {
        private double potenciaCV;
        private int numeroCamarotes;

        public Yate(string mat, double esl, int anio, double potencia, int camarotes) : base(mat, esl, anio)
        {
            potenciaCV = potencia;
            numeroCamarotes = camarotes;
        }

        public override double CalcularModulo()
        {
            // Módulo normal + potencia en CV + número de camarotes
            return base.CalcularModulo() + potenciaCV + numeroCamarotes;
        }
    }

    // =========================================================
    // 3. CLASE ALQUILER
    // =========================================================
    class Alquiler
    {
        private string nombreCliente;
        private string documento;
        private DateTime fechaAlquiler;
        private DateTime fechaDevolucion;
        private int posicionAmarre;

        // Guardamos el objeto Barco entero adentro del alquiler
        private Barco barcoAlquilado;

        public Alquiler(string nom, string doc, DateTime inicio, DateTime fin, int posicion, Barco barco)
        {
            nombreCliente = nom;
            documento = doc;
            fechaAlquiler = inicio;
            fechaDevolucion = fin;
            posicionAmarre = posicion;
            barcoAlquilado = barco;
        }

        public double CalcularPrecioFinal()
        {
            // TimeSpan nos permite calcular el tiempo exacto que pasó entre dos fechas
            TimeSpan diferencia = fechaDevolucion - fechaAlquiler;
            int diasOcupacion = diferencia.Days;

            // Un pequeño control de seguridad: si alquila y devuelve el mismo día, le cobramos 1 día mínimo
            if (diasOcupacion <= 0)
            {
                diasOcupacion = 1;
            }

            // Acá ocurre la magia del Polimorfismo. 
            // El alquiler no sabe qué tipo de barco es, solo le dice "Calculá tu módulo" y el barco aplica su propia regla.
            double moduloBarco = barcoAlquilado.CalcularModulo();

            return diasOcupacion * moduloBarco;
        }

        // Método extra para imprimir el ticket
        public void ImprimirRecibo()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("        RECIBO DE ALQUILER          ");
            Console.WriteLine("====================================");
            Console.WriteLine("Cliente: " + nombreCliente + " (DNI: " + documento + ")");
            Console.WriteLine("Fechas: " + fechaAlquiler.ToShortDateString() + " al " + fechaDevolucion.ToShortDateString());
            Console.WriteLine("Amarre N°: " + posicionAmarre);
            Console.WriteLine("Barco Matrícula: " + barcoAlquilado.GetMatricula());
            Console.WriteLine("------------------------------------");
            Console.WriteLine("TOTAL A PAGAR: $" + CalcularPrecioFinal());
            Console.WriteLine("====================================\n");
        }
    }

    // =========================================================
    // 4. MAIN: PROGRAMA PRINCIPAL
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DEL PUERTO ===");

            // 1. Pedimos los datos del cliente y fechas
            Console.Write("Nombre del cliente: ");
            string nombre = Console.ReadLine();

            Console.Write("DNI: ");
            string dni = Console.ReadLine();

            // Usamos DateTime.Parse para que C# entienda el texto y lo convierta a formato de calendario
            Console.Write("Fecha de inicio del alquiler (DD/MM/AAAA): ");
            DateTime fechaInicio = DateTime.Parse(Console.ReadLine());

            Console.Write("Fecha de devolución (DD/MM/AAAA): ");
            DateTime fechaFin = DateTime.Parse(Console.ReadLine());

            // 2. Menú para elegir el barco
            Console.WriteLine("\nCatálogo de barcos disponibles:");
            Console.WriteLine("1. Velero (Matrícula: VEL-001 | Eslora: 8m | Mástiles: 2)");
            Console.WriteLine("2. Barco a Motor (Matrícula: MOT-002 | Eslora: 10m | Potencia: 150 CV)");
            Console.WriteLine("3. Yate de Lujo (Matrícula: YAT-003 | Eslora: 15m | Potencia: 300 CV | Camarotes: 4)");

            Console.Write("\nElegí el número del barco que querés alquilar: ");
            string opcion = Console.ReadLine();

            // Creamos una variable de tipo Barco vacía. La llenaremos según lo que elija el usuario.
            Barco barcoElegido = null;

            if (opcion == "1")
            {
                barcoElegido = new Velero("VEL-001", 8, 2015, 2);
            }
            else if (opcion == "2")
            {
                barcoElegido = new BarcoMotor("MOT-002", 10, 2018, 150);
            }
            else if (opcion == "3")
            {
                barcoElegido = new Yate("YAT-003", 15, 2022, 300, 4);
            }
            else
            {
                Console.WriteLine("Opción incorrecta. Te asignamos el Velero por defecto.");
                barcoElegido = new Velero("VEL-001", 8, 2015, 2);
            }

            // 3. Generamos el alquiler pasándole todos los datos + el objeto barco que elegimos
            // Le asignamos el amarre 12 de forma manual para el ejemplo
            Alquiler miAlquiler = new Alquiler(nombre, dni, fechaInicio, fechaFin, 12, barcoElegido);

            // 4. Imprimimos el resultado
            miAlquiler.ImprimirRecibo();

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
