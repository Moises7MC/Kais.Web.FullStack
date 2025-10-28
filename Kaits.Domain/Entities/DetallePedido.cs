namespace Kaits.Domain.Entities;

public class DetallePedido
{
	public int Id { get; set; }
	public string CodigoProducto { get; set; } = string.Empty;
	public string DescripcionProducto { get; set; } = string.Empty;
	public int Cantidad { get; set; }
	public decimal PrecioUnitario { get; set; }
	public decimal Subtotal { get; set; }

	// Foreign Keys
	public int PedidoId { get; set; }
	public int ProductoId { get; set; }

	// Navegación
	public virtual Pedido Pedido { get; set; } = null!;
	public virtual Producto Producto { get; set; } = null!;
}