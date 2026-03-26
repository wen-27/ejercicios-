using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> numeros = new List<int>();
        Console.WriteLine("Ingrese 12 números enteros:\n");

        // 1. Leer 12 números y guardarlos en la lista
        for (int i = 0; i < 12; i++)
        {
            int valor;
            while (true)
            {
                Console.Write($"Número {i + 1}: ");
                string entrada = Console.ReadLine() ?? "";

                if (int.TryParse(entrada, out valor))
                {
                    numeros.Add(valor);
                    break;
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Debe ser un número entero.");
                }
            }
        }

        // 2. Mostrar todos los números ingresados
        Console.WriteLine("\nNúmeros ingresados (lista completa):");
        Console.WriteLine(string.Join(", ", numeros));

        // 3. Crear un HashSet<int> con esos valores
        HashSet<int> numerosUnicos = new HashSet<int>(numeros);

        // 4. Mostrar cuántos son únicos
        Console.WriteLine($"\nCantidad de números únicos: {numerosUnicos.Count}");

        Console.WriteLine("\nNúmeros únicos:");
        Console.WriteLine(string.Join(", ", numerosUnicos));

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
