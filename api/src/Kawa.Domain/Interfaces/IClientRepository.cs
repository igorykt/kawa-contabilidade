using Kawa.Domain.Entities;
using Kawa.Domain.Enums;

namespace Kawa.Domain.Interfaces;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Client>> GetByTypeAsync(ClientType type, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<bool> CnpjExistsAsync(string cnpj, CancellationToken ct = default);
    Task AddAsync(Client client, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
