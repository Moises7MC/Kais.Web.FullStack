using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Kaits.Application.Commands;
using Kaits.Application.DTOs;
using Kaits.Domain.Entities;
using Kaits.Infrastructure.Persistence;

namespace Kaits.Application.Handlers;

public class CrearPedidoCommandHandler : IRequestHandler<CrearPedidoCommand, PedidoResponseDto>
{
	private readonly KaitsDbContext _context;
	private readonly ILogger<CrearPedidoCommandHandler> _logger;

	public CrearPedidoCommandHandler(
		KaitsDbContext context,
		ILogger<CrearPedidoCommandHandler> logger)
	{
		_context = context;
		_logger = logger;
	}

	public async Task<PedidoResponseDto> Handle(
		CrearPedidoCommand request,
		CancellationToken cancellationToken)
	{
		using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

		try
		{
			// Validar que el cliente existe
			var cliente = await _context.Clientes
				.FirstOrDefaultAsync(c => c.Id == request.ClienteId, cancellationToken);

			if (cliente == null)
			{
				throw new InvalidOperationException($"Cliente con ID {request.ClienteId} no encontrado");
			}

			// Validar que todos los productos existen y obtener sus precios
			var productosIds = request.Detalles.Select(d => d.ProductoId).ToList();
			var productos = await _context.Productos
				.Where(p => productosIds.Contains(p.Id))
				.ToListAsync(cancellationToken);

			if (productos.Count != productosIds.Distinct().Count())
			{
				throw new InvalidOperationException("Uno o más productos no existen");
			}

			// Crear el pedido
			var pedido = new Pedido
			{
				FechaOrden = DateTime.Now,
				ClienteId = cliente.Id,
				CodigoCliente = cliente.CodigoCliente,
				PrecioTotal = 0
			};

			_context.Pedidos.Add(pedido);
			await _context.SaveChangesAsync(cancellationToken);

			// Crear los detalles y calcular el total
			decimal total = 0;
			var detalles = new List<DetallePedido>();

			foreach (var detalleDto in request.Detalles)
			{
				var producto = productos.First(p => p.Id == detalleDto.ProductoId);
				var subtotal = producto.PrecioUnitario * detalleDto.Cantidad;

				var detalle = new DetallePedido
				{
					PedidoId = pedido.Id,
					ProductoId = producto.Id,
					CodigoProducto = producto.CodigoProducto,
					DescripcionProducto = producto.Descripcion,
					Cantidad = detalleDto.Cantidad,
					PrecioUnitario = producto.PrecioUnitario,
					Subtotal = subtotal
				};

				detalles.Add(detalle);
				total += subtotal;
			}

			_context.DetallesPedidos.AddRange(detalles);

			// Actualizar el total del pedido
			pedido.PrecioTotal = total;

			await _context.SaveChangesAsync(cancellationToken);
			await transaction.CommitAsync(cancellationToken);

			_logger.LogInformation("Pedido {PedidoId} creado exitosamente", pedido.Id);

			// Retornar el resultado
			return new PedidoResponseDto
			{
				Id = pedido.Id,
				FechaOrden = pedido.FechaOrden,
				CodigoCliente = pedido.CodigoCliente,
				NombreCliente = cliente.NombreCompleto,
				PrecioTotal = pedido.PrecioTotal,
				Detalles = detalles.Select(d => new DetalleResponseDto
				{
					Id = d.Id,
					CodigoProducto = d.CodigoProducto,
					DescripcionProducto = d.DescripcionProducto,
					Cantidad = d.Cantidad,
					PrecioUnitario = d.PrecioUnitario,
					Subtotal = d.Subtotal
				}).ToList()
			};
		}
		catch (Exception ex)
		{
			await transaction.RollbackAsync(cancellationToken);
			_logger.LogError(ex, "Error al crear el pedido");
			throw;
		}
	}
}