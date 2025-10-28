namespace Kaits.Domain.Entities;

public class Producto
{
	public int Id { get; set; }
	public string CodigoProducto { get; set; } = string.Empty;
	public string Descripcion { get; set; } = string.Empty;
	public decimal PrecioUnitario { get; set; }

	// Navegación
	public virtual ICollection<DetallePedido> DetallesPedidos { get; set; } = new List<DetallePedido>();
}