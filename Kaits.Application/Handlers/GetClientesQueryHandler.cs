using MediatR;
using Microsoft.EntityFrameworkCore;
using Kaits.Application.DTOs;
using Kaits.Application.Queries;
using Kaits.Infrastructure.Persistence;

namespace Kaits.Application.Handlers;

public class GetClientesQueryHandler : IRequestHandler<GetClientesQuery, List<ClienteDto>>
{
	private readonly KaitsDbContext _context;

	public GetClientesQueryHandler(KaitsDbContext context)
	{
		_context = context;
	}

	public async Task<List<ClienteDto>> Handle(
		GetClientesQuery request,
		CancellationToken cancellationToken)
	{
		return await _context.Clientes
			.Select(c => new ClienteDto
			{
				Id = c.Id,
				CodigoCliente = c.CodigoCliente,
				NombreCompleto = c.NombreCompleto,
				DNI = c.DNI
			})
			.ToListAsync(cancellationToken);
	}
}