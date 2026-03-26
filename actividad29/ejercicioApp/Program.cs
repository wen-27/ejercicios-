using System;
using System.Collections.Generic;

class Ejercicio29
{
    static void Main()
    {
        // Lista para guardar todos los nombres en el orden de entrada.
        List<string> nombres = new List<string>();
        // HashSet para saber qué nombres ya vimos.
        HashSet<string> vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // HashSet para acumular solo los que se repiten.
        HashSet<string> duplicados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine("Ingrese 10 nombres:\n");

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Nombre {i + 1}: ");
            string nombre = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                i--;
                continue;
            }

            nombres.Add(nombre);

            // Si no se puede agregar a 'vistos', es porque ya estaba antes.
            if (!vistos.Add(nombre))
            {
                duplicados.Add(nombre);
            }
        }

        Console.WriteLine("\nNombres ingresados:");
        Console.WriteLine(string.Join(", ", nombres));

        Console.WriteLine("\nNombres duplicados:");
        if (duplicados.Count == 0)
        {
            Console.WriteLine("No hay nombres duplicados.");
        }
        else
        {
            foreach (var d in duplicados)
            {
                Console.WriteLine("- " + d);
            }
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
