using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LavadoAuto.Aplication.Dtos
{
    
    
        public class VehiculoDto
        {
            public int IdVehiculo { get; set; }
            public int IdCliente { get; set; }
            public string Placa { get; set; }
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string Tipo { get; set; }
        }
    }


