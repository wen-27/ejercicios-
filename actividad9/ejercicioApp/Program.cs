using System;
using System.Linq;
using ejercicioApp.utils;

namespace ejercicioApp
{
    internal class Program
    {
        // Instancio la lógica principal de conciliación
        static LogicaConciliacion logica = new();

        static void Main(string[] args)
        {
            bool salir = false;

            // Bucle principal del programa que muestra el menú
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA DE CONCILIACION =====");
                Console.WriteLine("1. Cargar datos de prueba");
                Console.WriteLine("2. Gestionar participantes");
                Console.WriteLine("3. Gestionar talleres");
                Console.WriteLine("4. Registrar asistentes reales");
                Console.WriteLine("5. Procesar inscripciones a talleres");
                Console.WriteLine("6. Mostrar reporte final");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                // Leo la opción ingresada por el usuario
                string opcion = Console.ReadLine() ?? "";

                // Dirijo la opción al menú correspondiente
                switch (opcion)
                {
                    case "1":
                        OpcionCargarDatosPrueba();
                        break;
                    case "2":
                        MenuParticipantes();
                        break;
                    case "3":
                        MenuTalleres();
                        break;
                    case "4":
                        MenuAsistentesReales();
                        break;
                    case "5":
                        MenuInscripciones();
                        break;
                    case "6":
                        OpcionMostrarReporte();
                        break;
                    case "0":
                        salir = true; // Salgo del programa
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pausa();
                        break;
                }
            }
        }

        // MENUS 

        // Menú para gestionar participantes
        static void MenuParticipantes()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== PARTICIPANTES ===");
                Console.WriteLine("1. Agregar preregistrado");
                Console.WriteLine("2. Agregar registro manual");
                Console.WriteLine("3. Agregar invitado VIP");
                Console.WriteLine("4. Agregar a lista negra");
                Console.WriteLine("5. Listar participantes");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "";

