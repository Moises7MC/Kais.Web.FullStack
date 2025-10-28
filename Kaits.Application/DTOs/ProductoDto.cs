namespace Kaits.Application.DTOs;

public class ProductoDto
{
	public int Id { get; set; }
	public string CodigoProducto { get; set; } = string.Empty;
	public string Descripcion { get; set; } = string.Empty;
	public decimal PrecioUnitario { get; set; }
}