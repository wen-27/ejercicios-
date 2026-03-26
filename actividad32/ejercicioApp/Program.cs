using Microsoft.VisualBasic.CompilerServices;
using System;
using ejercicioApp.utils;

namespace SistemaRutasMensajeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Definir puntos y conexiones 
            var grafo = new Grafo();


            grafo.AgregarArista("A", "B", 4);
            grafo.AgregarArista("A", "C", 2);
            grafo.AgregarArista("B", "D", 5);
            grafo.AgregarArista("C", "B", 1);
            grafo.AgregarArista("C", "D", 8);
            grafo.AgregarArista("C", "E", 10);
            grafo.AgregarArista("D", "E", 2);
            grafo.AgregarArista("E", "F", 3);
            grafo.AgregarArista("D", "F", 6);

            Console.WriteLine("=== Sistema de Optimización de Rutas para Entrega de Paquetes ===");
            Console.WriteLine("Cada punto es un nodo, cada conexión es un trayecto con consumo de combustible.");
            Console.WriteLine();

            Console.WriteLine("Puntos disponibles en la red: A, B, C, D, E, F");
            Console.WriteLine();

            // 2. Solicitar al usuario punto de recogida y punto de entrega
            Console.Write("Punto de recogida del paquete: ");
            string origen = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Console.Write("Punto de entrega: ");
            string destino = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Console.WriteLine();

            if (!grafo.ContieneNodo(origen) || !grafo.ContieneNodo(destino))
            {
                Console.WriteLine("Alguno de los puntos indicados no existe en la red definida.");
            }
            else
            {
                // 3. Aplicar Dijkstra para calcular la ruta de menor consumo
                var (ruta, consumoTotal) = grafo.Dijkstra(origen, destino);

                // 4. Mostrar resultado
                if (ruta.Count == 0 || consumoTotal == int.MaxValue)
                {
                    Console.WriteLine("No existe ruta entre los puntos seleccionados.");
                }
                else
                {
                    Console.WriteLine($"Ruta de menor consumo: {string.Join(" -> ", ruta)}");
                    Console.WriteLine($"Consumo total estimado: {consumoTotal}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
