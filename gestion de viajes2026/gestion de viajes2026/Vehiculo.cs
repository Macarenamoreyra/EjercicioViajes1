using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_de_viajes2026
{
    public abstract class Vehiculo
    {
        public string Patente { get; set; }
        public double Kilometraje { get; protected set; }
        public List<Viaje> Viajes { get; private set; }
        public abstract string Tipo { get; }

        public Vehiculo(string patente, double kilometrajeInicial)
        {
            Patente = patente.ToUpper();
            Kilometraje = kilometrajeInicial;
            Viajes = new List<Viaje>();
        }

        public virtual void AgregarViaje(Viaje viaje)
        {
            Viajes.Add(viaje);
            Kilometraje += viaje.Distancia; 
        }

        public double CalcularDistanciaTotal()
        {
            double total = 0;
            foreach (var v in Viajes)
            {
                total += v.Distancia;
            }
            return total;
        }

        public double CalcularCargaTotal()
        {
            double total = 0;
            foreach (var v in Viajes)
            {
                total += v.CargaTransportada;
            }
            return total;
        }
    }
}
