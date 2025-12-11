using Microsoft.AspNetCore.Mvc;
using LavadoAuto.Infretruture.Data;
using LavadoAuto.Aplication.Dtos;
using LavadoAuto.Infretruture.Model;
using Microsoft.EntityFrameworkCore;

namespace tienda_videojuegos.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TicketController : ControllerBase
    {
        private readonly LavadoAutosContext _aPIContex;

        public TicketController(LavadoAutosContext aPIContex)
        {
            _aPIContex = aPIContex;
        }

        [HttpGet]
        public IActionResult GetAllTickets()
        {
            var tickets = _aPIContex.Tickets
                .Include(t => t.Cliente)
                .Include(t => t.Empleado)
                .Include(t => t.Vehiculo)
                .Include(t => t.Servicio)
                .ToList();

            var selectTickets = tickets.Select(t => new TicketDto
            {
                IdTicket = t.IdTicket,
                Fecha = t.Fecha,
                Total = t.Total,

                IdCliente = t.IdCliente,
                NombreCliente = t.Cliente.Nombre,
                TelefonoCliente = t.Cliente.Telefono,

                IdEmpleado = t.IdEmpleado,
                NombreEmpleado = t.Empleado.Nombre,
                PuestoEmpleado = t.Empleado.Puesto,

                IdVehiculo = t.IdVehiculo,
                PlacaVehiculo = t.Vehiculo.Placa,
                MarcaVehiculo = t.Vehiculo.Marca,
                ModeloVehiculo = t.Vehiculo.Modelo,

                IdServicio = t.IdServicio,
                NombreServicio = t.Servicio.Nombre,
                TipoServicio = t.Servicio.Tipo,
                PrecioServicio = t.Servicio.Precio
            }).ToList();

            return Ok(selectTickets);
        }

        [HttpGet("{id}")]
        public IActionResult GetTicketById(int id)
        {
            var ticket = _aPIContex.Tickets
                .Include(t => t.Cliente)
                .Include(t => t.Empleado)
                .Include(t => t.Vehiculo)
                .Include(t => t.Servicio)
                .FirstOrDefault(t => t.IdTicket == id);

            if (ticket == null)
            {
                return NotFound();
            }

            var ticketDto = new TicketDto
            {
                IdTicket = ticket.IdTicket,
                Fecha = ticket.Fecha,
                Total = ticket.Total,

                IdCliente = ticket.IdCliente,
                NombreCliente = ticket.Cliente.Nombre,
                TelefonoCliente = ticket.Cliente.Telefono,

                IdEmpleado = ticket.IdEmpleado,
                NombreEmpleado = ticket.Empleado.Nombre,
                PuestoEmpleado = ticket.Empleado.Puesto,

                IdVehiculo = ticket.IdVehiculo,
                PlacaVehiculo = ticket.Vehiculo.Placa,
                MarcaVehiculo = ticket.Vehiculo.Marca,
                ModeloVehiculo = ticket.Vehiculo.Modelo,

                IdServicio = ticket.IdServicio,
                NombreServicio = ticket.Servicio.Nombre,
                TipoServicio = ticket.Servicio.Tipo,
                PrecioServicio = ticket.Servicio.Precio
            };

            return Ok(ticketDto);
        }

        [HttpPost]
        public IActionResult CreateTicket([FromBody] TicketDto ticketDto)
        {
            var ticket = new TicketModel
            {
                Fecha = ticketDto.Fecha,
                Total = ticketDto.Total,
                IdCliente = ticketDto.IdCliente,
                IdEmpleado = ticketDto.IdEmpleado,
                IdVehiculo = ticketDto.IdVehiculo,
                IdServicio = ticketDto.IdServicio
            };

            _aPIContex.Add(ticket);
            _aPIContex.SaveChanges();
            return Ok(ticketDto);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTicket(int id,TicketDto ticketDto)
        {
            var ticket = _aPIContex.Tickets.FirstOrDefault(t => t.IdTicket == id);
            if (ticket == null)
            {
                return NotFound($"{id} no encontrado");
            }

            ticket.Fecha = ticketDto.Fecha;
            ticket.Total = ticketDto.Total;
            ticket.IdCliente = ticketDto.IdCliente;
            ticket.IdEmpleado = ticketDto.IdEmpleado;
            ticket.IdVehiculo = ticketDto.IdVehiculo;
            ticket.IdServicio = ticketDto.IdServicio;

            _aPIContex.Tickets.Update(ticket);
            _aPIContex.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTicket(int id)
        {
            var ticket = _aPIContex.Tickets.FirstOrDefault(t => t.IdTicket == id);
            if (ticket == null)
                return NotFound($"{id} no encontrado");

            _aPIContex.Tickets.Remove(ticket);
            _aPIContex.SaveChanges();
            return NoContent();
        }
    }
}