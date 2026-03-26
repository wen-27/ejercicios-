using System;
using System.Collections.Generic;
using System.Linq;

namespace ejercicioApp.utils
{
    // Esta clase maneja toda la lógica del sistema de conciliación
    public class LogicaConciliacion
    {
        //  CONJUNTOS PRINCIPALES 
        // Conjuntos de participantes según tipo de registro
        public HashSet<Participante> Preregistrados { get; set; } = new();
        public HashSet<Participante> RegistroManual { get; set; } = new();
        public HashSet<Participante> InvitadosVip { get; set; } = new();
        public HashSet<Participante> ListaNegra { get; set; } = new();
        public HashSet<Participante> AsistentesReales { get; set; } = new();

        // Conjunto de inscripciones a talleres
        public HashSet<InscripcionTaller> Inscripciones { get; set; } = new();

        // Listas para registrar eventos especiales
        public List<string> DuplicadosDetectados { get; private set; } = new();
        public List<string> InscripcionesRechazadas { get; private set; } = new();

        // Lista de talleres
        public List<Taller> Talleres { get; set; } = new();

        //  DETECCIÓN DE DUPLICADOS 
        private bool AgregarConDeteccionDuplicado(
            HashSet<Participante> conjunto,
            Participante p,
            string origen)
        {
            // Intento agregar el participante al conjunto
            if (!conjunto.Add(p))
            {
                // Si no se pudo agregar, registro duplicado por documento o email
                if (!string.IsNullOrWhiteSpace(p.Documento))
                    DuplicadosDetectados.Add($"Documento repetido: {p.Documento}");

                if (!string.IsNullOrWhiteSpace(p.Email))
                    DuplicadosDetectados.Add($"Email repetido: {p.Email}");

                return false;
            }
            return true;
        }

        //  CARGA DE DATOS DE PRUEBA 
        public void CargarDatosPrueba()
        {
            // Limpio todos los conjuntos y listas
            Preregistrados = new HashSet<Participante>();
            RegistroManual = new HashSet<Participante>();
            InvitadosVip = new HashSet<Participante>();
            ListaNegra = new HashSet<Participante>();
            AsistentesReales = new HashSet<Participante>();
            Inscripciones = new HashSet<InscripcionTaller>();
            Talleres = new List<Taller>();
            DuplicadosDetectados.Clear();
            InscripcionesRechazadas.Clear();

            // ===== CASOS DE PRUEBA =====
            // Caso 1: duplicado por documento
            var ana1 = new Participante("123", "Ana Torres", "ana@gmail.com");
            var ana2 = new Participante("123", "Ana T.", "anatorres@gmail.com");

            // Caso 2: duplicado por email normalizado
            var luis1 = new Participante("999", "Luis Díaz", "LDiaz@correo.com");
            var luis2 = new Participante("888", "Luis D.", "ldiaz@correo.com ");

            AgregarConDeteccionDuplicado(Preregistrados, ana1, "Preregistro");
            AgregarConDeteccionDuplicado(Preregistrados, ana2, "Preregistro");

            AgregarConDeteccionDuplicado(RegistroManual, luis1, "RegistroManual");
            AgregarConDeteccionDuplicado(RegistroManual, luis2, "RegistroManual");

            // Participantes adicionales
            var laura = new Participante("1122", "Laura Pérez", "laura@correo.com");
            var carlos = new Participante("7788", "Carlos Ruiz", "carlos@correo.com");

            // VIPs
            var vip1 = new Participante("5000", "VIP One", "vip1@correo.com", true);
            var vip2 = new Participante("5001", "VIP Two", "vip2@correo.com", true);
            var vip3 = new Participante("5002", "VIP Three", "vip3@correo.com", true);

            AgregarConDeteccionDuplicado(Preregistrados, laura, "Preregistro");
            AgregarConDeteccionDuplicado(RegistroManual, carlos, "RegistroManual");
            AgregarConDeteccionDuplicado(InvitadosVip, vip1, "VIP");
            AgregarConDeteccionDuplicado(InvitadosVip, vip2, "VIP");
            AgregarConDeteccionDuplicado(InvitadosVip, vip3, "VIP");

            // Caso 3: autorizado pero en lista negra
            ListaNegra.Add(carlos);

            // Asistentes reales (incluye caso 4: no registrado)
            AsistentesReales.Add(ana1);
            AsistentesReales.Add(luis1);
            AsistentesReales.Add(carlos); // en lista negra
            AsistentesReales.Add(new Participante("7788X", "Carlos Ruiz", "carlos@correo.com"));

            // Talleres (casos 5 y 6)
            var taller1 = new Taller("Microservicios Avanzados",
                new TimeOnly(9, 0), new TimeOnly(11, 0), capacidad: 2);

            var taller2 = new Taller("Docker Pro",
                new TimeOnly(10, 0), new TimeOnly(12, 0), capacidad: 1); // se solapa con taller1

            var taller3 = new Taller("IA aplicada",
                new TimeOnly(13, 0), new TimeOnly(15, 0), capacidad: 3);

            Talleres.AddRange(new[] { taller1, taller2, taller3 });
        }

