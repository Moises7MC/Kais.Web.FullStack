using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kaits.Application.Commands;
using Kaits.Application.DTOs;

namespace Kaits.Web.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly ILogger<PedidosController> _logger;

	public PedidosController(IMediator mediator, ILogger<PedidosController> logger)
	{
		_mediator = mediator;
		_logger = logger;
	}

	/// <summary>
	/// Crea un nuevo pedido con sus detalles
	/// </summary>
	[HttpPost]
	[ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoDto pedidoDto)
	{
		try
		{
			var command = new CrearPedidoCommand
			{
				ClienteId = pedidoDto.ClienteId,
				Detalles = pedidoDto.Detalles
			};

			var resultado = await _mediator.Send(command);

			return CreatedAtAction(
				nameof(CrearPedido),
				new { id = resultado.Id },
				resultado);
		}
		catch (InvalidOperationException ex)
		{
			_logger.LogWarning(ex, "Validación de negocio falló al crear pedido");
			return BadRequest(new { message = ex.Message });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al crear el pedido");
			return StatusCode(500, new { message = "Error interno al procesar el pedido" });
		}
	}
}