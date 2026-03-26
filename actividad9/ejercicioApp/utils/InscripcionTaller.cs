using System;

namespace ejercicioApp.utils
{
    // Esta clase representa la inscripción de un participante a un taller
    public class InscripcionTaller : IEquatable<InscripcionTaller?>
    {
        // Participante que se inscribe
        public Participante Participante { get; set; }

        // Taller al que se inscribe
        public Taller Taller { get; set; }

        // Constructor para crear una inscripción con participante y taller
        public InscripcionTaller(Participante participante, Taller taller)
        {
            Participante = participante;
            Taller = taller;
        }

        // Comparación de inscripciones: iguales si el participante y el taller coinciden
        public bool Equals(InscripcionTaller? other)
        {
            if (other is null) return false;

            // Comparo por participante y por Id de taller
            return Participante.Equals(other.Participante)
                   && Taller.Id == other.Taller.Id;
        }

        // Sobrescribo Equals del objeto
        public override bool Equals(object? obj) => Equals(obj as InscripcionTaller);

        // Sobrescribo GetHashCode para usar inscripciones en HashSet/Dictionary
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Participante.GetHashCode();
                hash = hash * 23 + Taller.Id.GetHashCode();
                return hash;
            }
        }

        // Sobrescribo ToString para mostrar la inscripción de forma legible
        public override string ToString()
        {
            return $"{Participante.NombreCompleto} -> Taller \"{Taller.Nombre}\"";
        }
    }
}