using System;

class program
{
    static void Main()
    {
        int ContadorPares = 0;
        Console.WriteLine("numeros pares del 1 al 100");
        for (int i = 1; i <= 100; i++)
        {
            if ( i % 2 == 0)
            {
                Console.Write(i + " ");
                ContadorPares++;
            }
        }
        Console.WriteLine($"Total de números pares encontrados: {contadorPares}");
    }
    
}