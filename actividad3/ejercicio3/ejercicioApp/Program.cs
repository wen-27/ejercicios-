using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    // Conjuntos de caracteres permitidos
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits    = "0123456789";
    private const string Specials  = "!@#$%&*?+=-/";

    static void Main(string[] args)
    {
        int length = PedirLongitud();

        string password = GeneratePassword(length);
        Console.WriteLine("Contraseña generada:");
        Console.WriteLine(password);

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    private static int PedirLongitud()
    {
        int length;

        while (true)
        {
            Console.Write("Ingresa la longitud de la contraseña (15 - 87): ");
            string? input = Console.ReadLine();

            // Validar que sea entero y esté en el rango
            if (int.TryParse(input, out length) && length >= 15 && length <= 87)
            {
                return length;
            }

            Console.WriteLine("Longitud inválida. Debe ser un número entre 15 y 87.\n");
        }
    }

    private static string GeneratePassword(int length)
    {
        // 1. Asegurar al menos un carácter de cada tipo obligatorio
        char[] password = new char[length];

        password[0] = GetRandomChar(Uppercase);
        password[1] = GetRandomChar(Lowercase);
        password[2] = GetRandomChar(Digits);
        password[3] = GetRandomChar(Specials);

        // 2. Conjunto total permitido
        string allChars = Uppercase + Lowercase + Digits + Specials;

        // 3. Rellenar el resto de posiciones con caracteres aleatorios válidos
        for (int i = 4; i < length; i++)
        {
            password[i] = GetRandomChar(allChars);
        }

        
        Shuffle(password);

        // 5. Convertir a string
        return new string(password);
    }

    private static char GetRandomChar(string allowedChars)
    {
        int index = RandomNumberGenerator.GetInt32(0, allowedChars.Length);
        return allowedChars[index];
    }

    private static void Shuffle(char[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}

