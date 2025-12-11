using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LavadoAuto.Aplication.Dtos
{
    public class TicketDto
    {
        public int IdTicket { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // Relación con Cliente
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string TelefonoCliente { get; set; }

        // Relación con Empleado
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string PuestoEmpleado { get; set; }

        // Relación con Vehículo
        public int IdVehiculo { get; set; }
        public string PlacaVehiculo { get; set; }
        public string MarcaVehiculo { get; set; }
        public string ModeloVehiculo { get; set; }

        // Relación con Servicio
        public int IdServicio { get; set; }
        public string NombreServicio { get; set; }
        public string TipoServicio { get; set; }
        public decimal PrecioServicio { get; set; }
    }
}