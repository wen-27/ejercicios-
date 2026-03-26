using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Conjunto para guardar correos sin duplicados
        HashSet<string> correos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        string input;

        Console.WriteLine("Registro de correos electrónicos.");
        Console.WriteLine("Escribe un correo por línea. Enter vacío para terminar.\n");

        // Bucle de entrada de correos
        while (true)
        {
            Console.Write("Ingresa un correo: ");
            input = Console.ReadLine() ?? "";

            // Si el usuario presiona solo Enter, salimos del bucle
            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            // Intentar agregar al HashSet
            bool agregado = correos.Add(input.Trim());

            if (agregado)
            {
                Console.WriteLine("✔ Correo agregado correctamente.\n");
            }
            else
            {
                Console.WriteLine("✖ El correo ya existía en el sistema.\n");
            }
        }

        // Mostrar lista final de correos registrados
        Console.WriteLine("\nCorreos registrados (sin duplicados):");

        if (correos.Count == 0)
        {
            Console.WriteLine("No se registró ningún correo.");
        }
        else
        {
            foreach (var correo in correos)
            {
                Console.WriteLine("- " + correo);
            }
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
