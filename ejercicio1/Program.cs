using System;

namespace HerenciaAnimales
{
    // 1. CREAMOS LA CLASE PADRE
    class Animal
    {
        // Usamos 'protected' en lugar de 'private'. 
        // Esto significa: "Protegido de los de afuera, pero mis clases hijas sí pueden verlo".
        protected string nombre;
        protected string alimento;
        protected int edad;
        protected string raza;

        // Constructor del Padre
        public Animal(string n, string a, int e, string r)
        {
            nombre = n;
            alimento = a;
            edad = e;
            raza = r;
        }

        // Método que van a heredar todos los hijos
        public void MostrarAlimento()
        {
            Console.WriteLine("- " + nombre + " es de raza " + raza + " y se alimenta de: " + alimento);
        }
    }

    // 2. CREAMOS LAS CLASES HIJAS
    // Los dos puntos ( : ) significan "Hereda de..."

    class Perro : Animal
    {
        // El constructor del hijo recibe los datos y usa ': base(...)' para pasárselos al constructor del padre
        public Perro(string n, string a, int e, string r) : base(n, a, e, r)
        {
            // No hace falta escribir nada acá adentro, el padre ya se encargó de guardar los datos
        }
    }

    class Gato : Animal
    {
        public Gato(string n, string a, int e, string r) : base(n, a, e, r)
        {
        }
    }

    class Caballo : Animal
    {
        public Caballo(string n, string a, int e, string r) : base(n, a, e, r)
        {
        }
    }

    // 3. NUESTRA CLASE PRINCIPAL
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE ANIMALES (HERENCIA) ===\n");

            // Creamos los objetos usando las clases hijas
            Perro miPerro = new Perro("Stitch", "Alimento balanceado y carne", 4, "Bulldog Francés");
            Gato miGato = new Gato("Pelusa", "Pescado y atún", 2, "Siamés");
            Caballo miCaballo = new Caballo("Tornado", "Pasto y alfalfa", 7, "Pura Sangre");

            // Llamamos al método MostrarAlimento. 
            // Fijate que aunque nunca lo escribimos adentro de Perro, Gato o Caballo, lo tienen igual porque lo heredaron.

            Console.WriteLine("Datos del Perro:");
            miPerro.MostrarAlimento();

            Console.WriteLine("\nDatos del Gato:");
            miGato.MostrarAlimento();

            Console.WriteLine("\nDatos del Caballo:");
            miCaballo.MostrarAlimento();

            Console.WriteLine("\n======================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}