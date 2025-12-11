using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LavadoAuto.Infretruture.Model
{
    public class TicketModel
    {
        [Key]
        public int IdTicket { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Total { get; set; }

        // Foreign Keys
        public int IdCliente { get; set; }
        public int IdVehiculo { get; set; }
        public int IdServicio { get; set; }
        public int IdEmpleado { get; set; }

        // Navigation Properties
        [ForeignKey("IdCliente")]
        public ClienteModel Cliente { get; set; }

        [ForeignKey("IdVehiculo")]
        public VehiculoModel Vehiculo { get; set; }

        [ForeignKey("IdEmpleado")]
        public EmpleadoModel Empleado { get; set; }

        [ForeignKey("IdServicio")]
        public ServicioModel Servicio { get; set; }

        // Constructores
        public TicketModel(int idTicket, DateTime fecha, decimal total, int idCliente, int idVehiculo, int idServicio, int idEmpleado)
        {
            IdTicket = idTicket;
            Fecha = fecha;
            Total = total;
            IdCliente = idCliente;
            IdVehiculo = idVehiculo;
            IdServicio = idServicio;
            IdEmpleado = idEmpleado;
        }

        public TicketModel()
        {
        }
    }
}