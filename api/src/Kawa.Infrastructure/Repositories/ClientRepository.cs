using Kawa.Domain.Entities;
using Kawa.Domain.Enums;
using Kawa.Domain.Interfaces;
using Kawa.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kawa.Infrastructure.Repositories;

public sealed class ClientRepository(KawaDbContext context) : IClientRepository
{
    public Task<Client?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Clients.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default) =>
        await context.Clients.OrderByDescending(c => c.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyList<Client>> GetByTypeAsync(ClientType type, CancellationToken ct = default) =>
        await context.Clients
            .Where(c => c.ClientType == type)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        context.Clients.AnyAsync(c => c.EmailValue == email.ToLowerInvariant().Trim(), ct);

    public Task<bool> CnpjExistsAsync(string cnpj, CancellationToken ct = default) =>
        context.Clients.AnyAsync(c => c.CnpjValue == cnpj, ct);

    public async Task AddAsync(Client client, CancellationToken ct = default) =>
        await context.Clients.AddAsync(client, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
