using System;
using System.Collections.Generic;

class Ejercicio27
{
    static void Main()
    {
        // StringComparer.OrdinalIgnoreCase hace que no importe mayúsculas/minúsculas.
        HashSet<string> codigos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine("Registro de códigos de estudiantes (10 códigos):\n");

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Código {i + 1}: ");
            string entrada = Console.ReadLine() ?? "";
            string codigo = entrada.Trim();

            // Validamos que el código no sea vacío.
            if (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("El código no puede estar vacío.");
                i--; // Retrocedemos el índice para repetir esta posición.
                continue;
            }

            // HashSet.Add devuelve true si se agregó, false si ya existía.
            bool agregado = codigos.Add(codigo);

            if (agregado)
            {
                Console.WriteLine("Código registrado correctamente.\n");
            }
            else
            {
                Console.WriteLine("Código ya registrado (duplicado).\n");
            }
        }

        // Al final mostramos todos los códigos que quedaron registrados.
        Console.WriteLine("\nCódigos registrados:");
        foreach (var c in codigos)
        {
            Console.WriteLine("- " + c);
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
