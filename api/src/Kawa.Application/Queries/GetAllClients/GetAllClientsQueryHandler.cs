using Kawa.Application.Common;
using Kawa.Application.DTOs;
using Kawa.Domain.Interfaces;
using MediatR;

namespace Kawa.Application.Queries.GetAllClients;

public sealed class GetAllClientsQueryHandler(IClientRepository repository)
    : IRequestHandler<GetAllClientsQuery, IReadOnlyList<ClientDto>>
{
    public async Task<IReadOnlyList<ClientDto>> Handle(GetAllClientsQuery query, CancellationToken ct)
    {
        var clients = query.FilterType.HasValue
            ? await repository.GetByTypeAsync(query.FilterType.Value, ct)
            : await repository.GetAllAsync(ct);

        return clients.Select(c => c.ToDto()).ToList();
    }
}
