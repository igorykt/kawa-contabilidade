using Kawa.Application.Common;
using Kawa.Application.DTOs;
using Kawa.Domain.Entities;
using Kawa.Domain.Interfaces;
using Kawa.Domain.ValueObjects;
using MediatR;

namespace Kawa.Application.Commands.RegisterNewClient;

public sealed class RegisterNewClientCommandHandler(IClientRepository repository)
    : IRequestHandler<RegisterNewClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(RegisterNewClientCommand cmd, CancellationToken ct)
    {
        if (await repository.EmailExistsAsync(cmd.Email, ct))
            throw new InvalidOperationException($"E-mail '{cmd.Email}' já cadastrado.");

        var client = Client.RegisterNew(
            cmd.Name,
            Email.Create(cmd.Email),
            Phone.Create(cmd.Phone),
            cmd.Cpf,
            cmd.DesiredBusinessType,
            cmd.DesiredBusinessName,
            cmd.MainActivity,
            cmd.City,
            cmd.State,
            cmd.SelectedPlan
        );

        await repository.AddAsync(client, ct);
        await repository.SaveChangesAsync(ct);

        return client.ToDto();
    }
}
