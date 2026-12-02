using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Usaditos2026.BD.Datos.Entity;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.BD.Datos
{
    public class AppDbContext : DbContext
    {
        public DbSet<Carrito> Carritos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<ItemCarrito> ItemsCarrito { get; set; }
        public DbSet<ItemPedido> ItemsPedido { get; set; }
        public DbSet<LiquidacionConsignacion> LiquidacionesConsignacion { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedora> Proveedoras { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(c => c.Rol)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue(RolConstantes.Cliente);
            });

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.Property(c => c.PorcentajeConsignante)
                    .HasPrecision(5, 2)
                    .HasDefaultValue(ConsignacionConstantes.PorcentajeIndumentaria);
            });

            modelBuilder.Entity<Proveedora>(entity =>
            {
                entity.Property(p => p.NumeroProveedora).IsRequired().HasMaxLength(20);
                entity.HasIndex(p => p.NumeroProveedora).IsUnique();
                entity.Property(p => p.NombreCompleto).IsRequired().HasMaxLength(120);
                entity.Property(p => p.WhatsApp).IsRequired().HasMaxLength(30);
                entity.Property(p => p.Alias).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Observaciones).HasMaxLength(500);
                entity.Property(p => p.Activa).HasDefaultValue(true);
                entity.Property(p => p.FechaAlta).IsRequired();
            });

            modelBuilder.Entity<LiquidacionConsignacion>(entity =>
            {
                entity.Property(l => l.MontoTotal).HasPrecision(18, 2);
                entity.Property(l => l.Observaciones).HasMaxLength(500);
                entity.Property(l => l.FechaPago).IsRequired();

                entity.HasOne(l => l.Proveedora)
                    .WithMany(p => p.Liquidaciones)
                    .HasForeignKey(l => l.ProveedoraId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(p => p.ImagenUrl).HasMaxLength(300);
                entity.Property(p => p.Talle).IsRequired().HasMaxLength(TalleConstantes.LongitudMaxima);
                entity.Property(p => p.Estado).HasConversion<string>().IsRequired().HasMaxLength(20);
                entity.Property(p => p.Observaciones).HasMaxLength(300);
                entity.Property(p => p.FechaAlta).IsRequired();
                entity.Property(p => p.Precio).HasPrecision(18, 2);
                entity.Property(p => p.PorcentajeConsignante).HasPrecision(5, 2);

                entity.HasOne(p => p.Proveedora)
                    .WithMany(pr => pr.Productos)
                    .HasForeignKey(p => p.ProveedoraId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ItemCarrito>()
                .Property(i => i.PrecioUnitario).HasPrecision(18, 2);

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.Property(p => p.Total).HasPrecision(18, 2);
                entity.Property(p => p.TelefonoContacto)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasDefaultValue(string.Empty);
                entity.Property(p => p.TipoEntrega)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue(TipoEntrega.Retiro);
                entity.Property(p => p.DireccionEnvio).HasMaxLength(300);
                entity.Property(p => p.NotaCliente).HasMaxLength(500);
                entity.Property(p => p.MetodoPago)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue(MetodoPago.Efectivo);
                entity.Property(p => p.EstadoPago)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue(EstadoPago.Pendiente);
            });

            modelBuilder.Entity<ItemPedido>(entity =>
            {
                // El nombre y el precio se copian al confirmar: son un snapshot, no un puntero al producto.
                entity.Property(i => i.NombreProducto).IsRequired().HasMaxLength(200);
                entity.Property(i => i.PrecioUnitario).HasPrecision(18, 2);
                entity.Property(i => i.PorcentajeConsignanteAplicado).HasPrecision(5, 2);
                entity.Property(i => i.MontoProveedora).HasPrecision(18, 2);

                entity.HasOne(i => i.Pedido)
                    .WithMany(p => p.Items)
                    .HasForeignKey(i => i.PedidoId);

                // Restrict evita borrar un producto que aparece en el historial de pedidos.
                entity.HasOne(i => i.Producto)
                    .WithMany(p => p.ItemsPedido)
                    .HasForeignKey(i => i.ProductoId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Restrict garantiza la integridad histórica de cada liquidación mensual registrada.
                entity.HasOne(i => i.LiquidacionConsignacion)
                    .WithMany(l => l.ItemsIncluidos)
                    .HasForeignKey(i => i.LiquidacionConsignacionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
