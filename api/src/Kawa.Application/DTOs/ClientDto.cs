using Kawa.Domain.Enums;

namespace Kawa.Application.DTOs;

public sealed record ClientDto(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    string Cpf,
    ClientType ClientType,
    RegistrationStatus Status,
    string SelectedPlan,
    DateTime CreatedAt,

    string? DesiredBusinessName,
    BusinessType? DesiredBusinessType,
    string? MainActivity,
    string? City,
    string? State,

    string? Cnpj,
    string? CompanyName,
    TaxRegime? CurrentTaxRegime,
    string? CurrentAccountant,
    int? EmployeeCount
);
