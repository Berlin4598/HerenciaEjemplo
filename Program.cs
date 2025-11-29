using System;

namespace EjemploHerencia
{
    // Clase base
    public class Animal
    {
        public string Nombre;

        public void Respirar()
        {
            Console.WriteLine($"{Nombre} está respirando.");
        }
    }

    // Clase derivada
    public class Perro : Animal
    {
        public void Ladrar()
        {
            Console.WriteLine($"{Nombre} hace: ¡Guau guau!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Perro miPerro = new Perro();
            miPerro.Nombre = "Firulais";

            // Método heredado de Animal
            miPerro.Respirar();

            // Método propio de Perro
            miPerro.Ladrar();

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}

