using System;
class Program
{
    static void Main()
    {
        int sumaTotal = 0;
        int numeroIngreso = -1;

        while (numeroIngreso != 0)
        {
            Console.Write("ingrese un numero, si quieres la suma total presiona 0: ");
            numeroIngreso = int.Parse(Console.ReadLine());
            sumaTotal += numeroIngreso;
        }
        Console.WriteLine($"la suma total de los numeros es: {sumaTotal}");
    }
}