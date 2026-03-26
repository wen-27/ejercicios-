using System;
using System.Collections.Generic;

namespace ejercicioApp.utils
{
    public class Arista
    {
        public string Destino { get; }
        public int Consumo { get; }

        public Arista(string destino, int consumo)
        {
            Destino = destino;
            Consumo = consumo;
        }
    }
}