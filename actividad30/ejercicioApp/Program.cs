using System;
using System.Collections.Generic;
using System.Linq;

class Ejercicio30
{
    static void Main()
    {
        // Lista donde se guardarán todas las edades válidas.
        List<int> edades = new List<int>();

        Console.WriteLine("Ingrese edades (escriba -1 para terminar):\n");

        while (true)
        {
            Console.Write("Edad: ");
            string entrada = Console.ReadLine() ?? "";
            int edad;

            // Validamos que la entrada sea un entero.
            if (!int.TryParse(entrada, out edad))
            {
                Console.WriteLine("Entrada inválida. Debe ser un entero.");
                continue;
            }

            // -1 es la señal de salida.
            if (edad == -1)
                break;

            // Evitamos edades negativas inválidas.
            if (edad < 0)
            {
                Console.WriteLine("La edad no puede ser negativa (excepto -1 para salir).");
                continue;
            }

            edades.Add(edad);
        }

        Console.WriteLine();

        // Si no hay edades, no hay nada que calcular.
        if (edades.Count == 0)
        {
            Console.WriteLine("No se registró ninguna edad.");
        }
        else
        {
            int cantidad = edades.Count;
            // Usamos LINQ Average para el promedio.
            double promedio = edades.Average();
            int mayores = 0;
            int menores = 0;

            // Recorremos para contar mayores y menores de edad.
            foreach (int e in edades)
            {
                if (e >= 18)
                    mayores++;
                else
                    menores++;
            }

            Console.WriteLine($"Cantidad de edades registradas: {cantidad}");
            Console.WriteLine($"Promedio de edades: {promedio:F2}");
            Console.WriteLine($"Mayores de edad (>= 18): {mayores}");
            Console.WriteLine($"Menores de edad (< 18): {menores}");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
