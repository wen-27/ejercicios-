using System;
using System.Collections.Generic;
using ejercicioApp.utils;

namespace ejercicioApp.utils
{
    public class EstudianteService
    {
        private readonly HashSet<Estudiante> _estudiantes;

        public EstudianteService()
        {
            _estudiantes = new HashSet<Estudiante>();
        }

        public bool RegistrarEstudiante(string codigo, string nombre)
        {
            var estudiante = new Estudiante(codigo.Trim(), nombre.Trim());
            bool agregado = _estudiantes.Add(estudiante);

            return agregado; // true si se agregó, false si era duplicado
        }

        public IEnumerable<Estudiante> ObtenerEstudiantes()
        {
            return _estudiantes;
        }

        public Estudiante BuscarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            string buscado = codigo.Trim();

            foreach (var est in _estudiantes)
            {
                if (string.Equals(est.Codigo, buscado,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return est;
                }
            }

            return null;
        }
    }
}
