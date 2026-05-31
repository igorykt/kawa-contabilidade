using Kawa.Application.DTOs;
using Kawa.Domain.Entities;

namespace Kawa.Application.Common;

public static class Mappings
{
    public static ClientDto ToDto(this Client c) => new(
        c.Id, c.Name, c.EmailValue, c.PhoneValue, c.Cpf,
        c.ClientType, c.Status, c.SelectedPlan, c.CreatedAt,
        c.DesiredBusinessName, c.DesiredBusinessType,
        c.MainActivity, c.City, c.State,
        c.CnpjValue, c.CompanyName, c.CurrentTaxRegime,
        c.CurrentAccountant, c.EmployeeCount
    );
}
