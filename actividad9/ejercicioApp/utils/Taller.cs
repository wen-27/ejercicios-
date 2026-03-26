using System;

namespace ejercicioApp.utils
{
    // Esta clase representa un taller dentro del sistema
    public class Taller
    {
        // Identificador único del taller
        public Guid Id { get; set; } = Guid.NewGuid();

        // Nombre del taller
        public string Nombre { get; set; }

        // Hora de inicio y fin del taller
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }

        // Capacidad máxima de participantes
        public int Capacidad { get; set; }

        // Constructor para inicializar un taller con sus propiedades
        public Taller(string nombre, TimeOnly inicio, TimeOnly fin, int capacidad)
        {
            Nombre = nombre;
            HoraInicio = inicio;
            HoraFin = fin;
            Capacidad = capacidad;
        }

        // Sobrescribo ToString para mostrar la información del taller de forma legible
        public override string ToString()
        {
            return $"{Nombre} ({HoraInicio} - {HoraFin}) | Capacidad: {Capacidad}";
        }
    }
}