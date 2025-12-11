using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavadoAuto.Infretruture.Model
{
    public class VehiculoModel
    {
        [Key]
        public int IdVehiculo { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Tipo { get; set; }

        // FK correcta apuntando a IdCliente
        public int IdCliente { get; set; }

        [ForeignKey("IdCliente")]
       
        public ClienteModel Cliente { get; set; }

        public List<TicketModel>? Tickets { get; set; }

        public VehiculoModel(int idVehiculo, string placa, string marca, string modelo, string tipo)
        {
            IdVehiculo = idVehiculo;
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Tipo = tipo;
        }

        public VehiculoModel() { }
    }
}