        //  CONJUNTOS PRINCIPALES 

        // Obtengo todos los participantes autorizados (prereg + manual + VIP) menos los de lista negra
        public HashSet<Participante> ObtenerAutorizados()
        {
            var autorizados = new HashSet<Participante>(Preregistrados);
            autorizados.UnionWith(RegistroManual);
            autorizados.UnionWith(InvitadosVip);
            autorizados.ExceptWith(ListaNegra);
            return autorizados;
        }

        // Obtengo asistentes reales que NO están autorizados
        public HashSet<Participante> ObtenerNoAutorizados()
        {
            var autorizados = ObtenerAutorizados();
            var noAutorizados = new HashSet<Participante>(AsistentesReales);
            noAutorizados.ExceptWith(autorizados);
            return noAutorizados;
        }

        // Obtengo participantes autorizados que NO asistieron
        public HashSet<Participante> ObtenerAusentes()
        {
            var autorizados = ObtenerAutorizados();
            var ausentes = new HashSet<Participante>(autorizados);
            ausentes.ExceptWith(AsistentesReales);
            return ausentes;
        }

        //  TALLERES 

        // Verifico si dos talleres se solapan por horario
        private bool SeSolapan(Taller t1, Taller t2)
        {
            return t1.HoraInicio < t2.HoraFin &&
                   t2.HoraInicio < t1.HoraFin;
        }

        // Intento inscribir un participante en un taller verificando todas las restricciones
        public void IntentarInscribir(Participante p, Taller taller)
        {
            var autorizados = ObtenerAutorizados();

            if (!autorizados.Contains(p))
            {
                InscripcionesRechazadas.Add(
                    $"{p.NombreCompleto} -> Taller \"{taller.Nombre}\" | Motivo: participante no autorizado");
                return;
            }

            var inscripcionesTaller = Inscripciones
                .Where(i => i.Taller.Id == taller.Id)
                .ToList();

            if (inscripcionesTaller.Count >= taller.Capacidad)
            {
                InscripcionesRechazadas.Add(
                    $"{p.NombreCompleto} -> Taller \"{taller.Nombre}\" | Motivo: sin cupo");
                return;
            }

            var talleresDelParticipante = Inscripciones
                .Where(i => i.Participante.Equals(p))
                .Select(i => i.Taller);

            if (talleresDelParticipante.Any(t => SeSolapan(t, taller)))
            {
                InscripcionesRechazadas.Add(
                    $"{p.NombreCompleto} -> Taller \"{taller.Nombre}\" | Motivo: cruce de horario");
                return;
            }

            // Si pasa todas las validaciones, agrego la inscripción
            Inscripciones.Add(new InscripcionTaller(p, taller));
        }

        // Obtengo los talleres que ya están llenos
        public IEnumerable<Taller> ObtenerTalleresLlenos()
        {
            return Talleres.Where(t =>
                Inscripciones.Count(i => i.Taller.Id == t.Id) >= t.Capacidad);
        }

        //  CASOS DE PRUEBA DE INSCRIPCIONES 
        public void ProbarCasosInscripciones()
        {
            Inscripciones.Clear();
            InscripcionesRechazadas.Clear();

            var autorizados = ObtenerAutorizados();

            var ana = autorizados.First(p => p.Documento == "123");
            var luis = autorizados.First(p => Participante.NormalizarEmail(p.Email) == "ldiaz@correo.com");
            var laura = autorizados.First(p => p.Documento == "1122");

            var tallerMicro = Talleres[0];
            var tallerDocker = Talleres[1];
            var tallerIA = Talleres[2];

            // Caso 5: cruce de horario
            IntentarInscribir(ana, tallerMicro);
            IntentarInscribir(ana, tallerDocker);

            // Caso 6: sin cupo
            IntentarInscribir(luis, tallerDocker);
            IntentarInscribir(laura, tallerDocker);

            // Una inscripción válida
            IntentarInscribir(laura, tallerIA);
        }
    }
}