namespace Kaits.Domain.Entities;

public class Cliente
{
	public int Id { get; set; }
	public string CodigoCliente { get; set; } = string.Empty;
	public string NombreCompleto { get; set; } = string.Empty;
	public string DNI { get; set; } = string.Empty;

	// Navegación
	public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}