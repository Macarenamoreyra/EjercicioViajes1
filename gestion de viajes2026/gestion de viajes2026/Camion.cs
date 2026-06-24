using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_de_viajes2026
{
    public class Camion : Vehiculo  
    {
        public double CapacidadCargaMax { get; set; }
        public override string Tipo { get; }

        public Camion(string patente, double kilometrajeInicial, double capacidadCargaMax): base (patente, kilometrajeInicial)
        {
            CapacidadCargaMax = capacidadCargaMax;
            this.Tipo = "Camión";
        }
    }
}
