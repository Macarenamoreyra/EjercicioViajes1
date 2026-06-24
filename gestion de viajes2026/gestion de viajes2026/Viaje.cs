using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_de_viajes2026
{
    public class Viaje
    {
        public double Distancia { get; set; }
        public double CargaTransportada { get; set; }
        public DateTime Fecha { get; set; }
        

        public Viaje(double distancia, double cargaTransportada, DateTime fecha)
        {
            Distancia = distancia;
            CargaTransportada = cargaTransportada;
            Fecha = fecha;
        }

    }
}
