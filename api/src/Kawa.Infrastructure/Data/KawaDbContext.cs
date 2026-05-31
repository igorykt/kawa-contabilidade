using Kawa.Domain.Entities;
using Kawa.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Kawa.Infrastructure.Data;

public sealed class KawaDbContext(DbContextOptions<KawaDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
