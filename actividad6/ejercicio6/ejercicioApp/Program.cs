using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingresa la cadena: ");
        string entrada = Console.ReadLine() ?? "";

        Console.WriteLine("\nPermutaciones:");
        Permutaciones(entrada);

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    // Función pública que inicia el proceso
    static void Permutaciones(string texto)
    {
        bool[] usados = new bool[texto.Length];
        char[] actual = new char[texto.Length];

        GenerarPermutaciones(texto, usados, actual, 0);
    }

    // backtracking recursivo
    static void GenerarPermutaciones(string texto, bool[] usados, char[] actual, int nivel)
    {
        // Caso base: ya llenamos todos los lugares
        if (nivel == texto.Length)
        {
            Console.WriteLine(new string(actual));
            return;
        }

        // Probar cada carácter que aún no se ha usado
        for (int i = 0; i < texto.Length; i++)
        {
            if (usados[i]) continue;

            usados[i] = true;                 // marcar como usado
            actual[nivel] = texto[i];         // fijar en la posición actual

            GenerarPermutaciones(texto, usados, actual, nivel + 1);

            usados[i] = false;                // desmarcar (backtracking)
        }
    }
}
