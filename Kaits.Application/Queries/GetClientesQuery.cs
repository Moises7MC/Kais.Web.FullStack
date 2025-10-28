using MediatR;
using Kaits.Application.DTOs;

namespace Kaits.Application.Queries;

public class GetClientesQuery : IRequest<List<ClienteDto>>
{
}