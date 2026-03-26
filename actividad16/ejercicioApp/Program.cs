using System;
using System.Collections.Generic;
using System.Linq;

class Program 
{
    static void Main()
    {
        List<int> numeros = new List<int>();
        Console.WriteLine("digita 8 numeros enteros ");
        for (int i =1; i<=8; i++)
        {
            Console.WriteLine($"numero {i}");
            int n = int.Parse(Console.ReadLine());
            numeros.Add(n);
        }
        int mayor = numeros[0];
        int menor = numeros[0];
        int suma = 0;

        foreach (int num in numeros )
        {
            if (num>mayor)
            {
                mayor = num;
            }
            if (num<menor)
            {
                menor = num;
            }
            suma += num;

            double promedio = suma / numeros.Count;

            Console.WriteLine($"numero mayor {mayor}");
            Console.WriteLine($"numero menor {menor}");
            Console.WriteLine($"promedio {promedio:F2}");
        }
    }
}