using System;
using System.Collections;

class Ejercicio25
{
    static void Main()
    {
        ArrayList datos = new ArrayList();

        // Mezcla de tipos
        datos.Add("Juan Pérez");   // string
        datos.Add(25);             // int
        datos.Add(1.75);           // double
        datos.Add(true);           // bool

        foreach (var item in datos)
        {
            Console.WriteLine($"Valor: {item} | Tipo: {item.GetType()}");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
