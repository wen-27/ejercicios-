using System;

class Program
{
    static void Main()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("\n--- MENÚ DE CONTROL ---");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar fecha simulada");
            Console.WriteLine("3. Calcular cuadrado de un número");
            Console.WriteLine("4. Salir");
            Console.Write("Selecciona una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n¡Hola! Espero que estés teniendo un gran día de programación.");
                    case 2:
                    Console.WriteLine($"\nFecha y hora actual: {DateTime.Now}");
                    break;
                    case 3:
                        Console.Write("\nIngresa el número que quieres elevar al cuadrado: ");
                        if (double.TryParse(Console.ReadLine(), out double num))
                        {
                            double resultado = num * num;
                            Console.WriteLine($"El cuadrado de {num} es: {resultado}");
                        }
                        else
                        {
                            Console.WriteLine("Número no válido.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nSaliendo del programa... ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intenta de nuevo (1-4).");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\nPor favor, ingresa un número válido.");
            }

        } while (opcion != 4);
    }
}
