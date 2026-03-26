using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(EsAnagrama("amor", "roma")); // true
        Console.WriteLine(EsAnagrama("rota", "otra")); // true
        Console.WriteLine(EsAnagrama("otra", "otra")); // false

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    static bool EsAnagrama(string a, string b)
    {
        if (a == null || b == null)
            return false;

        // Normalizar: minúsculas y sin espacios
        string s1 = a.Replace(" ", "").ToLower();
        string s2 = b.Replace(" ", "").ToLower();

        // Si son exactamente iguales, NO son anagrama
        if (s1 == s2)
            return false;

        // Si longitudes distintas después de normalizar, no puede ser anagrama
        if (s1.Length != s2.Length)
            return false;

        // Contar letras de s1
        Dictionary<char, int> conteo = new Dictionary<char, int>();

        foreach (char c in s1)
        {
            if (conteo.ContainsKey(c))
                conteo[c]++;
            else
                conteo[c] = 1;
        }

        // Restar letras con s2
        foreach (char c in s2)
        {
            if (!conteo.ContainsKey(c))
                return false;

            conteo[c]--;

            if (conteo[c] < 0)
                return false;
        }

        // Si todos los conteos quedaron en 0, son anagramas
        return true;
    }
}
