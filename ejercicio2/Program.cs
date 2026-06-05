using System;

namespace TiendaElectrodomesticos
{
    // =========================================================
    // 1. CLASE PADRE: ELECTRODOMÉSTICO
    // =========================================================
    class Electrodomestico
    {
        // Atributos protegidos para que los hijos puedan usarlos
        protected double precioBase;
        protected string color;
        protected char consumoEnergetico;
        protected double peso;

        // Constructor 1: Vacío
        public Electrodomestico()
        {
            precioBase = 0;
            peso = 0;
            comprobarColor("blanco");
            comprobarConsumoEnergetico('F');
        }

        // Constructor 2: Con todos los parámetros
        public Electrodomestico(double precio, string col, char consumo, double pes)
        {
            precioBase = precio;
            peso = pes;
            // Llamamos a los métodos ocultos de validación al momento de crear el objeto
            comprobarColor(col);
            comprobarConsumoEnergetico(consumo);
        }

        // --- Getters y Setters ---
        public double GetPrecioBase() { return precioBase; }
        public string GetColor() { return color; }
        public char GetConsumoEnergetico() { return consumoEnergetico; }
        public double GetPeso() { return peso; }

        public void SetPrecioBase(double p) { precioBase = p; }
        public void SetColor(string c) { comprobarColor(c); }
        public void SetConsumoEnergetico(char c) { comprobarConsumoEnergetico(c); }
        public void SetPeso(double p) { peso = p; }

        // --- Métodos privados de comprobación ---
        private void comprobarConsumoEnergetico(char letra)
        {
            // Pasamos la letra a mayúscula para que sea más fácil comparar
            char letraMayus = char.ToUpper(letra);

            if (letraMayus >= 'A' && letraMayus <= 'F')
            {
                consumoEnergetico = letraMayus;
            }
            else
            {
                consumoEnergetico = 'F'; // Si puso cualquier otra cosa, le clavamos la F por defecto
            }
        }

        private void comprobarColor(string c)
        {
            string colorMin = c.ToLower().Trim();

            if (colorMin == "blanco" || colorMin == "negro" || colorMin == "rojo" || colorMin == "azul" || colorMin == "gris")
            {
                color = colorMin;
            }
            else
            {
                color = "blanco"; // Por defecto
            }
        }

        // --- Método precioFinal ---
        // Le ponemos 'virtual' para que las subclases puedan sobrescribirlo
        public virtual double precioFinal()
        {
            double aumento = 0;

            // 1. Aumento según consumo energético
            switch (consumoEnergetico)
            {
                case 'A': aumento = aumento + 1000; break;
                case 'B': aumento = aumento + 800; break;
                case 'C': aumento = aumento + 600; break;
                case 'D': aumento = aumento + 500; break;
                case 'E': aumento = aumento + 300; break;
                case 'F': aumento = aumento + 100; break;
            }

            // 2. Aumento según el peso
            if (peso >= 1 && peso <= 19)
            {
                aumento = aumento + 100;
            }
            else if (peso >= 20 && peso <= 49)
            {
                aumento = aumento + 500;
            }
            else if (peso >= 50 && peso <= 79)
            {
                aumento = aumento + 800;
            }
            else if (peso >= 80)
            {
                aumento = aumento + 1000;
            }

            // Retornamos el precio base más todo lo que se sumó
            return precioBase + aumento;
        }
    }

    // =========================================================
    // 2. SUBCLASE: LAVADORA
    // =========================================================
    class Lavadora : Electrodomestico
    {
        private double carga;

        // Constructor vacío (llama al constructor vacío del padre usando : base())
        public Lavadora() : base()
        {
            carga = 5; // Un valor por defecto estándar
        }

        // Constructor con parámetros
        public Lavadora(double precio, string col, char consumo, double pes, double carg) : base(precio, col, consumo, pes)
        {
            carga = carg;
        }

        public double GetCarga() { return carga; }
        public void SetCarga(double c) { carga = c; }

        // Sobrescribimos el método del padre
        public override double precioFinal()
        {
            // Primero, llamamos a la fórmula del padre para que haga la cuenta de la letra y el peso
            double precioAcumulado = base.precioFinal();

            // Segundo, le sumamos nuestra regla específica de la Lavadora
            if (carga > 30)
            {
                precioAcumulado = precioAcumulado + 500;
            }

            return precioAcumulado;
        }
    }

    // =========================================================
    // 3. SUBCLASE: TELEVISOR
    // =========================================================
    class Televisor : Electrodomestico
    {
        private int resolucion;
        private bool sintonizadorTDT;

        // Constructor vacío
        public Televisor() : base()
        {
            resolucion = 20;
            sintonizadorTDT = false;
        }

        // Constructor con parámetros
        public Televisor(double precio, string col, char consumo, double pes, int res, bool tdt) : base(precio, col, consumo, pes)
        {
            resolucion = res;
            sintonizadorTDT = tdt;
        }

        public int GetResolucion() { return resolucion; }
        public bool GetSintonizadorTDT() { return sintonizadorTDT; }

        public void SetResolucion(int r) { resolucion = r; }
        public void SetSintonizadorTDT(bool tdt) { sintonizadorTDT = tdt; }

        // Sobrescribimos el método del padre
        public override double precioFinal()
        {
            double precioAcumulado = base.precioFinal();

            // Regla 1: Si tiene más de 40 pulgadas, aumenta un 30% el precio
            if (resolucion > 40)
            {
                // Para calcular el 30% lo multiplicamos por 0.30
                double aumentoPulgadas = precioAcumulado * 0.30;
                precioAcumulado = precioAcumulado + aumentoPulgadas;
            }

            // Regla 2: Si tiene TDT, aumentamos 500
            if (sintonizadorTDT == true)
            {
                precioAcumulado = precioAcumulado + 500;
            }

            return precioAcumulado;
        }
    }

    // =========================================================
    // 4. MAIN: PROGRAMA PRINCIPAL
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE VENTAS DE ELECTRODOMÉSTICOS ===\n");

            // a) Creamos una Lavadora usando el constructor completo
            // Datos: PrecioBase 20000, Color blanco (lo pongo mal escrito a propósito para que actúe el corrector), 
            // Consumo 'A', Peso 40kg, Carga 35kg (al ser mayor a 30kg, sumará $500 extra)
            Lavadora miLavadora = new Lavadora(20000, "BLANCO", 'A', 40, 35);

            Console.WriteLine("--- DATOS LAVADORA ---");
            Console.WriteLine("Color: " + miLavadora.GetColor());
            Console.WriteLine("Consumo: " + miLavadora.GetConsumoEnergetico());
            Console.WriteLine("Carga: " + miLavadora.GetCarga() + " kg");
            Console.WriteLine("Precio Final: $" + miLavadora.precioFinal());


            // b) Creamos un Televisor
            // Datos: PrecioBase 50000, Color Negro, Consumo 'Z' (letra incorrecta, se pondrá 'F' automático), 
            // Peso 10kg, Resolución 50 pulgadas (sumará 30%), Sintonizador TDT true (sumará $500)
            Televisor miTele = new Televisor(50000, "negro", 'Z', 10, 50, true);

            Console.WriteLine("\n--- DATOS TELEVISOR ---");
            Console.WriteLine("Color: " + miTele.GetColor());
            Console.WriteLine("Consumo: " + miTele.GetConsumoEnergetico() + " (Corregido automáticamente)");
            Console.WriteLine("Resolución: " + miTele.GetResolucion() + " pulgadas");
            Console.WriteLine("Precio Final: $" + miTele.precioFinal());

            Console.WriteLine("\n==============================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}