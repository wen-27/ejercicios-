using System;
using System.Collections.Generic;

class Program 
{
    static void Main()
    {
        HashSet<string> palabrasUnicas = new HashSet<string>();
        Console.WriteLine("ingrese 8 palabras: ");

        for (int i= 1; i <= 8; i++)
        {
            Console.WriteLine($"palabra {i}: ");
            string entrada = Console.ReadLine() ?? "";

            palabrasUnicas.Add(entrada.Trim().ToLower());
        }
        Console.WriteLine($"total de palabras distintas: {palabrasUnicas.Count}");
        Console.WriteLine("las palabras sin repetir son: ");
        foreach (string palabra in palabrasUnicas)
        {
            Console.WriteLine($"- {palabra}");
        }
    }
}