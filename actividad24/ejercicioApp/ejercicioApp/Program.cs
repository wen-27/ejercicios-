using System;    
using System.Collections; 

class Program
{
    static void Main(string[] args)
    {
        // Crea un ArrayList para almacenar productos (solo usaremos strings con nombres).
        ArrayList productos = new ArrayList();

        // Mensajes iniciales al usuario.
        Console.WriteLine("INVENTARIO SIMPLE");
        Console.WriteLine("Escribe nombres de productos. Escribe \"salir\" para terminar.\n");

        // Bucle principal para registrar productos.
        while (true)
        {
            Console.Write("Producto: ");
            // Lee la entrada del usuario. Si es null, se reemplaza por cadena vacía.
            string entrada = Console.ReadLine() ?? "";
            // Quita espacios al inicio y al final.
            string nombre = entrada.Trim();

            // Si el usuario escribe "salir" (ignorando mayúsculas/minúsculas), se rompe el bucle.
            if (nombre.Equals("salir", StringComparison.OrdinalIgnoreCase))
                break;

            // Validación: si está vacío o solo tiene espacios, no se acepta.
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.\n");
                continue; // Vuelve a pedir el producto.
            }

            // Agrega el nombre del producto al ArrayList.
            productos.Add(nombre);
            Console.WriteLine("Producto agregado.\n");
        }

        // Muestra el resumen de productos registrados.
        Console.WriteLine("\nProductos registrados:");

        // Si no hay productos, se indica al usuario.
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos en el inventario.");
        }
        else
        {
            // Recorre todos los elementos del ArrayList y los muestra.
            foreach (var item in productos)
            {
                Console.WriteLine("- " + item);
            }
        }

        // Espera a que el usuario presione una tecla antes de cerrar la consola.
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
