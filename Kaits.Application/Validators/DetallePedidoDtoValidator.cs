using FluentValidation;
using Kaits.Application.DTOs;

namespace Kaits.Application.Validators;

public class DetallePedidoDtoValidator : AbstractValidator<DetallePedidoDto>
{
	public DetallePedidoDtoValidator()
	{
		RuleFor(x => x.ProductoId)
			.GreaterThan(0)
			.WithMessage("El ID del producto debe ser mayor a 0");

		RuleFor(x => x.Cantidad)
			.GreaterThan(0)
			.WithMessage("La cantidad debe ser mayor a 0");
	}
}