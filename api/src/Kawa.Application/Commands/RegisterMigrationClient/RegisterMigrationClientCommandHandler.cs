using Kawa.Application.Common;
using Kawa.Application.DTOs;
using Kawa.Domain.Entities;
using Kawa.Domain.Interfaces;
using Kawa.Domain.ValueObjects;
using MediatR;

namespace Kawa.Application.Commands.RegisterMigrationClient;

public sealed class RegisterMigrationClientCommandHandler(IClientRepository repository)
    : IRequestHandler<RegisterMigrationClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(RegisterMigrationClientCommand cmd, CancellationToken ct)
    {
        if (await repository.EmailExistsAsync(cmd.Email, ct))
            throw new InvalidOperationException($"E-mail '{cmd.Email}' já cadastrado.");

        if (await repository.CnpjExistsAsync(cmd.Cnpj, ct))
            throw new InvalidOperationException($"CNPJ '{cmd.Cnpj}' já cadastrado.");

        var client = Client.RegisterMigration(
            cmd.Name,
            Email.Create(cmd.Email),
            Phone.Create(cmd.Phone),
            cmd.Cpf,
            Cnpj.Create(cmd.Cnpj),
            cmd.CompanyName,
            cmd.CurrentTaxRegime,
            cmd.CurrentAccountant,
            cmd.EmployeeCount,
            cmd.SelectedPlan
        );

        await repository.AddAsync(client, ct);
        await repository.SaveChangesAsync(ct);

        return client.ToDto();
    }
}
