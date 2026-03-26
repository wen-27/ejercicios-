using System;
using System.Collections.Generic;

class Ejercicio28
{
    static void Main()
    {
        // Lista que representa la lista de compras.
        List<string> compras = new List<string>();
        int opcion;

        do
        {
            // Menú principal en consola.
            Console.WriteLine("==== LISTA DE COMPRAS ====");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Eliminar producto por nombre");
            Console.WriteLine("4. Salir");
            Console.WriteLine("==========================");
            Console.Write("Seleccione una opción: ");

            string entrada = Console.ReadLine() ?? "";
            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Opción inválida.\n");
                continue;
            }

            Console.WriteLine();

            // Elegimos la acción según la opción ingresada.
            switch (opcion)
            {
                case 1:
                    AgregarProducto(compras);
                    break;
                case 2:
                    MostrarProductos(compras);
                    break;
                case 3:
                    EliminarProducto(compras);
                    break;
                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción fuera de rango.\n");
                    break;
            }

            Console.WriteLine();
        } while (opcion != 4); // El menú se repite hasta que el usuario elige salir.
    }

    // Opción 1: agregar un nombre de producto a la lista.
    static void AgregarProducto(List<string> compras)
    {
        Console.Write("Nombre del producto: ");
        string nombre = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        compras.Add(nombre);
        Console.WriteLine("Producto agregado.");
    }

    // Opción 2: mostrar todos los productos registrados.
    static void MostrarProductos(List<string> compras)
    {
        Console.WriteLine("Productos en la lista:");

        if (compras.Count == 0)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        foreach (var p in compras)
        {
            Console.WriteLine("- " + p);
        }
    }

    // Opción 3: eliminar un producto por su nombre.
    static void EliminarProducto(List<string> compras)
    {
        Console.Write("Nombre del producto a eliminar: ");
        string nombre = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        // List.Remove devuelve true si encontró y eliminó el elemento.
        bool eliminado = compras.Remove(nombre);

        if (eliminado)
        {
            Console.WriteLine("Producto eliminado.");
        }
        else
        {
            Console.WriteLine("El producto no se encontró en la lista.");
        }
    }
}
