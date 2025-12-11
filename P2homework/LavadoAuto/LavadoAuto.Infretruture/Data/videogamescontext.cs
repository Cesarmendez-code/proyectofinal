using Microsoft.EntityFrameworkCore;
using LavadoAuto.Infretruture.Model;

namespace LavadoAuto.Infretruture.Data
{
    public class LavadoAutosContext : DbContext
    {
        public LavadoAutosContext(DbContextOptions<LavadoAutosContext> options) : base(options)
        {
        }

        public DbSet<ClienteModel> Clientes { get; set; }
        public DbSet<EmpleadoModel> Empleados { get; set; }
        public DbSet<ServicioModel> Servicios { get; set; }
        public DbSet<VehiculoModel> Vehiculos { get; set; }
        public DbSet<TicketModel> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar precisión de decimales
            modelBuilder.Entity<EmpleadoModel>()
                .Property(e => e.SueldoPorHora)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ServicioModel>()
                .Property(s => s.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TicketModel>()
                .Property(t => t.Total)
                .HasPrecision(18, 2);

            // SOLUCIÓN AL PROBLEMA DE CASCADAS MÚLTIPLES
            // Cambiar el comportamiento de eliminación en cascada para evitar ciclos

            // Ticket -> Cliente: Mantener CASCADE
            modelBuilder.Entity<TicketModel>()
                .HasOne(t => t.Cliente)
                .WithMany()
                .HasForeignKey(t => t.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Ticket -> Vehiculo: Cambiar a NO ACTION
            modelBuilder.Entity<TicketModel>()
                .HasOne(t => t.Vehiculo)
                .WithMany()
                .HasForeignKey(t => t.IdVehiculo)
                .OnDelete(DeleteBehavior.NoAction);

            // Ticket -> Empleado: Mantener CASCADE
            modelBuilder.Entity<TicketModel>()
                .HasOne(t => t.Empleado)
                .WithMany()
                .HasForeignKey(t => t.IdEmpleado)
                .OnDelete(DeleteBehavior.Cascade);

            // Ticket -> Servicio: Mantener CASCADE
            modelBuilder.Entity<TicketModel>()
                .HasOne(t => t.Servicio)
                .WithMany()
                .HasForeignKey(t => t.IdServicio)
                .OnDelete(DeleteBehavior.Cascade);

            // Vehiculo -> Cliente: Mantener CASCADE
            modelBuilder.Entity<VehiculoModel>()
                .HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}