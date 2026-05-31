using Kawa.Domain.Enums;
using Kawa.Domain.Events;
using Kawa.Domain.ValueObjects;

namespace Kawa.Domain.Entities;

public sealed class Client
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string EmailValue { get; private set; } = string.Empty;
    public string PhoneValue { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public ClientType ClientType { get; private set; }
    public RegistrationStatus Status { get; private set; }
    public string SelectedPlan { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public string? DesiredBusinessName { get; private set; }
    public BusinessType? DesiredBusinessType { get; private set; }
    public string? MainActivity { get; private set; }
    public string? City { get; private set; }
    public string? State { get; private set; }

    public string? CnpjValue { get; private set; }
    public string? CompanyName { get; private set; }
    public TaxRegime? CurrentTaxRegime { get; private set; }
    public string? CurrentAccountant { get; private set; }
    public int? EmployeeCount { get; private set; }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Client() { }

    public static Client RegisterNew(
        string name,
        Email email,
        Phone phone,
        string cpf,
        BusinessType desiredBusinessType,
        string desiredBusinessName,
        string mainActivity,
        string city,
        string state,
        string selectedPlan)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            EmailValue = email.Value,
            PhoneValue = phone.Value,
            Cpf = cpf,
            ClientType = ClientType.New,
            DesiredBusinessType = desiredBusinessType,
            DesiredBusinessName = desiredBusinessName.Trim(),
            MainActivity = mainActivity.Trim(),
            City = city.Trim(),
            State = state.Trim().ToUpperInvariant(),
            SelectedPlan = selectedPlan,
            Status = RegistrationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        client._domainEvents.Add(new ClientRegisteredEvent(client.Id, client.ClientType));
        return client;
    }

    public static Client RegisterMigration(
        string name,
        Email email,
        Phone phone,
        string cpf,
        Cnpj cnpj,
        string companyName,
        TaxRegime currentTaxRegime,
        string currentAccountant,
        int employeeCount,
        string selectedPlan)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            EmailValue = email.Value,
            PhoneValue = phone.Value,
            Cpf = cpf,
            ClientType = ClientType.Migration,
            CnpjValue = cnpj.Value,
            CompanyName = companyName.Trim(),
            CurrentTaxRegime = currentTaxRegime,
            CurrentAccountant = currentAccountant.Trim(),
            EmployeeCount = employeeCount,
            SelectedPlan = selectedPlan,
            Status = RegistrationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        client._domainEvents.Add(new ClientRegisteredEvent(client.Id, client.ClientType));
        return client;
    }

    public void UpdateStatus(RegistrationStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
