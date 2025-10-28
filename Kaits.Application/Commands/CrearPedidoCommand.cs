using MediatR;
using Kaits.Application.DTOs;

namespace Kaits.Application.Commands;

public class CrearPedidoCommand : IRequest<PedidoResponseDto>
{
	public int ClienteId { get; set; }
	public List<DetallePedidoDto> Detalles { get; set; } = new();
}