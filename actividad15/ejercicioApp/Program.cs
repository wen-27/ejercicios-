using System;

class Program
{
    static void Main()
    {
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;
        Console.WriteLine("ingrese 10 numeros enteros: ");
        for (int i =1; i<=10; i++)
        {
            Console.WriteLine($"numero {i}: ");
            int num = int.Parse(Console.ReadLine());

            if (num > 0)
            {
                positivos++;
            }
            else if (num < 0)
            {
                negativos++;
            }
            else 
            {
                ceros++;
            }
        }
        Console.WriteLine($"positivos {positivos}");
        Console.WriteLine($"negativos {negativos}");
        Console.WriteLine($"ceros {ceros}");
    }
}