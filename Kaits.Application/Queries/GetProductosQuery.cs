using MediatR;
using Kaits.Application.DTOs;

namespace Kaits.Application.Queries;

public class GetProductosQuery : IRequest<List<ProductoDto>>
{
}