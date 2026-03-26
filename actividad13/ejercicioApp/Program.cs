using System;

class program
{
    static void Main()
    {
        Console.Write("introduce un numero entero para multiplicarla");
        int numero = int.parse(Console.ReadLine());
        Console.WriteLine($"\n--- Tabla del {numero} ---");

        // 2. Ciclo for: del 1 al 10
        for (int i = 1; i <= 10; i++)
        {
            // Calculamos el resultado
            int resultado = numero * i;

            Console.WriteLine($"{numero} x {i} = {resultado}");
        }
    }
}
