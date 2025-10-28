using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kaits.Application.Queries;

namespace Kaits.Web.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
	private readonly IMediator _mediator;
	private readonly ILogger<ProductosController> _logger;

	public ProductosController(IMediator mediator, ILogger<ProductosController> logger)
	{
		_mediator = mediator;
		_logger = logger;
	}

	/// <summary>
	/// Obtiene todos los productos
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetProductos()
	{
		try
		{
			var productos = await _mediator.Send(new GetProductosQuery());
			return Ok(productos);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al obtener los productos");
			return StatusCode(500, new { message = "Error al obtener los productos" });
		}
	}
}