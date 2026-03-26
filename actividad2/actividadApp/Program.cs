using System;
using System.Collections.Generic;

class Program
{ 
    static void Main()
    {
        Console.WriteLine("=== DETECTOR DE NÚMEROS REPETIDOS ===");
        
        // 1. Pedimos al usuario que ingrese los números
        Console.WriteLine("\nIntroduce los números separados por espacios (ejemplo: 10 3 5 3 10):");
        string entrada = Console.ReadLine();

        // 2. Convertimos ese texto en un arreglo de enteros (int[])
        // Dividimos el texto por espacios y convertimos cada parte a número
        string[] piezas = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] arregloUsuario = new int[piezas.Length];

        for (int i = 0; i < piezas.Length; i++)
        {
            int.TryParse(piezas[i], out arregloUsuario[i]);
        }

        // 3. Llamamos a la función con el arreglo que creó el usuario
        int[] repetidos = ObtenerRepetidos(arregloUsuario);

        // 4. Mostramos el resultado
        Console.Clear();
        Console.WriteLine("Análisis terminado:");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Tu arreglo: [" + string.Join(", ", arregloUsuario) + "]");
        
        if (repetidos.Length > 0)
        {
            Console.WriteLine("Números repetidos: [" + string.Join(", ", repetidos) + "]");
        }
        else
        {
            Console.WriteLine("No se encontraron números repetidos.");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    // La función que recibe el arreglo y devuelve los repetidos
    static int[] ObtenerRepetidos(int[] numeros)
    {
        List<int> vistos = new List<int>();
        List<int> repetidos = new List<int>();

        foreach (int n in numeros)
        {
            if (vistos.Contains(n))
            {
                if (!repetidos.Contains(n))
                {
                    repetidos.Add(n);
                }
            }
            else
            {
                vistos.Add(n);
            }
        }

        return repetidos.ToArray();
    }
}