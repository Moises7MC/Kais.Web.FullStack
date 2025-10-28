using MediatR;
using Microsoft.EntityFrameworkCore;
using Kaits.Application.DTOs;
using Kaits.Application.Queries;
using Kaits.Infrastructure.Persistence;

namespace Kaits.Application.Handlers;

public class GetProductosQueryHandler : IRequestHandler<GetProductosQuery, List<ProductoDto>>
{
	private readonly KaitsDbContext _context;

	public GetProductosQueryHandler(KaitsDbContext context)
	{
		_context = context;
	}

	public async Task<List<ProductoDto>> Handle(
		GetProductosQuery request,
		CancellationToken cancellationToken)
	{
		return await _context.Productos
			.Select(p => new ProductoDto
			{
				Id = p.Id,
				CodigoProducto = p.CodigoProducto,
				Descripcion = p.Descripcion,
				PrecioUnitario = p.PrecioUnitario
			})
			.ToListAsync(cancellationToken);
	}
}