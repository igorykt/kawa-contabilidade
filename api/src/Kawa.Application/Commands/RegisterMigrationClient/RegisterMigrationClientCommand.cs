using Kawa.Application.DTOs;
using Kawa.Domain.Enums;
using MediatR;

namespace Kawa.Application.Commands.RegisterMigrationClient;

public sealed record RegisterMigrationClientCommand(
    string Name,
    string Email,
    string Phone,
    string Cpf,
    string Cnpj,
    string CompanyName,
    TaxRegime CurrentTaxRegime,
    string CurrentAccountant,
    int EmployeeCount,
    string SelectedPlan
) : IRequest<ClientDto>;
