using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // 1. Función que filtra y muestra las filas
    static void FilterTable(List<string> rows, string searchText)
    {
        // Normalizar el texto de búsqueda a minúsculas
        string normalizedSearch = searchText.ToLower();

        // Filtrar filas que contengan el texto (coincidencia parcial, ignorando mayúsculas)
        var filteredRows = rows
            .Where(row => row.ToLower().Contains(normalizedSearch))
            .ToList();

        Console.Clear();
        Console.WriteLine("Búsqueda: \"" + searchText + "\"");
        Console.WriteLine("Resultados:\n");

        if (filteredRows.Count == 0)
        {
            Console.WriteLine("No hay filas que coincidan.");
        }
        else
        {
            // Mostrar solo las filas que coinciden
            foreach (var row in filteredRows)
            {
                Console.WriteLine(row);
            }
        }

        Console.WriteLine("\n(Escribe otro texto para seguir filtrando o presiona Enter vacío para salir)");
    }

    static void Main(string[] args)
    {
        // 2. "Tabla" simulada como lista de filas de texto
        // Ejemplo simple: podrías imaginar que cada string es una fila de una tabla
        var rows = new List<string>
        {
            "1 - Juan Pérez",
            "2 - Ana Gómez",
            "3 - José Martínez",
            "4 - María Juana",
            "5 - Julia Robles"
        };

        string input;

        // 3. Bucle para simular comportamiento
        do
        {
            Console.Write("Ingresa texto de búsqueda (Enter vacío para salir): ");
            input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                FilterTable(rows, input);
            }

        } while (!string.IsNullOrWhiteSpace(input)); // Si se envía vacío, termina el programa
    }
}
