using Kawa.Application.Common;
using Kawa.Application.DTOs;
using Kawa.Domain.Interfaces;
using MediatR;

namespace Kawa.Application.Queries.GetClientById;

public sealed class GetClientByIdQueryHandler(IClientRepository repository)
    : IRequestHandler<GetClientByIdQuery, ClientDto?>
{
    public async Task<ClientDto?> Handle(GetClientByIdQuery query, CancellationToken ct)
    {
        var client = await repository.GetByIdAsync(query.Id, ct);
        return client?.ToDto();
    }
}
