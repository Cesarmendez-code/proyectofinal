using Microsoft.AspNetCore.Mvc;
using LavadoAuto.Infretruture.Data;
using LavadoAuto.Aplication.Dtos;
using LavadoAuto.Infretruture.Model;

namespace tienda_videojuegos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculoController : ControllerBase
    {
        private readonly LavadoAutosContext _context;

        public VehiculoController(LavadoAutosContext context)
        {
            _context = context;
        }

        // GET: api/Vehiculo
        [HttpGet]
        public IActionResult GetAllVehiculos()
        {
            var vehiculos = _context.Vehiculos.ToList();
            return Ok(vehiculos);
        }

        // GET: api/Vehiculo/5
        [HttpGet("{id}")]
        public IActionResult GetVehiculoById(int id)
        {
            var vehiculo = _context.Vehiculos.FirstOrDefault(e => e.IdVehiculo == id);
            if (vehiculo == null)
                return NotFound($"El vehículo con ID {id} no existe.");

            return Ok(vehiculo);
        }

        // POST: api/Vehiculo
     
        [HttpPost]
        public IActionResult CreateVehiculo([FromBody] VehiculoDto dto)
        {
            // Validar si el cliente existe
            var cliente = _context.Clientes.FirstOrDefault(c => c.IdCliente == dto.IdCliente);

            if (cliente == null)
                return BadRequest($"El cliente con IdCliente = {dto.IdCliente} no existe. Debe crear el cliente primero.");

            var vehiculo = new VehiculoModel
            {
                IdCliente = dto.IdCliente,
                Placa = dto.Placa,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                Tipo = dto.Tipo
            };

            _context.Vehiculos.Add(vehiculo);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetVehiculoById),
                new { id = vehiculo.IdVehiculo },
                vehiculo);
        }

        // PUT: api/Vehiculo/5
        [HttpPut("{id}")]
        public IActionResult UpdateVehiculo(int id,VehiculoDto dto)
        {
            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.IdVehiculo == id);

            if (vehiculo == null)
                return NotFound($"El vehículo con ID {id} no existe.");

            vehiculo.IdCliente = dto.IdCliente;
            vehiculo.Placa = dto.Placa;
            vehiculo.Marca = dto.Marca;
            vehiculo.Modelo = dto.Modelo;
            vehiculo.Tipo = dto.Tipo;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Vehiculo/5
        [HttpDelete("{id}")]
        public IActionResult DeleteVehiculo(int id)
        {
            var vehiculo = _context.Vehiculos.FirstOrDefault(v => v.IdVehiculo == id);

            if (vehiculo == null)
                return NotFound($"El vehículo con ID {id} no existe.");

            _context.Vehiculos.Remove(vehiculo);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
