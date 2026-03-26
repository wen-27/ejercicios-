using System;
using ejercicioApp.utils;

namespace ProyectoEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            var servicio = new EstudianteService();
            int opcion;

            do
            {
                Console.WriteLine("===== MENÚ ESTUDIANTES =====");
                Console.WriteLine("1. Registrar estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Buscar por código");
                Console.WriteLine("4. Salir");
                Console.WriteLine("============================");

                opcion = ConsoleUtils.LeerOpcionMenu(1, 4);
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        RegistrarEstudiante(servicio);
                        break;

                    case 2:
                        MostrarEstudiantes(servicio);
                        break;

                    case 3:
                        BuscarEstudiante(servicio);
                        break;
                }

                Console.WriteLine();
            } while (opcion != 4);

            Console.WriteLine("Saliendo del sistema...");
        }

        static void RegistrarEstudiante(EstudianteService servicio)
        {
            string codigo = ConsoleUtils.LeerTextoNoVacio("Ingrese código: ");
            string nombre = ConsoleUtils.LeerTextoNoVacio("Ingrese nombre: ");

            bool agregado = servicio.RegistrarEstudiante(codigo, nombre);

            if (agregado)
            {
                Console.WriteLine("Estudiante agregado correctamente.");
            }
            else
            {
                Console.WriteLine("El estudiante ya está registrado (código duplicado).");
            }
        }

        static void MostrarEstudiantes(EstudianteService servicio)
        {
            Console.WriteLine("Estudiantes registrados:");

            var lista = servicio.ObtenerEstudiantes();
            bool hay = false;

            foreach (var est in lista)
            {
                Console.WriteLine("- " + est.ToString());
                hay = true;
            }

            if (!hay)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
        }

        static void BuscarEstudiante(EstudianteService servicio)
        {
            string codigo = ConsoleUtils.LeerTextoNoVacio("Ingrese código a buscar: ");

            Estudiante encontrado = servicio.BuscarPorCodigo(codigo);

            if (encontrado is null)
            {
                Console.WriteLine("No se encontró un estudiante con ese código.");
            }
            else
            {
                Console.WriteLine("Estudiante encontrado:");
                Console.WriteLine("- " + encontrado.ToString());
            }
        }
    }
}
