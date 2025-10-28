using Microsoft.EntityFrameworkCore;
using Kaits.Domain.Entities;

namespace Kaits.Infrastructure.Persistence;

public class KaitsDbContext : DbContext
{
	public KaitsDbContext(DbContextOptions<KaitsDbContext> options) : base(options)
	{
	}

	public DbSet<Cliente> Clientes { get; set; } = null!;
	public DbSet<Producto> Productos { get; set; } = null!;
	public DbSet<Pedido> Pedidos { get; set; } = null!;
	public DbSet<DetallePedido> DetallesPedidos { get; set; } = null!;

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Configuración de Cliente
		modelBuilder.Entity<Cliente>(entity =>
		{
			entity.ToTable("Clientes");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.CodigoCliente)
				.IsRequired()
				.HasMaxLength(20);
			entity.Property(e => e.NombreCompleto)
				.IsRequired()
				.HasMaxLength(200);
			entity.Property(e => e.DNI)
				.IsRequired()
				.HasMaxLength(20);

			entity.HasIndex(e => e.CodigoCliente).IsUnique();
			entity.HasIndex(e => e.DNI).IsUnique();
		});

		// Configuración de Producto
		modelBuilder.Entity<Producto>(entity =>
		{
			entity.ToTable("Productos");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.CodigoProducto)
				.IsRequired()
				.HasMaxLength(20);
			entity.Property(e => e.Descripcion)
				.IsRequired()
				.HasMaxLength(500);
			entity.Property(e => e.PrecioUnitario)
				.HasPrecision(18, 2);

			entity.HasIndex(e => e.CodigoProducto).IsUnique();
		});

		// Configuración de Pedido
		modelBuilder.Entity<Pedido>(entity =>
		{
			entity.ToTable("Pedidos");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.FechaOrden)
				.IsRequired();
			entity.Property(e => e.CodigoCliente)
				.IsRequired()
				.HasMaxLength(20);
			entity.Property(e => e.PrecioTotal)
				.HasPrecision(18, 2);

			// Relación con Cliente
			entity.HasOne(e => e.Cliente)
				.WithMany(c => c.Pedidos)
				.HasForeignKey(e => e.ClienteId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		// Configuración de DetallePedido
		modelBuilder.Entity<DetallePedido>(entity =>
		{
			entity.ToTable("DetallesPedidos");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.CodigoProducto)
				.IsRequired()
				.HasMaxLength(20);
			entity.Property(e => e.DescripcionProducto)
				.IsRequired()
				.HasMaxLength(500);
			entity.Property(e => e.Cantidad)
				.IsRequired();
			entity.Property(e => e.PrecioUnitario)
				.HasPrecision(18, 2);
			entity.Property(e => e.Subtotal)
				.HasPrecision(18, 2);

			// Relación con Pedido
			entity.HasOne(e => e.Pedido)
				.WithMany(p => p.Detalles)
				.HasForeignKey(e => e.PedidoId)
				.OnDelete(DeleteBehavior.Cascade);

			// Relación con Producto
			entity.HasOne(e => e.Producto)
				.WithMany(p => p.DetallesPedidos)
				.HasForeignKey(e => e.ProductoId)
				.OnDelete(DeleteBehavior.Restrict);
		});
	}
}