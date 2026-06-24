using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_de_viajes2026
{
   public class Furgoneta : Vehiculo
    {
        public override string Tipo { get; }

        public Furgoneta(string patente, double kilometrajeInicial)
            : base(patente, kilometrajeInicial)
        {
            this.Tipo = "Furgoneta";
        }
    }
}
