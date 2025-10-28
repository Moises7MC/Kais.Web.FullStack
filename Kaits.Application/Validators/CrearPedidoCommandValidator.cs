using FluentValidation;
using Kaits.Application.Commands;

namespace Kaits.Application.Validators;

public class CrearPedidoCommandValidator : AbstractValidator<CrearPedidoCommand>
{
	public CrearPedidoCommandValidator()
	{
		RuleFor(x => x.ClienteId)
			.GreaterThan(0)
			.WithMessage("El ID del cliente debe ser mayor a 0");

		RuleFor(x => x.Detalles)
			.NotEmpty()
			.WithMessage("Debe agregar al menos un producto al pedido");

		RuleForEach(x => x.Detalles)
			.SetValidator(new DetallePedidoDtoValidator());
	}
}