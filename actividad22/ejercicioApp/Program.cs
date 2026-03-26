using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        HashSet<string> correos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine("Registro de correos (escribe \"salir\" para terminar)\n");

        while (true)
        {
            Console.Write("Ingrese un correo: ");
            string entrada = Console.ReadLine() ?? "";
            string correo = entrada.Trim();

            // condición de salida
            if (correo.Equals("salir", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            // validación básica: no vacío
            if (string.IsNullOrWhiteSpace(correo))
            {
                Console.WriteLine("El correo no puede estar vacío.\n");
                continue;
            }

            // intentar agregar al HashSet
            bool agregado = correos.Add(correo);

            if (agregado)
            {
                Console.WriteLine("Correo agregado correctamente.\n");
            }
            else
            {
                Console.WriteLine("El correo ya existe en el sistema.\n");
            }
        }

        Console.WriteLine("\nCorreos registrados (sin repetidos):");

        if (correos.Count == 0)
        {
            Console.WriteLine("No se registró ningún correo.");
        }
        else
        {
            foreach (var c in correos)
            {
                Console.WriteLine("- " + c);
            }
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
