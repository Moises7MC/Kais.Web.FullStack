using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kaits.Application.Queries;

namespace Kaits.Web.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly ILogger<ClientesController> _logger;

	public ClientesController(IMediator mediator, ILogger<ClientesController> logger)
	{
		_mediator = mediator;
		_logger = logger;
	}

	/// <summary>
	/// Obtiene todos los clientes
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetClientes()
	{
		try
		{
			var clientes = await _mediator.Send(new GetClientesQuery());
			return Ok(clientes);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al obtener los clientes");
			return StatusCode(500, new { message = "Error al obtener los clientes" });
		}
	}
}