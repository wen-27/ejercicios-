using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        string entrada = "Hoy ya es día 10";
        var resultado = ContarFrecuencia(entrada);

        foreach (var item in resultado)
        {
            Console.WriteLine($"{{ Car = '{item.Car}', Veces = {item.Veces} }}");
        }
    }

    public static List<Frecuencia> ContarFrecuencia(string texto)
    {
        // 1. Diccionario para guardar Carácter -> Cantidad
        Dictionary<char, int> conteo = new Dictionary<char, int>();

        // 2. Normalizar el texto (Quitar tildes y pasar a minúsculas)
        string textoNormalizado = NormalizarTexto(texto.ToLower());

        foreach (char c in textoNormalizado)
        {
            // 3. Solo contar si es alfanumérico
            if (char.IsLetterOrDigit(c))
            {
                if (conteo.ContainsKey(c))
                    conteo[c]++;
                else
                    conteo[c] = 1;
            }
        }

        // 4. Convertir a lista de objetos y ordenar alfabéticamente
        return conteo.Select(kvp => new Frecuencia { Car = kvp.Key, Veces = kvp.Value })
                     .OrderBy(f => f.Car)
                     .ToList();
    }

    // Método para quitar tildes
    private static string NormalizarTexto(string texto)
    {
        return new string(texto
            .Normalize(NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != 
                         System.Globalization.CharUnicodeInfo.GetUnicodeCategory('\u0301')) // Filtra el acento
            .ToArray());
    }
}

// Clase para el resultado
public class Frecuencia
{
    public char Car { get; set; }
    public int Veces { get; set; }
}