                // Cada opción llama a la función correspondiente
                switch (op)
                {
                    case "1":
                        var p1 = LeerParticipante();
                        logica.Preregistrados.Add(p1);
                        break;
                    case "2":
                        var p2 = LeerParticipante();
                        logica.RegistroManual.Add(p2);
                        break;
                    case "3":
                        var p3 = LeerParticipante(true);
                        logica.InvitadosVip.Add(p3);
                        break;
                    case "4":
                        var p4 = LeerParticipante();
                        logica.ListaNegra.Add(p4);
                        break;
                    case "5":
                        ListarParticipantes();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pausa();
                        break;
                }
            }
        }

        // Menú para gestionar talleres
        static void MenuTalleres()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== TALLERES ===");
                Console.WriteLine("1. Agregar taller");
                Console.WriteLine("2. Listar talleres");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "";

                switch (op)
                {
                    case "1":
                        var t = LeerTaller();
                        if (t != null)
                            logica.Talleres.Add(t);
                        break;
                    case "2":
                        ListarTalleres();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pausa();
                        break;
                }
            }
        }

        // Menú para registrar asistentes reales
        static void MenuAsistentesReales()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== ASISTENTES REALES ===");
                Console.WriteLine("1. Agregar asistente");
                Console.WriteLine("2. Listar asistentes");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "";

                switch (op)
                {
                    case "1":
                        var p = LeerParticipante();
                        logica.AsistentesReales.Add(p);
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Asistentes reales:");
                        foreach (var a in logica.AsistentesReales)
                            Console.WriteLine($"- {a}");
                        Pausa();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pausa();
                        break;
                }
            }
        }

        // Menú de inscripciones a talleres
        static void MenuInscripciones()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== INSCRIPCIONES A TALLERES ===");
                Console.WriteLine("1. Inscribir participante a taller");
                Console.WriteLine("2. Listar inscripciones válidas");
                Console.WriteLine("3. Ver inscripciones rechazadas");
                Console.WriteLine("4. Ejecutar casos de prueba (cruce y sin cupo)");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                string op = Console.ReadLine() ?? "";

                switch (op)
                {
                    case "1":
                        InscribirInteractivo();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Inscripciones válidas:");
                        foreach (var ins in logica.Inscripciones)
                            Console.WriteLine($"- {ins}");
                        Pausa();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("Inscripciones rechazadas:");
                        foreach (var msg in logica.InscripcionesRechazadas)
                            Console.WriteLine($"- {msg}");
                        Pausa();
                        break;
                    case "4":
                        Console.Clear();
                        logica.ProbarCasosInscripciones();
                        Console.WriteLine("Casos de prueba procesados.");
                        Pausa();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pausa();
                        break;
                }
            }
        }

        //OPCIONES PRINCIPALES

        // Cargar datos de prueba
        static void OpcionCargarDatosPrueba()
        {
            Console.Clear();
            logica.CargarDatosPrueba();
            Console.WriteLine("Datos de prueba cargados.");
            Pausa();
        }

        // Mostrar reporte final del sistema
        static void OpcionMostrarReporte()
        {
            Console.Clear();

            var autorizados = logica.ObtenerAutorizados();
            var noAutorizados = logica.ObtenerNoAutorizados();
            var ausentes = logica.ObtenerAusentes();
            var talleresLlenos = logica.ObtenerTalleresLlenos();

            Console.WriteLine("===== REPORTE FINAL =====");
            Console.WriteLine($"Preregistrados: {logica.Preregistrados.Count}");
            Console.WriteLine($"Registro manual: {logica.RegistroManual.Count}");
            Console.WriteLine($"Invitados VIP: {logica.InvitadosVip.Count}");
            Console.WriteLine($"Lista negra: {logica.ListaNegra.Count}");
            Console.WriteLine($"Autorizados finales: {autorizados.Count}");
            Console.WriteLine($"Asistentes reales: {logica.AsistentesReales.Count}");
            Console.WriteLine();

            Console.WriteLine("No autorizados:");
            foreach (var p in noAutorizados)
                Console.WriteLine($"- {p}");
            Console.WriteLine();

            Console.WriteLine("Autorizados ausentes:");
            foreach (var p in ausentes)
                Console.WriteLine($"- {p}");
            Console.WriteLine();

            Console.WriteLine("Inscripciones válidas:");
            foreach (var i in logica.Inscripciones)
                Console.WriteLine($"- {i}");
            Console.WriteLine();

            Console.WriteLine("Inscripciones rechazadas:");
            foreach (var msg in logica.InscripcionesRechazadas)
                Console.WriteLine($"- {msg}");
            Console.WriteLine();

            Console.WriteLine("Duplicados detectados en carga:");
            foreach (var d in logica.DuplicadosDetectados.Distinct())
                Console.WriteLine($"- {d}");
            Console.WriteLine();

            Console.WriteLine("Talleres llenos:");
            foreach (var t in talleresLlenos)
                Console.WriteLine($"- {t.Nombre}");

            Pausa();
        }

        // UTILIDADES INTERACTIVAS 

        // Pedir datos de un participante
        static Participante LeerParticipante(bool forzarVip = false)
        {
            Console.Clear();
            Console.WriteLine("=== NUEVO PARTICIPANTE ===");

            Console.Write("Documento: ");
            string doc = Console.ReadLine() ?? "";

            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            bool esVip = forzarVip;
            if (!forzarVip)
            {
                Console.Write("¿Es VIP? (s/n): ");
                string resp = Console.ReadLine() ?? "";
                esVip = resp.Equals("s", StringComparison.OrdinalIgnoreCase);
            }

            return new Participante(doc, nombre, email, esVip);
        }

        // Pedir datos de un taller
        static Taller? LeerTaller()
        {
            Console.Clear();
            Console.WriteLine("=== NUEVO TALLER ===");

            Console.Write("Nombre del taller: ");
            string nombre = Console.ReadLine() ?? "";

            Console.Write("Hora inicio (HH:mm): ");
            string horaIniStr = Console.ReadLine() ?? "";
            if (!TimeOnly.TryParse(horaIniStr, out var ini))
            {
                Console.WriteLine("Hora de inicio no válida.");
                Pausa();
                return null;
            }

            Console.Write("Hora fin (HH:mm): ");
            string horaFinStr = Console.ReadLine() ?? "";
            if (!TimeOnly.TryParse(horaFinStr, out var fin))
            {
                Console.WriteLine("Hora de fin no válida.");
                Pausa();
                return null;
            }

            Console.Write("Capacidad: ");
            string capStr = Console.ReadLine() ?? "";
            if (!int.TryParse(capStr, out var cap) || cap <= 0)
            {
                Console.WriteLine("Capacidad no válida.");
                Pausa();
                return null;
            }

            return new Taller(nombre, ini, fin, cap);
        }

        // Listar todos los participantes
        static void ListarParticipantes()
        {
            Console.Clear();
            Console.WriteLine("Preregistrados:");
            foreach (var p in logica.Preregistrados)
                Console.WriteLine($"- {p}");

            Console.WriteLine("Registro manual:");
            foreach (var p in logica.RegistroManual)
                Console.WriteLine($"- {p}");

            Console.WriteLine("Invitados VIP:");
            foreach (var p in logica.InvitadosVip)
                Console.WriteLine($"- {p}");

            Console.WriteLine("Lista negra:");
            foreach (var p in logica.ListaNegra)
                Console.WriteLine($"- {p}");

            Pausa();
        }

        // Listar talleres existentes
        static void ListarTalleres()
        {
            Console.Clear();
            Console.WriteLine("=== TALLERES ===");
            for (int i = 0; i < logica.Talleres.Count; i++)
            {
                var t = logica.Talleres[i];
                Console.WriteLine($"{i + 1}. {t}");
            }
            Pausa();
        }

        // Inscripción interactiva de participante a taller
        static void InscribirInteractivo()
        {
            Console.Clear();
            var autorizados = logica.ObtenerAutorizados().ToList();
            if (!autorizados.Any())
            {
                Console.WriteLine("No hay participantes autorizados.");
                Pausa();
                return;
            }

            if (!logica.Talleres.Any())
            {
                Console.WriteLine("No hay talleres creados.");
                Pausa();
                return;
            }

            Console.WriteLine("Seleccione participante autorizado:");
            for (int i = 0; i < autorizados.Count; i++)
                Console.WriteLine($"{i + 1}. {autorizados[i]}");

            Console.Write("Opción: ");
            string idxPStr = Console.ReadLine() ?? "";
            if (!int.TryParse(idxPStr, out int idxP))
            {
                Console.WriteLine("Entrada inválida.");
                Pausa();
                return;
            }
            idxP--;
            if (idxP < 0 || idxP >= autorizados.Count)
            {
                Console.WriteLine("Índice de participante inválido.");
                Pausa();
                return;
            }

            Console.Clear();
            Console.WriteLine("Seleccione taller:");
            for (int i = 0; i < logica.Talleres.Count; i++)
                Console.WriteLine($"{i + 1}. {logica.Talleres[i]}");

            Console.Write("Opción: ");
            string idxTStr = Console.ReadLine() ?? "";
            if (!int.TryParse(idxTStr, out int idxT))
            {
                Console.WriteLine("Entrada inválida.");
                Pausa();
                return;
            }
            idxT--;
            if (idxT < 0 || idxT >= logica.Talleres.Count)
            {
                Console.WriteLine("Índice de taller inválido.");
                Pausa();
                return;
            }

            var participante = autorizados[idxP];
            var taller = logica.Talleres[idxT];

            logica.IntentarInscribir(participante, taller);
            Console.WriteLine("Intento de inscripción procesado.");
            Pausa();
        }

        // Pausa para que el usuario pueda leer mensajes
        static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Pulse ENTER para continuar...");
            Console.ReadLine();
        }
    }
}