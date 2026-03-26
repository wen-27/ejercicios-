using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(SimbEquilibrados("[1+x+3*(y-5)]")); // -1
        Console.WriteLine(SimbEquilibrados("[1+x)"));         // 4
        Console.WriteLine(SimbEquilibrados("}1+x"));          // 0

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    // Devuelve -1 si está correcto, o la posición del error
    static int SimbEquilibrados(string expresion)
    {
        Stack<char> pila = new Stack<char>();
        Stack<int> posiciones = new Stack<int>(); // para saber la posición de cada apertura

        for (int i = 0; i < expresion.Length; i++)
        {
            char c = expresion[i];

            // Aperturas
            if (c == '(' || c == '[' || c == '{')
            {
                pila.Push(c);
                posiciones.Push(i);
            }
            // Cierres
            else if (c == ')' || c == ']' || c == '}')
            {
                // Si no hay apertura previa, error en esta posición
                if (pila.Count == 0)
                    return i;

                char apertura = pila.Pop();
                int posApertura = posiciones.Pop();

                if (!Empareja(apertura, c))
                {
                    // Error en la posición del cierre inválido
                    return i;
                }
            }
        }

        // Si al final aún hay aperturas sin cerrar,
        // el error está en la posición de la última apertura sin cerrar.
        if (pila.Count > 0)
        {
            // Puedes decidir si devuelves la posición de la primera o última apertura pendiente.
            // Aquí usamos la última apertura que quedó en la pila.
            int posPendiente = posiciones.Pop();
            return posPendiente;
        }

        // Todo correcto
        return -1;
    }

    static bool Empareja(char apertura, char cierre)
    {
        return (apertura == '(' && cierre == ')') ||
               (apertura == '[' && cierre == ']') ||
               (apertura == '{' && cierre == '}');
    }
}
