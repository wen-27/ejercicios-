using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> notas = new List<double>();
        double notaIngresada = 0;

        Console.WriteLine("ingresa las notas ejemplo 3,5 o 4,0 ");
        Console.WriteLine("escribe -1 para terminar y ver los resultados");

        while (notaIngresada != -1)
        {
            Console.Write("ingrese una nota: ");

            if (double.TryParse(Console.ReadLine(), out notaIngresada))
            {
                if (notaIngresada == -1)
                {
                    break;
                }
                if (notaIngresada >= 0 && notaIngresada <= 5)
                {
                    notas.Add(notaIngresada);
                }
                else
                {
                    Console.WriteLine("error la nota debe estar entre 0 o 5");
                }
            }
            else
            {
                Console.WriteLine("error ingrese un numero decimal valido");
        
            }
        }
        if (notas.Count > 0)
        {
            double suma = 0;
            int aprobados = 0;

            Console.WriteLine("notas registradas");

            foreach (double n in notas)
            {
                Console.Write($"[{n}]");
                suma +=n;
                if (n>= 3.0)
                {
                    aprobados++;
                }
            }
            double promedio = suma / notas.Count;
            Console.WriteLine($"\n\nPromedio final: {promedio:F2}");
            Console.WriteLine($"Notas mayores o iguales a 3.0: {aprobados}");

        }
        else
        {
            Console.WriteLine("\nNo se registraron notas para procesar.");
        }
    }
}