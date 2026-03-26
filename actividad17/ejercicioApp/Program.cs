using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> nombres = new List<string>();

        Console.WriteLine("porfavor ingrese 5 nombres: ");

        for (int i = 1; i<= 5; i++)
        {
            Console.WriteLine($"nombre {i}");
            string? entrada = Console.ReadLine();
            
            if(entrada != null)
            {
            nombres.Add(entrada);
            }

        }
        Console.WriteLine("\n que nombre quiere buscar en la lista? ");
        string? nombreAbuscar = Console.ReadLine();

        if(nombreAbuscar != null && nombres.Contains(nombreAbuscar))
        {
            Console.WriteLine($"\n el nombre {nombreAbuscar} si esta en la lista ");
        }
        else
        {
            Console.WriteLine($"\n lo siento tu el nombre {nombreAbuscar} no se encuentra en la lista");

        }
    }
}