using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 3, 4, 2, 8, 7 };
        int objetivo1 = 6;
        int objetivo2 = 26;
        int[] numeros2 = { 4 };
        int objetivo3 = 4;

        Console.WriteLine(ExisteSuma(numeros, objetivo1) ? "true" : "false"); // true
        Console.WriteLine(ExisteSuma(numeros, objetivo2) ? "true" : "false"); // false
        Console.WriteLine(ExisteSuma(numeros2, objetivo3) ? "true" : "false"); // true

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    // Función pública: solo recibe el arreglo y la suma objetivo
    static bool ExisteSuma(int[] nums, int objetivo)
    {
        return ExisteSumaRec(nums, nums.Length - 1, objetivo);
    }

    // Función recursiva real
    // index: posición actual en el arreglo
    // objetivo: suma que aún queremos lograr
    static bool ExisteSumaRec(int[] nums, int index, int objetivo)
    {
        // Caso base: si el objetivo es 0, ya encontramos un subconjunto válido
        if (objetivo == 0)
            return true;

        // Si no quedan elementos o el objetivo se volvió negativo, no es posible
        if (index < 0 || objetivo < 0)
            return false;

        int valorActual = nums[index];

        // Opción 1: incluir el elemento actual en la suma
        bool incluir = ExisteSumaRec(nums, index - 1, objetivo - valorActual);

        // Opción 2: NO incluir el elemento actual
        bool excluir = ExisteSumaRec(nums, index - 1, objetivo);

        // Si alguna de las dos opciones funciona, existe un subconjunto
        return incluir || excluir;
    }
}

