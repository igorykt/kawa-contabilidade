using Kawa.Application.DTOs;
using Kawa.Domain.Enums;
using MediatR;

namespace Kawa.Application.Commands.RegisterNewClient;

public sealed record RegisterNewClientCommand(
    string Name,
    string Email,
    string Phone,
    string Cpf,
    BusinessType DesiredBusinessType,
    string DesiredBusinessName,
    string MainActivity,
    string City,
    string State,
    string SelectedPlan
) : IRequest<ClientDto>;
