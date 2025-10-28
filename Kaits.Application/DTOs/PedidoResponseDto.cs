namespace Kaits.Application.DTOs;

public class PedidoResponseDto
{
	public int Id { get; set; }
	public DateTime FechaOrden { get; set; }
	public string CodigoCliente { get; set; } = string.Empty;
	public string NombreCliente { get; set; } = string.Empty;
	public decimal PrecioTotal { get; set; }
	public List<DetalleResponseDto> Detalles { get; set; } = new();
}

public class DetalleResponseDto
{
	public int Id { get; set; }
	public string CodigoProducto { get; set; } = string.Empty;
	public string DescripcionProducto { get; set; } = string.Empty;
	public int Cantidad { get; set; }
	public decimal PrecioUnitario { get; set; }
	public decimal Subtotal { get; set; }
}