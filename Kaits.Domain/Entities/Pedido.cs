namespace Kaits.Domain.Entities;

public class Pedido
{
	public int Id { get; set; }
	public DateTime FechaOrden { get; set; }
	public string CodigoCliente { get; set; } = string.Empty;
	public decimal PrecioTotal { get; set; }

	// Foreign Key
	public int ClienteId { get; set; }

	// Navegación
	public virtual Cliente Cliente { get; set; } = null!;
	public virtual ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}