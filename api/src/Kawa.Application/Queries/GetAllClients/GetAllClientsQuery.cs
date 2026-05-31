using Kawa.Application.DTOs;
using Kawa.Domain.Enums;
using MediatR;

namespace Kawa.Application.Queries.GetAllClients;

public sealed record GetAllClientsQuery(ClientType? FilterType = null) : IRequest<IReadOnlyList<ClientDto>>;
