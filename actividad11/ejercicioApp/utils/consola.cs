using System;

namespace ejercicioApp.utils
{
    public static class ConsoleUtils
    {
        public static string LeerTextoNoVacio(string mensaje)
        {
            string input;
            do
            {
                Console.Write(mensaje);
                input = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("El valor no puede estar vacío.");
                }

            } while (string.IsNullOrWhiteSpace(input));

            return input;
        }

        public static int LeerOpcionMenu(int min, int max)
        {
            while (true)
            {
                Console.Write("Seleccione una opción: ");
                string entrada = Console.ReadLine() ?? "";

                if (int.TryParse(entrada, out int opcion))
                {
                    if (opcion >= min && opcion <= max)
                        return opcion;
                }

                Console.WriteLine($"Ingrese un número entre {min} y {max}.");
            }
        }
    }
}
