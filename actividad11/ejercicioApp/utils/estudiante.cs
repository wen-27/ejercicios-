using System;

namespace ejercicioApp.utils
{
    public class Estudiante
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public Estudiante(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        public override bool Equals(object obj)
        {
            if (obj is Estudiante otro)
            {
                return string.Equals(
                    this.Codigo,
                    otro.Codigo,
                    StringComparison.OrdinalIgnoreCase
                );
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (Codigo ?? string.Empty)
                .ToUpperInvariant()
                .GetHashCode();
        }

        public override string ToString()
        {
            return $"Código: {Codigo} | Nombre: {Nombre}";
        }
    }
}
