using System;
using System.Collections.Generic;

namespace ejercicioApp.utils
{
    public class Grafo
    {
        private readonly Dictionary<string, List<Arista>> _adyacencia =
            new Dictionary<string, List<Arista>>();

        public void AgregarNodo(string nombre)
        {
            if (!_adyacencia.ContainsKey(nombre))
            {
                _adyacencia[nombre] = new List<Arista>();
            }
        }

        public void AgregarArista(string origen, string destino, int consumo)
        {
            if (consumo <= 0)
                throw new ArgumentException("El consumo debe ser positivo.");

            AgregarNodo(origen);
            AgregarNodo(destino);
            _adyacencia[origen].Add(new Arista(destino, consumo));
        }

        public bool ContieneNodo(string? nombre) => nombre != null && _adyacencia.ContainsKey(nombre);

        public (List<string> ruta, int costoTotal) Dijkstra(string origen, string destino)
        {
            if (!ContieneNodo(origen) || !ContieneNodo(destino))
                return (new List<string>(), int.MaxValue);

            var dist = new Dictionary<string, int>();
            // Corregido: Permitimos que el valor del diccionario sea string nulo (string?)
            var previo = new Dictionary<string, string?>(); 
            var visitado = new HashSet<string>();

            foreach (var nodo in _adyacencia.Keys)
            {
                dist[nodo] = int.MaxValue;
                previo[nodo] = null;
            }

            dist[origen] = 0;

            while (true)
            {
                string? actual = null; // Corregido: actual puede empezar siendo null
                int mejorDist = int.MaxValue;

                foreach (var kvp in dist)
                {
                    if (!visitado.Contains(kvp.Key) && kvp.Value < mejorDist)
                    {
                        mejorDist = kvp.Value;
                        actual = kvp.Key;
                    }
                }

                if (actual == null || actual == destino)
                    break;

                visitado.Add(actual);

                foreach (var arista in _adyacencia[actual])
                {
                    if (visitado.Contains(arista.Destino)) continue;

                    int nuevoConsumo = dist[actual] + arista.Consumo;
                    if (nuevoConsumo < dist[arista.Destino])
                    {
                        dist[arista.Destino] = nuevoConsumo;
                        previo[arista.Destino] = actual;
                    }
                }
            }

            if (dist[destino] == int.MaxValue)
                return (new List<string>(), int.MaxValue);

            var ruta = new List<string>();
            string? nodoRuta = destino; 
            while (nodoRuta != null)
            {
                ruta.Add(nodoRuta);
                nodoRuta = previo[nodoRuta];
            }
            ruta.Reverse();

            return (ruta, dist[destino]);
        }
    }
}