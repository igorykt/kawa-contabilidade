using Kawa.Application.DTOs;
using MediatR;

namespace Kawa.Application.Queries.GetClientById;

public sealed record GetClientByIdQuery(Guid Id) : IRequest<ClientDto?>;
