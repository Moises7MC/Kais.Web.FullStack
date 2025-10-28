namespace Kaits.Application.DTOs;

public class ClienteDto
{
	public int Id { get; set; }
	public string CodigoCliente { get; set; } = string.Empty;
	public string NombreCompleto { get; set; } = string.Empty;
	public string DNI { get; set; } = string.Empty;
}