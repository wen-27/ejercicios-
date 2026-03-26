using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> listaOriginal = new List<int>();
        List<int> listaPares = new List<int>();

        Console.WriteLine("Por favor, ingresa 10 números enteros:");

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Número {i}: ");

            string entrada = Console.ReadLine();
            int numero = int.Parse(entrada);

            listaOriginal.Add(numero);
        }
        foreach (int n in listaOriginal)
        {
            if (n % 2 == 0)
            {
                listaPares.Add(n);
            }
        }
        Console.WriteLine("\n--- Resultados ---");
        Console.WriteLine($"Ingresaste: {listaOriginal.Count} números.");
        Console.WriteLine("Los números pares de tu lista son:");
        
        foreach (int par in listaPares)
        {
            Console.Write(par + " ");
        }
        
        Console.WriteLine("\n------------------");
    }
}