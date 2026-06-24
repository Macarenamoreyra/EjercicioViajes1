using gestion_de_viajes2026;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program_viajes
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();

            Console.WriteLine("¡Bienvenido!");
            int opcion = 0;

            while (true)
            {
                Console.WriteLine("\n--- SISTEMA GESTIÓN DE VIAJES ---");
                Console.WriteLine("1. Agregar un vehículo");
                Console.WriteLine("2. Registrar un viaje para un vehículo");
                Console.WriteLine("3. Show/Mostrar información de un vehículo");
                Console.WriteLine("4. Mostrar flota y estadísticas generales");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    continue;
                }

                Console.Clear();

                if (opcion == 5)
                {
                    break;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarVehiculo(listaVehiculos);
                        break;
                    case 2:
                        RegistrarViaje(listaVehiculos);
                        break;
                    case 3:
                        MostrarVehiculo(listaVehiculos);
                        break;
                    case 4:
                        MostrarFlotaYEstadisticas(listaVehiculos);
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }

            Console.WriteLine("Cierre SISTEMA GESTIÓN DE VIAJES. ¡Hasta luego!");
        }

    
        static void AgregarVehiculo(List<Vehiculo> lista)
        {
            Console.WriteLine("--- AGREGAR VEHÍCULO ---");
            Console.Write("Ingrese la patente: ");
            string patente = Console.ReadLine().Trim().ToUpper();

            
            if (lista.Exists(v => v.Patente == patente))
            {
                Console.WriteLine("Error: Ya existe un vehículo registrado con esa patente.");
                return;
            }

            Console.Write("Ingrese el kilometraje inicial: ");
            double kmInicial = double.Parse(Console.ReadLine());

            Console.WriteLine("Seleccione el tipo de vehículo:");
            Console.WriteLine("1. Camión");
            Console.WriteLine("2. Furgoneta");
            Console.WriteLine("3. Motocicleta");
            Console.Write("Opción: ");
            int tipo = int.Parse(Console.ReadLine());

            switch (tipo)
            {
                case 1:
                    Console.Write("Ingrese la capacidad de carga máxima (kg): ");
                    double cargaMax = double.Parse(Console.ReadLine());
                    lista.Add(new Camion(patente, kmInicial, cargaMax));
                    Console.WriteLine("Camión agregado con éxito.");
                    break;
                case 2:
                    lista.Add(new Furgoneta(patente, kmInicial));
                    Console.WriteLine("Furgoneta agregada con éxito.");
                    break;
                case 3:
                    lista.Add(new Motocicleta(patente, kmInicial));
                    Console.WriteLine("Motocicleta agregada con éxito.");
                    break;
                default:
                    Console.WriteLine("Tipo de vehículo no válido. Operación cancelada.");
                    break;
            }
        }

       
        static void RegistrarViaje(List<Vehiculo> lista)
        {
            Console.WriteLine("--- REGISTRAR VIAJE ---");
            Console.Write("Ingrese la patente del vehículo: ");
            string patente = Console.ReadLine().Trim().ToUpper();

            Vehiculo vehiculo = lista.Find(v => v.Patente == patente);

            if (vehiculo == null)
            {
                Console.WriteLine("Vehículo no encontrado.");
                return;
            }

            Console.Write("Ingrese la distancia recorrida (km): ");
            double distancia = double.Parse(Console.ReadLine());

            double carga = 0;
            if (vehiculo is Camion)
            {
                Console.Write("Ingrese la carga transportada (kg): ");
                carga = double.Parse(Console.ReadLine());

                
                if (carga > ((Camion)vehiculo).CapacidadCargaMax)
                {
                    Console.WriteLine("Advertencia: ¡La carga supera la capacidad máxima del camión!");
                }
            }

            Console.Write("Ingrese la fecha del viaje (AAAA-MM-DD) o presione Enter para hoy: ");
            string fechaInput = Console.ReadLine();
            DateTime fecha = string.IsNullOrEmpty(fechaInput) ? DateTime.Now : DateTime.Parse(fechaInput);

         
            Viaje nuevoViaje = new Viaje(distancia, carga, fecha);
            vehiculo.AgregarViaje(nuevoViaje);

            Console.WriteLine("Viaje registrado con éxito y kilometraje actualizado");
        }

       
        static void MostrarVehiculo(List<Vehiculo> lista)
        {
            Console.WriteLine("DETALLE DE VEHÍCULO ");
            Console.Write("Ingrese la patente a buscar: ");
            string patente = Console.ReadLine().Trim().ToUpper();

            Vehiculo v = lista.Find(x => x.Patente == patente);

            if (v == null)
            {
                Console.WriteLine("Vehículo no encontrado");
                return;
            }

            Console.WriteLine($"\nTipo: {v.Tipo}");
            Console.WriteLine($"Patente: {v.Patente}");
            Console.WriteLine($"Kilometraje Actual: {v.Kilometraje} km");
            Console.WriteLine($"Cantidad de viajes: {v.Viajes.Count}");
            Console.WriteLine($"Distancia total recorrida en viajes: {v.CalcularDistanciaTotal()} km");

            if (v is Camion camion)
            {
                Console.WriteLine($"Capacidad máxima de carga: {camion.CapacidadCargaMax} kg");
                Console.WriteLine($"Carga total transportada: {v.CalcularCargaTotal()} kg");
            }
        }

  
        static void MostrarFlotaYEstadisticas(List<Vehiculo> lista)
        {
            Console.WriteLine("--- RESUMEN DE FLOTA Y ESTADÍSTICAS ---");

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay vehículos registrados en el sistema.");
                return;
            }

            double totalFlotaKm = 0;
            double totalFlotaCarga = 0;

            Console.WriteLine("\nListado de Vehículos:");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var v in lista)
            {
                double kmViajes = v.CalcularDistanciaTotal();
                double cargaViajes = v.CalcularCargaTotal();

                totalFlotaKm += kmViajes;
                totalFlotaCarga += cargaViajes;

                Console.Write($"[{v.Tipo}] Patente: {v.Patente} | Km: {v.Kilometraje} | Viajes: {v.Viajes.Count} | Dist. Viajes: {kmViajes} km");
                if (v is Camion)
                {
                    Console.Write($" | Carga total: {cargaViajes} kg");
                }
                Console.WriteLine();
            }
            Console.WriteLine("------------------------------------------------------------");

         
            Console.WriteLine("\nEstadísticas Generales:");
            Console.WriteLine($"Cantidad total de vehículos: {lista.Count}");
            Console.WriteLine($"Distancia total recorrida por la flota (en viajes): {totalFlotaKm} km");
            Console.WriteLine($"Carga total transportada por la flota: {totalFlotaCarga} kg");

        }
    }
}
