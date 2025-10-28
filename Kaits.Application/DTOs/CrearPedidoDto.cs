namespace Kaits.Application.DTOs;

public class CrearPedidoDto
{
	public int ClienteId { get; set; }
	public List<DetallePedidoDto> Detalles { get; set; } = new();
}

public class DetallePedidoDto
{
	public int ProductoId { get; set; }
	public int Cantidad { get; set; }
}